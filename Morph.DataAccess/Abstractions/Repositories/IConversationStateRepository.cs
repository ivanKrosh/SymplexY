using Morph.Contracts.Conversation;


namespace Morph.DataAccess.Abstractions.Repositories
{
    public interface IConversationStateRepository
    {
        Task<IEnumerable<ConversationState>> Get(long chatId);

        Task Add(ConversationState conversationState);

        Task Delete(long chatId, string dialogId);
    }
}
