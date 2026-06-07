using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;

namespace Notes.Application.Common.Mapping
{
    public interface IMapWith<T>
    {
        void Mapping(Profile profile)
            => profile.CreateMap(typeof(T),GetType());
    }
}
