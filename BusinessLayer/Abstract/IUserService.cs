using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EntityLayer.Concrete;

namespace BusinessLayer.Abstract
{
    public interface IUserService
    {

        void AddUser(User user);

        User? GetUserByEmail(string email); // Kullanıcıyı e-posta ile al

        User? ValidateUser(string email, string password); // Kullanıcı doğrulama metodu

        User? GetById(int id);
        void UpdateUser(User user);
    }



 
}
        