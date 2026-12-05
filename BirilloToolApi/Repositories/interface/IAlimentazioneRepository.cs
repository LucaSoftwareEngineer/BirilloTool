using BirilloToolApi.Models;

namespace BirilloToolApi.Repositories
{
    public interface IAlimentazioneRepository
    {
        public Task<Alimentazione> Add(Alimentazione alimentazione);
        public Task<Alimentazione> Update(Alimentazione alimentazione);
        public Task Delete(int id);
        public Task<List<Alimentazione>> GetAll();
        public Task<List<Alimentazione>> GetAllWithPagination(int pageNumber, int pageSize);
        public Task<Alimentazione> GetById(int id);
    }
}
