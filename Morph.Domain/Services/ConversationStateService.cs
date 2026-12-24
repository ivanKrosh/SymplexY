using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Morph.Contracts.Conversation;
using Morph.DataAccess.Abstractions.Repositories;
using Morph.Domain.Abstractions.Services;

namespace Morph.Domain.Services
{
    public class ConversationStateService : IConversationStateService
    {
        private readonly IConversationStateRepository _conversationStateRepository;

        public ConversationStateService(IConversationStateRepository conversationStateRepository)
        {
            _conversationStateRepository = conversationStateRepository;
        }

        public async Task<IEnumerable<ConversationState>> Get(long chatId)
        {
            return await _conversationStateRepository.Get(chatId);
        }

        public async Task Add(ConversationState conversationState)
        {
            await _conversationStateRepository.Add(conversationState);
        }

        public async Task Delete(long chatId, string dialogId)
        {
            await _conversationStateRepository.Delete(chatId, dialogId);
        }
    }
}
