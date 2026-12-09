using DataAccessLayer.Abstract;
using DataAccessLayer.Repositories;
using EntityLayer.Concrete;

namespace DataAccessLayer.EntityFramework
{
    public class EfNewsLetter : Repository<NewsLetter>, INewsLetterDal
    {
    }
}
