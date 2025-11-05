using First_EFCore.Data.Models;
using First_EFCore.Repo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace First_EFCore.Services.UserServices
{
    public class UserService : IUserService
    {
        private readonly IRepository<TblUser> _userRepository;
        public UserService(IRepository<TblUser> userRepository) 
        {
            _userRepository = userRepository;
        }
        public void Delete(int Id)
        {
            var data=_userRepository.FindById(Id);
            data.IsActive=false;
            _userRepository.Update(data);

        }

        public List<TblUser> GetAllUsers()
        {
            return _userRepository.Query().Get().ToList();
        }

        public TblUser GetById(int Id)
        {
            return _userRepository.FindById(Id);
        }

        public void Save(TblUser entity)
        {
            _userRepository.Insert(entity);
        }

        public void Update(TblUser entity)
        {
            _userRepository.Update(entity);
        }
    }
}
