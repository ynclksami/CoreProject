using EntityLayer.Concrete;
using System.Collections.Generic;

namespace DataAccessLayer.Abstract
{
    public interface ICommentDal : IRepository<Comment>
    {
        List<Comment> GetCommentListWithBlog();
    }
}
