using EntityLayer.Concrete;

namespace BusinessLayer.Abstract
{
    public interface IAuthorService : IGenericService<Author>
    {
        Author GetWriterById(int id);
    }
}
