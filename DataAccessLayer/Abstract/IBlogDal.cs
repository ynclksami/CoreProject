
using EntityLayer.Concrete;
using System.Collections.Generic;

namespace DataAccessLayer.Abstract
{
    public interface IBlogDal : IRepository<Blog>
    {
        List<Blog> GetListWithCategory(); //kategori ismi include ediliyor.
        List<Blog> GetListWithCategoryByAuthor(int id);
        List<Blog> GetListWithCategoryAndRatings(int id);
        List<long> GetMyBlogsId(int id);
        string GetMyBlogsRating(int id);
        string GetNumberOfCommentOnMyBlog(int id);
        long GetBlogCommentCount(int id);
    }
}
