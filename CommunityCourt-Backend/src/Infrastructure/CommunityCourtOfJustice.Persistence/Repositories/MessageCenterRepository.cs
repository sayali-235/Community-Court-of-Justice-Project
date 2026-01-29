using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Features.MessageCenter.Query.GetMessages;
using CommunityCourtOfJustice.Application.Features.NewsLetter.Query;
using CommunityCourtOfJustice.Domain.Entities;
using CommunityCourtOfJustice.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace CommunityCourtOfJustice.Persistence.Repositories
{
    public class MessageCenterRepository : IMessageCenterRepository
    {
        readonly ApplicationDbContext _applicationDbContext;
        public MessageCenterRepository(ApplicationDbContext applicationDbContext)
        {
            _applicationDbContext = applicationDbContext;
        }
        public async Task<Message> AddMessage(Message message)
        {
            message.IsActive = true;
            message.ParentMessage = null;
            await _applicationDbContext.Messages.AddAsync(message);
            await _applicationDbContext.SaveChangesAsync();
            return message;
        }

        public async Task<IEnumerable<Message>> GetMessagesandQuestions(GetMessagesQuery request)
        {
            //return await _applicationDbContext.Messages
            //    .Where(c => c.IsDeleted == false && c.ParentMessageId==null)
            //    .OrderByDescending(c => c.IsActive)  
            //    .ThenByDescending(c => c.CreatedAt)  
            //    .ToListAsync();

            var baseQuery = _applicationDbContext.Messages
                .Where(c => c.IsDeleted == false && c.ParentMessageId == null)
                .OrderByDescending(c => c.IsActive)
                .ThenByDescending(c => c.CreatedAt)
                .AsQueryable();

            

            var query = DynamicSearchHelper.ApplyDynamicFilters<Message, GetMessagesQuery>(baseQuery, request);

            return await query.ToListAsync();

        }


        public async Task<IEnumerable<Message>> GetAllMessages()
        {
            return await _applicationDbContext.Messages.
                Where(c => c.IsDeleted == false).OrderByDescending(c => c.CreatedAt).ToListAsync();
        }

        public async Task<IEnumerable<Message>> GetMessagesReplies(GetMessagesQuery request)
        {
            var baseQuery = _applicationDbContext.Messages
                .Where(m => m.IsActive == false && m.IsDeleted == false && m.ParentMessageId == null)
                .AsQueryable();

            var query = DynamicSearchHelper.ApplyDynamicFilters<Message, GetMessagesQuery>(baseQuery, request);

            return await query.ToListAsync();
        }



        public async Task<bool> DeleteMessageAsync(Message message)
        {
            message.IsDeleted = true;
            message.DeletedAt = DateTime.Now;
            message.DeletedBy = 1;
            _applicationDbContext.Messages.Update(message);
            await _applicationDbContext.SaveChangesAsync();
            return true;
        }

        public async Task<Message> GetMessageByIdAsync(int messageId)
        {
            return await _applicationDbContext.Messages.Where(v => v.IsDeleted == false && v.MessageId == messageId).FirstOrDefaultAsync();
        }

        public async Task<Message> AddReply(int messageId,Message message)
        {
            var previousmessage = await GetMessageByIdAsync(messageId);
            previousmessage.IsActive = false;
            message.Name = "System";
            message.Email = "ccjneosoft@gmail.com";
            message.IsActive = false;
            message.ParentMessageId = messageId;
            await _applicationDbContext.Messages.AddAsync(message);
            await _applicationDbContext.SaveChangesAsync();
            return message;
        }

    }
}
