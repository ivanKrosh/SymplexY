using System;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using Dapper;
using Morph.Contracts;
using Morph.Contracts.Conversation;
using Morph.DataAccess.Abstractions.Repositories;

namespace Morph.DataAccess.Repositories
{
    public class ConverstaionStateRepository : IConversationStateRepository
    {
        private readonly string _connectionString;

        public ConverstaionStateRepository(IOptions<AppSettings> settings)
        {
            _connectionString = settings.Value.ConnectionString;
        }

        public async Task<IEnumerable<ConversationState>> Get(long chatId)
        {
            using SqlConnection conn = new SqlConnection(_connectionString);

            string query = @"SELECT id,
                                    chatid,
                                    dialogid,
                                    step,
                                    cache
                              FROM ConversationState
                              WHERE chatid = @chatId";

            return await conn.QueryAsync<ConversationState>(query, new { chatId = chatId });
        }

        public async Task Add(ConversationState conversationState)
        {
            using SqlConnection conn = new SqlConnection(_connectionString);
            bool isUpdate = conversationState.Id > 0;
            string query = string.Empty;

            if (isUpdate)
            {
                query = $@"UPDATE ConversationState
                          SET 
                          step = @{nameof(ConversationState.Step)},
                          cache = @{nameof(ConversationState.Cache)}
                          WHERE chatid = @{nameof(ConversationState.ChatId)}
                          AND dialogId = @{nameof(ConversationState.DialogId)}";
            }
            else
            {
                query = $@"INSERT INTO ConversationState
                           (chatid, dialogid, step, cache)
                           VALUES
                           (@{nameof(ConversationState.ChatId)}, @{nameof(ConversationState.DialogId)}, @{nameof(ConversationState.Step)}, @{nameof(ConversationState.Cache)})";
            }

            await conn.ExecuteAsync(query, conversationState);
        }

        public async Task Delete(long chatId, string dialogId)
        {
            using SqlConnection conn = new SqlConnection(_connectionString);

            string query = @"DELETE FROM ConversationState
                             WHERE chatid = @chatId
                             AND dialogId = @dialogId";

            await conn.ExecuteAsync(query, new { chatId = chatId, dialogId = dialogId });
        }
    }
}
