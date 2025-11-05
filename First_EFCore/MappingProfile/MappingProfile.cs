using AutoMapper;
using First_EFCore.Data.Models;
using First_EFCore.Dto.Models;

namespace First_EFCore.Web.MappingProfile
{
    public class MappingProfile: Profile
    {
        public MappingProfile()
        {
            CreateMap<TblUser,TblUserDto>().ReverseMap();
        }
    }
}
