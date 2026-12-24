using Morph.Contracts.Conversation;

namespace Morph.Domain.Abstractions.Services
{
    public interface IConversationStateService
    {
        Task<IEnumerable<ConversationState>> Get(long chatId);

        Task Add(ConversationState conversationState);

        Task Delete(long chatId, string dialogId);

    }
}
