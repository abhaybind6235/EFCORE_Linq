using First_EFCore.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace First_EFCore.Services.UserServices
{
    public interface IUserService
    {
        void Save(TblUser entity);
        void Update(TblUser entity);
        TblUser GetById(int Id);
        void Delete(int Id);
        List<TblUser> GetAllUsers();
    }
}
