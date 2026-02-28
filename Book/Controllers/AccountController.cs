using Book.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace Book.Controllers
{
    public class AccountController : Controller
    {
        private readonly BookContext _bookContext;
 

        public AccountController(BookContext bookContext)
        {
            _bookContext = bookContext;
        }


        public static string GetMD5(string str)
        {
            MD5 md5 = new MD5CryptoServiceProvider();
            byte[] fromData = Encoding.UTF8.GetBytes(str);
            byte[] targetData = md5.ComputeHash(fromData);
            string byte2String = null;

            for (int i = 0; i < targetData.Length; i++)
            {
                byte2String += targetData[i].ToString("x2");

            }
            return byte2String;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var md5 = GetMD5(model.Password);
            var user = _bookContext.Users.Include(b => b.Role).FirstOrDefault(u => u.userMail == model.Email && u.password == md5);

            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Sai email hoặc mật khẩu");
                return View(model);
            }
            HttpContext.Session.SetString("LoginSuccess","true");
            HttpContext.Session.SetString("Name", user.userName);
            HttpContext.Session.SetString("userID", user.userID.ToString());
            HttpContext.Session.SetString("Role", user.Role.roleName);
            HttpContext.Session.SetString("Balance", user.balance.ToString());

            TempData["successLogin"] = "Đăng nhập thành công";
            return RedirectToAction("Index", "Home");
        }
        [HttpGet]  
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult Register()
        {
            var checkLogin = HttpContext.Session.GetString("LoginSuccess");
            if (checkLogin== "true")
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        [HttpPost]
        public IActionResult Register(RegisterModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }


            if (_bookContext.Users.Any(u => u.userMail == model.Email))
            {
                ModelState.AddModelError("Email", "Email đã tồn tại");
                return View(model);
            }


            var user = new User
            {
                userName = model.UserName,
                userMail = model.Email,
                password = GetMD5(model.Password),
                phone = model.phone,
                balance = 0,
                roleID = 2

 
            };

            _bookContext.Users.Add(user);
            _bookContext.SaveChanges();

            TempData["successRegister"] = "Đăng ký thành công";
            return RedirectToAction("Index", "Home");
        }



        [HttpGet]
        public IActionResult ChangePass()
        {
            var check = HttpContext.Session.GetString("LoginSuccess");
            if(check == "true")
            {
                return View();
            }
            return RedirectToAction("Index", "Home");
        }
        

        [HttpPost]
        public IActionResult ChangePass(ChangePassModel model)
        {
            var md5oldass= GetMD5(model.oldPassword);
            var md5newPass = GetMD5(model.newPassword);
            var userID = HttpContext.Session.GetString("userID");
            var checkPass = _bookContext.Users.FirstOrDefault(p => p.password == md5oldass && p.userID == Int32.Parse(userID));
            if (checkPass==null)
            {
                TempData["errorchange"] = "Mật khẩu cũ không giống";
                return RedirectToAction("ChangePass", "Account");
            }

            checkPass.password = md5newPass;
            _bookContext.Users.Update(checkPass);
            _bookContext.SaveChanges();
            TempData["successchange"] = "Đổi mật khẩu thành công";
            return View();
        }


      

    }
}
