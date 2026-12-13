using FirstMLMMVC.ViewModel;

namespace FirstMLMMVC.Interfaces
{
    public interface IUserServices
    {
        Task<DashboardPageVM?> GetDashboardAsync(long regNo);

        Task<ProfileVM?> GetProfileAsync(long regNo);
        Task <bool> UpdateProfileImageAsync(long id,string? profileImage);
    }

}
