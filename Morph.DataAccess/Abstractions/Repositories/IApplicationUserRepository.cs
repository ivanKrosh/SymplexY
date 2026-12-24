using Morph.Contracts.Identity;

namespace Morph.DataAccess.Abstractions.Repositories
{
    public interface IApplicationUserRepository
    {
        Task<ApplicationUser> GetByTelegramId(long telegramId);

        Task Add (ApplicationUser user);
    }
}
