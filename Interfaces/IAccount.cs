using FirstMLMMVC.ViewModel;

namespace FirstMLMMVC.Interfaces
{
    public interface IAccount
    {
        Task<long?> GetinroRegnoasync(string loginid);
        Task<long> RegisterAsync(RegisterVM rvm);
        Task<SponsorDetailsVM?> getsponsorDetailsAsync(string loginid);
        Task<ConfirmationVM?> getloginDetailsasync(string regno);
        Task<LoginResponseVM?> LoginAsync( string loginId, string password,string ipAddress);
    }

}
