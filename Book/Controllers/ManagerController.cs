using Book.Areas.Admin.Controllers;
using Book.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Security.Cryptography;
using System.Text;
using static NuGet.Packaging.PackagingConstants;

namespace Book.Controllers
{
    public class ManagerController : Controller
    {
        private readonly BookContext _bookContext;
        private readonly IWebHostEnvironment _webHostEnvironment;
        public ManagerController(BookContext bookContext, IWebHostEnvironment webHostEnvironment)
        {
            _bookContext = bookContext;
            _webHostEnvironment = webHostEnvironment;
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
        public async Task<IActionResult> manageBook(string sortOrder, string currentFilter, string searchString, int? pageNumber)
        {
            var Role = HttpContext.Session.GetString("Role");
            if(Role =="Admin" || Role == "Manager")
            {
                ViewData["CurrentSort"] = sortOrder;
                ViewData["NameSortParm"] = String.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
                ViewData["DateSortParm"] = sortOrder == "Date" ? "date_desc" : "Date";

                if (searchString != null)
                {
                    pageNumber = 1;
                }
                else
                {
                    searchString = currentFilter;
                }

                ViewData["CurrentFilter"] = searchString;

                ;
                var temp = from s in _bookContext.Books.Include(p => p.Category)
                           select s;
                if (!String.IsNullOrEmpty(searchString))
                {
                    temp = temp.Where(s => s.bookTitle.Contains(searchString)
                                          || s.bookAuthor.Contains(searchString));
                }


                switch (sortOrder)
                {
                    case "name_desc":
                        temp = temp.OrderByDescending(s => s.bookTitle);
                        break;
                    case "Date":
                        temp = temp.OrderBy(s => s.bookAuthor);
                        break;
                    case "date_desc":
                        temp = temp.OrderByDescending(s => s.bookAuthor);
                        break;
                    default:
                        temp = temp.OrderBy(s => s.bookTitle);
                        break;
                }

                int pageSize = 3;
                return View(await PaginatedList<Models.Book>.CreateAsync(temp.AsNoTracking(), pageNumber ?? 1, pageSize));
            }

            return RedirectToAction("Index", "Home");
           

        }
        [HttpGet]
        public IActionResult manageCategory()
        {
            var Role = HttpContext.Session.GetString("Role");
            if (Role == "Admin" || Role == "Manager")
            {
                var list = _bookContext.Categories.ToList();
                return View(list);
            }
            return RedirectToAction("Index", "Home");


        }


        public async Task<IActionResult> manageUser(string sortOrder, string currentFilter, string searchString, int? pageNumber)
        {
            var Role = HttpContext.Session.GetString("Role");
            if (Role == "Admin" || Role == "Manager")
            {
                ViewData["CurrentSort"] = sortOrder;
                ViewData["NameSortParm"] = String.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
                ViewData["DateSortParm"] = sortOrder == "Date" ? "date_desc" : "Date";

                if (searchString != null)
                {
                    pageNumber = 1;
                }
                else
                {
                    searchString = currentFilter;
                }

                ViewData["CurrentFilter"] = searchString;

                ;
                var temp = from s in _bookContext.Users.Include(p => p.Role)
                           select s;
                if (!String.IsNullOrEmpty(searchString))
                {
                    temp = temp.Where(s => s.userName.Contains(searchString)
                                          || s.userMail.Contains(searchString));
                }


                switch (sortOrder)
                {
                    case "name_desc":
                        temp = temp.OrderByDescending(s => s.userName);
                        break;
                    case "Date":
                        temp = temp.OrderBy(s => s.userMail);
                        break;
                    case "date_desc":
                        temp = temp.OrderByDescending(s => s.userMail);
                        break;
                    default:
                        temp = temp.OrderBy(s => s.userName);
                        break;
                }
                
                int pageSize = 3;
                return View(await PaginatedList<User>.CreateAsync(temp.AsNoTracking(), pageNumber ?? 1, pageSize));
            }

            return RedirectToAction("Index", "Home");


        }
        [HttpGet]
        public IActionResult manageChap(int? id)
        {
            var Role = HttpContext.Session.GetString("Role");
            HttpContext.Session.SetString("tempBookID", id.ToString());
            if (Role == "Admin" || Role == "Manager")
            {
                var list = _bookContext.Chapters.Include(p=>p.Book).Where(p=>p.bookID == id).ToList();
                return View(list);
            }
            return RedirectToAction("manageBook", "Manager");
        }


        //Book

        [HttpGet]
        public IActionResult createBook()
        {
            var Role = HttpContext.Session.GetString("Role");
            if (Role == "Admin" || Role == "Manager")
            {
                var lisCate = _bookContext.Categories.ToList();

                ViewBag.listCategory = lisCate;

                return View();
            }
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public IActionResult createBook(BookModel book)
        {
            Random random = new Random();
            
            string folder = "";
            folder += random.Next(1, 100000) +book.imageFile.FileName;
            string serverFolder = Path.Combine(_webHostEnvironment.WebRootPath, folder);
            book.imageFile.CopyToAsync(new FileStream(serverFolder, FileMode.Create));
            var newBook = new Models.Book();

            newBook.bookTitle = book.bookTitle;
            newBook.bookAuthor = book.bookAuthor;
            newBook.categoryID = book.categoryID;
            newBook.image = folder;
            newBook.description = book.description;
            newBook.price = book.price;
            newBook.createDate = DateTime.Now;



            _bookContext.Add(newBook);
            _bookContext.SaveChanges();
            
            return RedirectToAction("manageBook", "Manager");
        }

        [HttpGet]
        public IActionResult editBook(int? id)
        {
            var Role = HttpContext.Session.GetString("Role");
            if (Role == "Admin" || Role == "Manager")
            {
                var lisCate = _bookContext.Categories.ToList();

                ViewBag.listCategory = lisCate;

                var find = _bookContext.Books.FirstOrDefault(p => p.bookID == id);

                var editbook = new BookModel();
                editbook.bookID = find.bookID;
                editbook.bookTitle = find.bookTitle;
                editbook.bookAuthor = find.bookAuthor;
                editbook.categoryID = find.categoryID;
                editbook.imageURL = find.image;
                editbook.description = find.description;
                editbook.price = find.price;    

                return View(editbook);
            }
            return RedirectToAction("Index", "Home");
        } 



        [HttpPost]
        public IActionResult editBook(BookModel book)
        {
            var find = _bookContext.Books.FirstOrDefault(p => p.bookID == book.bookID);
            Random random = new Random();
            string num = random.Next(10000).ToString();

            string folder = "";
            folder += num+book.imageFile.FileName;
            string serverFolder = Path.Combine(_webHostEnvironment.WebRootPath, folder);
            book.imageFile.CopyToAsync(new FileStream(serverFolder, FileMode.Create));

            find.bookTitle = book.bookTitle;
            find.bookAuthor = book.bookAuthor;
            find.description = book.description;
            find.image = folder;
            find.categoryID = book.categoryID;
            find.price = book.price;
            _bookContext.Books.Update(find);
            _bookContext.SaveChanges();

            return RedirectToAction("manageBook", "Manager");

        }

        [HttpGet]
        public IActionResult deleteBook(int? id)
        {
            var Role = HttpContext.Session.GetString("Role");
            if (Role == "Admin" || Role == "Manager")
            {
                var find = _bookContext.Books.FirstOrDefault(p => p.bookID == id);
                var checkbuyBook = _bookContext.BuyBooks.FirstOrDefault(p => p.bookID == find.bookID);
                //var checkCategory = _bookContext.Categories.FirstOrDefault(p => p.categoryID == find.categoryID);
                if (checkbuyBook == null)
                {
                    _bookContext.Remove(find);
                    _bookContext.SaveChanges();
                    return RedirectToAction("manageBook", "Manager");
                }
                else
                {
                    TempData["errordeleteBook"] = "Bạn không thể xóa sách này";
                    return RedirectToAction("manageBook", "Manager");
                }
               

            }
            return RedirectToAction("Index", "Home");
        }


        //category 

        [HttpGet]
        public IActionResult createCategory()
        {
            var Role = HttpContext.Session.GetString("Role");
            if (Role == "Admin" || Role == "Manager")
            {
                return View();
            }
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public IActionResult createCategory(Category category)
        {
            if (!ModelState.IsValid)
            {
                _bookContext.Add(category);
                _bookContext.SaveChanges();
                return RedirectToAction("manageCategory", "Manager");
            }
            return View(category);
        }


        [HttpGet]
        public IActionResult editCategory(int? id)
        {
            var Role = HttpContext.Session.GetString("Role");
            if (Role == "Admin" || Role == "Manager")
            {
                var find = _bookContext.Categories.FirstOrDefault(p => p.categoryID == id);

                return View(find);
            }
            return RedirectToAction("Index", "Home");
        }



        [HttpPost]
        public IActionResult editCategory(Category category)
        {
            var find = _bookContext.Categories.FirstOrDefault(p => p.categoryID == category.categoryID);
            find.categoryName = category.categoryName;
            _bookContext.Update(find);
            _bookContext.SaveChanges();

            return RedirectToAction("manageCategory", "Manager");

        }

        [HttpGet]
        public IActionResult deleteCategory(int? id)
        {
            var Role = HttpContext.Session.GetString("Role");
            if (Role == "Admin" || Role == "Manager")
            {             
                var check= _bookContext.Books.FirstOrDefault(p => p.categoryID == id);
                if (check == null)
                {
                    var find = _bookContext.Categories.FirstOrDefault(p => p.categoryID == id);
                    _bookContext.Categories.Remove(find);
                    _bookContext.SaveChanges();
                    return RedirectToAction("manageCategory", "Manager");
                }
                TempData["cate"] = "Không thể xóa thể loại này";
                ModelState.AddModelError("categoryID", "Không thể xóa thể loại này");
                ViewBag.delete = "Không thể xóa thể loại này";
                return RedirectToAction("manageCategory", "Manager");
            }
            return RedirectToAction("Index", "Home");
        }


        //User


        [HttpGet]
        public IActionResult createUser()
        {
            var Role = HttpContext.Session.GetString("Role");
            if (Role == "Admin" || Role == "Manager")
            {
                var listRole = _bookContext.Roles.Where(p=>p.roleName=="User" || p.roleName=="Manager").ToList();
                var listRoleMU = _bookContext.Roles.Where(p => p.roleName == "User").ToList();

                ViewBag.listRole = listRole;
                ViewBag.listRoleMU = listRoleMU;
                return View();
            }
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public IActionResult createUser(User users)
        {

            users.password = GetMD5(users.password);

            _bookContext.Add(users);
            _bookContext.SaveChanges();
            return RedirectToAction("manageUser", "Manager");
        }

        [HttpGet]
        public IActionResult editUser(int? id)
        {
            var Role = HttpContext.Session.GetString("Role");
            if (Role == "Admin" || Role == "Manager")
            {
                var listRole = _bookContext.Roles.Where(p=>p.roleName =="User" || p.roleName=="Manager").ToList();
                var listRoleMU = _bookContext.Roles.Where(p => p.roleName == "User").ToList();
                ViewBag.listRole = listRole;
                ViewBag.listRoleMU = listRoleMU;
                var find = _bookContext.Users.FirstOrDefault(p => p.userID == id);
                if(Role == "Admin")
                {
                    return View(find);
                }

                if(Role =="Manager" && find.Role.roleName=="Admin" || find.Role.roleName == "Manager")
                {
                    TempData["errorviewEdit"] = "Bạn không đủ quyền hạn để sửa";
                    return RedirectToAction("manageUser", "Manager");
                }

                if (Role == "Manager" && find.Role.roleName == "User")
                {
                    
                    return View(find);
                }

            }
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public IActionResult editUser(User users)
        {
            var find = _bookContext.Users.FirstOrDefault(p => p.userID == users.userID);
            find.userName = users.userName;
            find.userMail = users.userMail;
            find.password = GetMD5(users.password);
            find.roleID = users.roleID;
 
            _bookContext.Update(find);
            _bookContext.SaveChanges();

            return RedirectToAction("manageUser", "Manager");

        }

        [HttpGet]
        public IActionResult deleteUser(int? id)
        {
            var Role = HttpContext.Session.GetString("Role");
            if (Role == "Admin" || Role == "Manager")
            {
                var find = _bookContext.Users.FirstOrDefault(p => p.userID == id);

                var checkUser= _bookContext.BuyBooks.FirstOrDefault(p => p.userID == id);
                if(checkUser == null) {

                    if (Role == "Admin" && find.roleID != 1)
                    {
                        _bookContext.Remove(find);
                        _bookContext.SaveChanges();
                        TempData["deletesuccessUser"] = "Xóa thành công";
                        return RedirectToAction("manageUser", "Manager");
                    }

                    if (Role == "Manager" && find.roleID == 1 || find.roleID == 3)
                    {
                        TempData["errorviewdelete"] = "Bạn không đủ quyền hạn để xóa";
                        return RedirectToAction("manageUser", "Manager");
                    }

                    if (Role == "Manager" && find.roleID == 2)
                    {

                        _bookContext.Remove(find);
                        _bookContext.SaveChanges();
                        TempData["deletesuccessUser"] = "Xóa thành công";
                        return RedirectToAction("manageUser", "Manager");
                    }

                }
                else
                {
                    TempData["deleteUser"] = "Bạn không thể xóa người dùng này";
                    return RedirectToAction("manageUser", "Manager");
                }
                
            }
            return RedirectToAction("Index", "Home");
        }



        //Chap

        [HttpGet]
        public IActionResult createChap()
        {

            return View();
        }


        [HttpPost]
        public IActionResult createChap(Chapters chapters)
        {
            var bookID = HttpContext.Session.GetString("tempBookID");


            chapters.bookID = Int32.Parse(bookID);
            _bookContext.Chapters.Add(chapters);
            _bookContext.SaveChanges();
            return RedirectToAction("manageChap", "Manager", new {id = bookID});
        }


        [HttpGet]
        public IActionResult editChap(int? id)
        {
            var findChap = _bookContext.Chapters.FirstOrDefault(p => p.chapterID == id);

            return View(findChap);
        }


        [HttpPost]
        public IActionResult editChap(Chapters chapters)
        {
            var bookID = HttpContext.Session.GetString("tempBookID");

            var findChap = _bookContext.Chapters.FirstOrDefault(p => p.chapterID == chapters.chapterID);

            findChap.title = chapters.title;
            findChap.chap = chapters.chap;
            findChap.content = chapters.content;
            _bookContext.Chapters.Update(findChap);
            _bookContext.SaveChanges();
            return RedirectToAction("manageChap", "Manager", new { id = bookID });
        }

        [HttpGet]
        public IActionResult deleteChap(int? id)
        {
            var Role = HttpContext.Session.GetString("Role");
            if (Role == "Admin" || Role == "Manager")
            {
                var find = _bookContext.Chapters.FirstOrDefault(p => p.chapterID == id);

                _bookContext.Chapters.Remove(find);
                _bookContext.SaveChanges(); 
                return RedirectToAction("manageChap","Manager", new { id = find.bookID});

            }
            return RedirectToAction("Index", "Home");
        }
    }
}
