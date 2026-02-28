using Book.Models;
using Book.Other;
using Microsoft.AspNetCore.Mvc;

namespace Book.Controllers
{
    public class PaymentController : Controller
    {
        private readonly IVnPayService vnPayService;
        private readonly BookContext _bookContext;
        public PaymentController(BookContext bookContext,IVnPayService vnPayService)
        {
            this.vnPayService = vnPayService;
            _bookContext = bookContext;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CheckOut(string payment= "COD")
        {
            if (payment == "VnPay")
            {
                var VnPaymodel = new PaymentInformationModel
                {
                    Amount = 50000,
                    CreateDated = DateTime.Now,
                    OrderDescription = "Nap tien",
                    Name="Mobi",
                    FullName = "Nguyen Van AAA",    
                    OrderType = new Random().Next(1000, 100000).ToString(),


                };

                return Redirect(vnPayService.CreatePaymentUrl(HttpContext, VnPaymodel));
            }

            return View();
        }

        [HttpGet]
        public IActionResult PaymentFail()
        {
          
            return View();
        }

        [HttpGet]
        public IActionResult PaymentCallBack()
        {
            var reponse = vnPayService.PaymentExecute(Request.Query);
            if(reponse==null || reponse.VnPayResponseCode!= "00")
            {
                return RedirectToAction("PaymentFail", "Payment");
            }
            return View();
        }
    }
}
