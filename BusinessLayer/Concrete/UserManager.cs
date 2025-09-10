using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BusinessLayer.Abstract;
using EntityLayer.Concrete;
using DataAccessLayer.Abstract;
using System.Security.Cryptography;


namespace BusinessLayer.Concrete
{
    public class UserManager : IUserService
    {
        // ARTIK SADECE IUserDal'a BAĞIMLI
        private readonly IUserDal _userDal;

        public UserManager(IUserDal userDal)
        {
            _userDal = userDal;
        }

        public void AddUser(User user)
        {
            var existingUser = _userDal.Get(u => u.Email == user.Email);
            if (existingUser != null)
            {
                throw new Exception("Bu e-posta adresi zaten kayıtlı.");
            }

            // Parolayı Hash'le
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(user.PasswordHash));
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                user.PasswordHash = builder.ToString();
            }

            // Önce değişikliği bildir
            _userDal.Add(user);

            // Sonra tüm değişiklikleri tek seferde kaydet
            _userDal.SaveChanges();
        }

        public User? GetUserByEmail(string email)
        {
            return _userDal.Get(u => u.Email == email);
        }

        public User? ValidateUser(string email, string password)
        {
            var user = _userDal.Get(u => u.Email == email);
            if (user == null)
            {
                return null; // Kullanıcı bulunamadı
            }
            // Parolayı Hash'le
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                string hashedInputPassword = builder.ToString();
                // Hash'lenmiş parolaları karşılaştır
                if (user.PasswordHash == hashedInputPassword)
                {
                    return user; // Doğrulama başarılı
                }
                else
                {
                    return null; // Parola yanlış
                }
            }
        }

        public User? GetById(int id)
        {
            return _userDal.Get(u => u.Id == id);
        }

        public void UpdateUser(User user)
        {
            var userToUpdate = _userDal.Get(u => u.Id == user.Id);
            if (userToUpdate == null)
            {
                throw new Exception("Kullanıcı bulunamadı.");
            }
            // E-posta değişikliği kontrolü
            if (userToUpdate.Email != user.Email)
            {
                var emailCheck = _userDal.Get(u => u.Email == user.Email);
                if (emailCheck != null)
                {
                    throw new Exception("Bu e-posta adresi zaten kayıtlı.");
                }
                userToUpdate.Email = user.Email;
            }

            userToUpdate.FirstName = user.FirstName;
            userToUpdate.LastName = user.LastName;
            userToUpdate.DateOfBirth = user.DateOfBirth;

            // Parola güncellenmişse, yeni parolayı hash'le
            if (!string.IsNullOrEmpty(user.PasswordHash))
            {
                using (SHA256 sha256Hash = SHA256.Create())
                {
                    byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(user.PasswordHash));
                    StringBuilder builder = new StringBuilder();
                    for (int i = 0; i < bytes.Length; i++)
                    {
                        builder.Append(bytes[i].ToString("x2"));
                    }
                    userToUpdate.PasswordHash = builder.ToString();
                }
            }
            
            // Önce değişikliği bildir           
            _userDal.Update(userToUpdate);
            // Sonra tüm değişiklikleri tek seferde kaydet
            _userDal.SaveChanges();
        }
    }



}
