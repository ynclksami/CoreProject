using BusinessLayer.Abstract;
using DataAccessLayer.Abstract;
using EntityLayer.Concrete;
using System.Collections.Generic;

namespace BusinessLayer.Concrete
{
    public class AuthorManager : IAuthorService
    {
        IAuthorDal _authorDal;
        public AuthorManager(IAuthorDal authorDal)
        {
            _authorDal = authorDal;
        }
        public void Add(Author t)
        {
            _authorDal.Insert(t);
        }

        public void Delete(Author t)
        {
            _authorDal.Delete(t);
        }

        public List<Author> List()
        {
            return _authorDal.GetAll();
        }

        public Author GetById(int id)
        {
            return _authorDal.GetById(id);
        }

        public Author GetWriterById(int id)
        {
            return _authorDal.GetById(id);
        }

        public void Update(Author t)
        {
            _authorDal.Update(t);
        }
    }
}
