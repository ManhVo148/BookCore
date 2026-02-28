using Book.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using static System.Reflection.Metadata.BlobBuilder;

namespace Book.Controllers
{
    public class BookController : Controller
    {

        private readonly BookContext _bookContext;

        public BookController(BookContext bookContext)
        {
            _bookContext = bookContext;
        }

        [HttpGet]
        public async Task<IActionResult> listBook(string sortOrder, string currentFilter, string searchString, int? pageNumber, int? id)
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

            if (id != null)
            {
                temp = temp.Where(p => p.categoryID == id);
            }

            int pageSize = 3;
            return View(await PaginatedList<Models.Book>.CreateAsync(temp.AsNoTracking(), pageNumber ?? 1, pageSize));

        }





        [HttpGet]
        public IActionResult detailBook(int? id)
        {
            HttpContext.Session.SetString("detailID", id.ToString());
            var userID = HttpContext.Session.GetString("userID");
            var login = HttpContext.Session.GetString("LoginSuccess");
            var findBook = _bookContext.Books.FirstOrDefault(b => b.bookID == id);

            var chapters = _bookContext.Chapters.Where(c => c.bookID == id).ToList();

            var viewModel = new BookChapModel
              {
                   Book = findBook,
                   Chapters = chapters
               };

            return View(viewModel);
        }




        [HttpGet]
        public IActionResult viewBook(int? id)
        {

            var userID = HttpContext.Session.GetString("userID");
            var login = HttpContext.Session.GetString("LoginSuccess");

            var findChap = _bookContext.Chapters.FirstOrDefault(b => b.chapterID == id);

            var comments = _bookContext.Comments.Where(c => c.bookID == findChap.bookID).ToList();

            var viewModel = new ChapDetailModel
            {
                chapters = findChap,
                Comments = comments
            };
            

            var checkPrice = _bookContext.Books.FirstOrDefault(p => p.bookID == findChap.bookID);
            if (checkPrice.price == 0)
            {

                return View(viewModel);
            }

            if (login == "true")
            {
                var check = _bookContext.BuyBooks.FirstOrDefault(p => p.userID == Int32.Parse(userID) && p.bookID == findChap.bookID);
                if (check == null)
                {
                    TempData["errorprice"] = "Bạn chưa mua sách này";
                    return RedirectToAction("listBook", "Book");
                }

                return View(viewModel);
            }
            TempData["errorlogindetailbook"] = "Bạn cần đăng nhập và mua sách";
            return RedirectToAction("listBook", "Book");


        }

        [HttpGet]
        public IActionResult listCategory()
        {
            var list = _bookContext.Categories.ToList();
            return View(list);
        }

        [HttpGet]
        public IActionResult buyBook(int id)
        {
            var check = HttpContext.Session.GetString("LoginSuccess");
            if (check == "true")
            {
                HttpContext.Session.SetString("buybookID", id.ToString());
                return View();
            }
            TempData["errorbuyBook"] = "Bạn cần đăng nhập để mua sách";
            return RedirectToAction("listBook", "Book");
        }


        [HttpPost]
        public IActionResult checkout()
        {
            var userID = HttpContext.Session.GetString("userID");
            var buybookID = HttpContext.Session.GetString("buybookID");
            var findBook = _bookContext.Books.FirstOrDefault(p => p.bookID == Int32.Parse(buybookID));
            var findUser = _bookContext.Users.FirstOrDefault(p => p.userID == Int32.Parse(userID));

            var check = _bookContext.BuyBooks.FirstOrDefault(p => p.userID == Int32.Parse(userID) && p.bookID == Int32.Parse(buybookID));

            if (check != null)
            {
                TempData["infobuyBook"] = "Sách này bạn đã mua";
                return View("buyBook", "Book");
            }


            if (findUser.balance >= findBook.price)
            {
                findUser.balance -= findBook.price;
                _bookContext.Users.Update(findUser);
                _bookContext.SaveChanges();

                var buy = new BuyBook();
                buy.bookID = Int32.Parse(buybookID);
                buy.userID = Int32.Parse(userID);
                buy.total = findBook.price;
                buy.buyBookDate = DateTime.Now;

                _bookContext.BuyBooks.Add(buy);
                _bookContext.SaveChanges();
                HttpContext.Session.SetString("Balance", findUser.balance.ToString());
                TempData["successBuy"] = "Mua thành công";
                return View("buyBook", "Book");
            }

            TempData["errorBuy"] = "Bạn không đủ tiền";
            return View("buyBook", "Book");
        }




        [HttpPost]
        public IActionResult comment(ChapDetailModel model)
        {
            var userID = HttpContext.Session.GetString("userID");
            var detailID = HttpContext.Session.GetString("detailID");
            
            var newComment = new Comment();
            newComment.commentDate = DateTime.Now;
            newComment.Content = model.Content;
            newComment.bookID = Int32.Parse(detailID);
            newComment.userId = userID;
            _bookContext.Comments.Add(newComment);
            _bookContext.SaveChanges();
            return RedirectToAction("detailBook", "Book", new { id = detailID });
        }


        [HttpGet]
        public IActionResult ListBuyBook()
        {
            var userID = HttpContext.Session.GetString("userID");
            var login = HttpContext.Session.GetString("LoginSuccess");

            if(login== "true")
            {
                var findbuyBook = _bookContext.BuyBooks.Where(p => p.userID == Int32.Parse(userID)).ToList();

                List<Models.Book> books = new List<Models.Book>();
                Models.Book tempbookId = new Models.Book();
                foreach (var book in findbuyBook)
                {
                    tempbookId = _bookContext.Books.Include(p => p.Category).FirstOrDefault(p => p.bookID == book.bookID);
                    books.Add(tempbookId);
                }

                return View(books);
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }

            
        }


    }
}
