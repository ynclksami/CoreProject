using EntityLayer.Concrete;
using System.Collections.Generic;

namespace BusinessLayer.Abstract
{
    public interface IBlogService : IGenericService<Blog>
    {
        List<Blog> GetAll(int id);
        List<Blog> GetBlogListWithCategory();   //kategori include çağrılıyor.
        List<Blog> GetBlogListWithCategoryLastTen();
        List<Blog> GetBlogListByAuthor(int id);
        List<Blog> GetBlogListWithCategoryByAuthor(int id);
        List<Blog> GetListWithCategoryAndRatings(int id);
        long GetBlogCount();
        long GetMyBlogCount(int id);
        string GetMyBlogsRatings(int id);
        string GetNumberOfCommentOnMyBlog(int id);
        long GetBlogCommentCount(int id);
    }
}
