using ClosedXML.Excel;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Notes.Application.Reports.Queries.GetAdminOverdueReport;
using Notes.Application.Reports.Queries.GetStudentReport;
using Notes.Domain;
using Xceed.Document.NET;
using Xceed.Words.NET;

namespace Notes.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    [Authorize]
    public class ReportController : BaseController
    {
        // Отчёт студента по курсу (xlsx)
        [HttpGet("StudentXlsx/{courseId}")]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> StudentReportXlsx(Guid courseId)
        {
            var query = new GetStudentReportQuery { CourseId = courseId, StudentId = UserId };
            var report = await Mediator.Send(query);

            using var workbook = new XLWorkbook();
            var ws = workbook.Worksheets.Add("Отчёт");

            ws.Cell(1, 1).Value = $"Отчёт по курсу: {report.CourseName}";
            ws.Cell(1, 1).Style.Font.Bold = true;
            ws.Cell(2, 1).Value = $"Дата: {report.ReportDate:dd.MM.yyyy HH:mm}";

            ws.Cell(4, 1).Value = "Задание";
            ws.Cell(4, 2).Value = "Дедлайн";
            ws.Cell(4, 3).Value = "Статус";
            ws.Cell(4, 4).Value = "Просрочено";
            ws.Range(4, 1, 4, 4).Style.Font.Bold = true;

            int row = 5;
            foreach (var t in report.Tasks)
            {
                ws.Cell(row, 1).Value = t.Title;
                ws.Cell(row, 2).Value = t.Deadline?.ToString("dd.MM.yyyy") ?? "—";
                ws.Cell(row, 3).Value = t.State.ToString();
                ws.Cell(row, 4).Value = t.IsOverdue ? "Да" : "Нет";
                row++;
            }

            ws.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return File(stream.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"student_report_{courseId}.xlsx");
        }

        [HttpGet("StudentDocx/{courseId}")]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> StudentReportDocx(Guid courseId)
        {
            var query = new GetStudentReportQuery { CourseId = courseId, StudentId = UserId };
            var report = await Mediator.Send(query);

            using var stream = new MemoryStream();

            using (var doc = DocX.Create(stream, DocumentTypes.Document))
            {
                // Заголовок и дата
                var title = doc.InsertParagraph($"Отчёт по курсу: {report.CourseName}");
                title.Bold().FontSize(16).SpacingAfter(10);

                var date = doc.InsertParagraph($"Дата формирования: {report.ReportDate:dd.MM.yyyy HH:mm}");
                date.Italic().SpacingAfter(20);

                if (report.Tasks == null || !report.Tasks.Any())
                {
                    doc.InsertParagraph("Заданий по данному курсу не найдено.").Italic();
                }
                else
                {
                    doc.InsertParagraph("Список заданий:").Bold().SpacingAfter(10);

                    // Создаём таблицу с заголовком
                    var table = doc.AddTable(report.Tasks.Count + 1, 4);
                    table.SetWidths(new float[] { 30, 20, 25, 25 });

                    // Заголовки
                    var header = table.Rows[0];
                    header.Cells[0].Paragraphs[0].Append("Задание").Bold();
                    header.Cells[1].Paragraphs[0].Append("Дедлайн").Bold();
                    header.Cells[2].Paragraphs[0].Append("Статус").Bold();
                    header.Cells[3].Paragraphs[0].Append("Просрочено").Bold();

                    // Данные
                    for (int i = 0; i < report.Tasks.Count; i++)
                    {
                        var task = report.Tasks[i];
                        var row = table.Rows[i + 1];

                        row.Cells[0].Paragraphs[0].Append(task.Title ?? "—");
                        row.Cells[1].Paragraphs[0].Append(task.Deadline?.ToString("dd.MM.yyyy HH:mm") ?? "Не указан");

                        string stateText = task.State switch
                        {
                            TaskState.Not_start => "Не начато",
                            TaskState.Proccess => "В процессе",
                            TaskState.Completed => "Завершено",
                            _ => task.State.ToString()
                        };
                        row.Cells[2].Paragraphs[0].Append(stateText);
                        row.Cells[3].Paragraphs[0].Append(task.IsOverdue ? "Да" : "Нет");
                    }

                    // ✅ Вставляем таблицу в документ
                    doc.InsertTable(table);

                    doc.InsertParagraph("");
                }

                doc.InsertParagraph("--- Конец отчёта ---").Italic().FontSize(10);
                doc.Save();
            }

            stream.Position = 0;

            if (stream.Length == 0)
                return StatusCode(500, "Сгенерированный документ пуст");

            return File(stream.ToArray(),
                "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                $"student_report_{courseId}.docx");
        }


        // Отчёт админа по просроченным (xlsx)
        [HttpGet("AdminOverdueXlsx")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AdminOverdueXlsx()
        {
            var query = new GetAdminOverdueReportQuery { OwnerId = UserId };
            var report = await Mediator.Send(query);

            using var workbook = new XLWorkbook();
            var ws = workbook.Worksheets.Add("Просроченные задания");

            ws.Cell(1, 1).Value = "Отчёт по просроченным заданиям";
            ws.Cell(1, 1).Style.Font.Bold = true;
            ws.Cell(2, 1).Value = $"Дата: {report.ReportDate:dd.MM.yyyy HH:mm}";

            ws.Cell(4, 1).Value = "Студент";
            ws.Cell(4, 2).Value = "Курс";
            ws.Cell(4, 3).Value = "Задание";
            ws.Cell(4, 4).Value = "Дедлайн";
            ws.Cell(4, 5).Value = "Дней просрочки";
            ws.Range(4, 1, 4, 5).Style.Font.Bold = true;

            int row = 5;
            foreach (var o in report.OverdueStudents)
            {
                ws.Cell(row, 1).Value = o.StudentId.ToString();
                ws.Cell(row, 2).Value = o.CourseName;
                ws.Cell(row, 3).Value = o.TaskTitle;
                ws.Cell(row, 4).Value = o.Deadline.ToString("dd.MM.yyyy");
                ws.Cell(row, 5).Value = o.DaysOverdue;
                row++;
            }

            ws.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return File(stream.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "admin_overdue_report.xlsx");
        }

        [HttpGet("AdminOverdueDocx")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AdminOverdueDocx()
        {
            var query = new GetAdminOverdueReportQuery { OwnerId = UserId };
            var report = await Mediator.Send(query);

            using var stream = new MemoryStream();
            using (var doc = DocX.Create(stream))
            {
                doc.InsertParagraph("Отчёт по просроченным заданиям").Bold();
                doc.InsertParagraph($"Дата: {report.ReportDate:dd.MM.yyyy HH:mm}");
                doc.InsertParagraph("");

                var table = doc.AddTable(report.OverdueStudents.Count + 1, 5);
                table.Rows[0].Cells[0].Paragraphs[0].Append("Студент").Bold();
                table.Rows[0].Cells[1].Paragraphs[0].Append("Курс").Bold();
                table.Rows[0].Cells[2].Paragraphs[0].Append("Задание").Bold();
                table.Rows[0].Cells[3].Paragraphs[0].Append("Дедлайн").Bold();
                table.Rows[0].Cells[4].Paragraphs[0].Append("Дней просрочки").Bold();

                for (int i = 0; i < report.OverdueStudents.Count; i++)
                {
                    var o = report.OverdueStudents[i];
                    table.Rows[i + 1].Cells[0].Paragraphs[0].Append(o.StudentId.ToString());
                    table.Rows[i + 1].Cells[1].Paragraphs[0].Append(o.CourseName);
                    table.Rows[i + 1].Cells[2].Paragraphs[0].Append(o.TaskTitle);
                    table.Rows[i + 1].Cells[3].Paragraphs[0].Append(o.Deadline.ToString("dd.MM.yyyy"));
                    table.Rows[i + 1].Cells[4].Paragraphs[0].Append(o.DaysOverdue.ToString());
                }

                doc.Save();
            }

            return File(stream.ToArray(),
                "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                "admin_overdue_report.docx");
        }
    }
}