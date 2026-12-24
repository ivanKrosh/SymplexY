using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Morph.Contracts.Identity;

namespace Morph.Domain.Abstractions.Services
{
    public interface IApplicationUserService
    {
        Task<ApplicationUser> GetByTelegramId(long telegramId);

        Task Add(ApplicationUser user);
    }
}
