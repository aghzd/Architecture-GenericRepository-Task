using Api_ManyToMany_Task.DTOs.Author;
using Api_ManyToMany_Task.Models;
using AutoMapper;

namespace Api_ManyToMany_Task.Helpers.Mappings
{
    public class MapperProfile:Profile
    {
        public MapperProfile()
        {
            CreateMap<AuthorCreateDto, Author>();
            CreateMap<Author, AuthorDto>()
                .ForMember(dest => dest.Books, opt => opt.MapFrom(src => src.BookAuthors
                                                         .Select(ba => ba.Book.Name).ToList()));
            CreateMap<AuthorEditDto, Author>(); 
        }
    }
}
