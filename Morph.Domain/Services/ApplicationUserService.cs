using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Morph.Contracts.Identity;
using Morph.DataAccess.Abstractions.Repositories;
using Morph.Domain.Abstractions.Services;

namespace Morph.Domain.Services
{
    public class ApplicationUserService : IApplicationUserService
    {
        private readonly IApplicationUserRepository _applicationUser;

        public ApplicationUserService(IApplicationUserRepository applicationUser)
        {
            _applicationUser = applicationUser;
        }

        public async Task<ApplicationUser> GetByTelegramId(long telegramId)
        {
            return await _applicationUser.GetByTelegramId(telegramId);
        }

        public async Task Add(ApplicationUser user)
        {
            await _applicationUser.Add(user);
        }
    }
}
