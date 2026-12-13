namespace AddisEats.Api.Services
{
    public class TeleBirrProvider : IPaymentProvider
    {
        public string GetProviderName()
        {
            return "TeleBirr";
        }
    }
}