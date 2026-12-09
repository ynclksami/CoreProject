using EntityLayer.Concrete;
using System.Collections.Generic;

namespace DataAccessLayer.Abstract
{
    public interface IMessage2Dal : IRepository<Message2>
    {
        List<Message2> GetInboxListByAuthor(int id);
        List<Message2> GetSendboxListByAuthor(int id);
        Message2 GetMessageById(int id);
    }
}
