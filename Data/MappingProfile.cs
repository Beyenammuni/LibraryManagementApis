using AutoMapper;
using LibraryManagementTask.Data.AuthersDtos;
using LibraryManagementTask.Data.CategoriesDtos;
using LibraryManagementTask.Dtos.BooksDtos;
using LibraryManagementTask.Dtos.BorrowRecordsDtos;
using LibraryManagementTask.Dtos.MembersDtos;
using LibraryManagementTask.Models;

namespace LibraryManagementTask.Data
{
    public class MappingProfile: Profile
    {
        public MappingProfile()
        {
            CreateMap<Book, BooksDetailsDto>();
            CreateMap<BooksCreateDto, Book>();
            CreateMap<CategoriesDetailsDto, Category>();
            CreateMap<Category, CategoriesCreateDto>();
            CreateMap<Author, AuthorsDetailsDto>();
            CreateMap<AuthorsCreateDto, Author>();
            CreateMap<Member, MembersDetailsDto>();
            CreateMap<MembersCreateDto, Member>();
            CreateMap<BorrowRecord, BorrowRecordDetailsDto>();
            CreateMap<BorrowRecord, RecordUpdateDto>();
        }
    }
}
