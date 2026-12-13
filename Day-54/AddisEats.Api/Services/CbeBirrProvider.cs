namespace AddisEats.Api.Services
{
    public class CbeBirrProvider : IPaymentProvider
    {
        public string GetProviderName()
        {
            return "CBE Birr";
        }
    }
}