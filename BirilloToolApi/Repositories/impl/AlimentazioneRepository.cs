using BirilloToolApi.Models;
using BirilloToolApi.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace BirilloToolApi.Repositories
{
    public class AlimentazioneRepository : IAlimentazioneRepository
    {
        private readonly DevBirilloToolContext _dbContext;

        public AlimentazioneRepository(DevBirilloToolContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Alimentazione> Add(Alimentazione alimentazione)
        {
            _dbContext.Alimentaziones.Add(alimentazione);
            await _dbContext.SaveChangesAsync();

            return alimentazione;
        }

        public async Task Delete(int id)
        {
            Alimentazione? alimentazione = await GetById(id);

            if (alimentazione != null)
            {
                _dbContext.Alimentaziones.Remove(alimentazione);
                await _dbContext.SaveChangesAsync();
            } else
            {
                throw new BirilloToolException("l'alimentazione da eliminare non è stata trovata");
            }
        }

        public async Task<List<Alimentazione>> GetAll()
        {
            return await _dbContext.Alimentaziones.AsQueryable()
                .Include(a => a.Tipo)
                .ToListAsync();
        }

        public async Task<Alimentazione> GetById(int id)
        {
            return await _dbContext.Alimentaziones.AsQueryable()
                .Include(a => a.Tipo)
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<Alimentazione> Update(Alimentazione alimentazione)
        {
            Alimentazione? old = await GetById((int) alimentazione.Id);

            if (alimentazione != null)
            {
                old.Id = alimentazione.Id;
                old.Ora = alimentazione.Ora;
                old.Tipo = alimentazione.Tipo;
                old.Data = alimentazione.Data;

                await _dbContext.SaveChangesAsync();
                return old;
            }
            else
            {
                throw new BirilloToolException("l'alimentazione da modificare non è stata trovata");
            }
        }

        public async Task<List<Alimentazione>> GetAllWithPagination(int pageNumber, int pageSize)
        {
            return await _dbContext.Alimentaziones.AsQueryable()
                .OrderBy(a => a.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }
    }
}
