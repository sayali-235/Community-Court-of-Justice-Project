using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Features.MessageCenter.Query.GetMessages;
using CommunityCourtOfJustice.Application.Features.NewsLetter.Query;
using CommunityCourtOfJustice.Domain.Entities;

namespace CommunityCourtOfJustice.Application.Contracts.Persistence
{
    public interface IMessageCenterRepository
    {
        Task<Message> AddMessage(Message message);
        Task<Message> AddReply(int messageId,Message message);
        Task<IEnumerable<Message>> GetMessagesandQuestions(GetMessagesQuery request);
        Task<bool> DeleteMessageAsync(Message message);
        Task<Message> GetMessageByIdAsync(int messageId);
        Task<IEnumerable<Message>> GetAllMessages();
        Task<IEnumerable<Message>> GetMessagesReplies(GetMessagesQuery query);

    }
}
