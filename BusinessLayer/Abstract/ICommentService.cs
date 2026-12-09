using EntityLayer.Concrete;
using System.Collections.Generic;

namespace BusinessLayer.Abstract
{
    public interface ICommentService : IGenericService<Comment>
    {
        List<Comment> GetAll(int id);
        long GetCommentCount();
        List<Comment> GetList();
        List<Comment> GetCommentListWithBlog();
    }
}
