using Book.Models;

namespace Book.Other
{
    public interface IVnPayService
    {
        string CreatePaymentUrl(HttpContext context,PaymentInformationModel model );
        VnPaymentResponseModel PaymentExecute(IQueryCollection collections);
    }
}
