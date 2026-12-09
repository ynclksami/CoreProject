using BusinessLayer.Abstract;
using DataAccessLayer.Abstract;
using EntityLayer.Concrete;
using System.Collections.Generic;
using System.Linq;

namespace BusinessLayer.Concrete
{
    public class CommentManager : ICommentService
    {
        ICommentDal _commentDal;

        public CommentManager(ICommentDal commentDal)
        {
            _commentDal = commentDal;
        }

        public void Add(Comment t)
        {
            _commentDal.Insert(t);
        }

        public void Delete(Comment t)
        {
            throw new System.NotImplementedException();
        }

        public List<Comment> GetAll(int id)
        {
            return _commentDal.GetAll(x=>x.BlogId == id);
        }

        public Comment GetById(int id)
        {
            return _commentDal.GetById(id);
        }

        public long GetCommentCount()
        {
            return _commentDal.GetAll().Count();
        }

        public List<Comment> GetCommentListWithBlog()
        {
            return _commentDal.GetCommentListWithBlog();
        }
        public List<Comment> GetList()
        {
            return _commentDal.GetAll();
        }

        public List<Comment> List()
        {
            throw new System.NotImplementedException();
        }

        public void Update(Comment t)
        {
            _commentDal.Update(t);
        }
    }
}
