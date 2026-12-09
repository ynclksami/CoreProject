using BusinessLayer.Abstract;
using DataAccessLayer.Abstract;
using EntityLayer.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Concrete
{
    public class UserManager : IUserService
    {
        IUserDal _userDal;

        public UserManager(IUserDal userDal)
        {
            _userDal = userDal;
        }

        public void Add(AppUser t)
        {
            _userDal.Insert(t);
        }

        public void Delete(AppUser t)
        {
            _userDal.Delete(t);
        }

        public AppUser GetById(int id)
        {
            return _userDal.GetById(id);
        }

        public List<AppUser> List()
        {
            return _userDal.GetAll();
        }

        public void Update(AppUser t)
        {
            _userDal.Update(t);
        }
    }
}
