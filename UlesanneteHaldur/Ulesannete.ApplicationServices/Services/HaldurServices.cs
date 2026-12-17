
using Microsoft.EntityFrameworkCore;
using Ulesannete.Core.Domain;
using Ulesannete.Core.Dto;
using Ulesannete.Core.ServiceInterface;
using Ulesannete.Data;

namespace Ulesannete.ApplicationServices.Services
{
    public class HaldurServices : IHaldurServices
    {
        private readonly HaldurContext _context;

        public HaldurServices(HaldurContext context)
        {
            _context = context;
        }

        public async Task<Haldur> Create(HaldurDto dto)
        {
            Haldur domain = new();

            domain.Id = Guid.NewGuid();
            domain.HomeworkAssignments = dto.HomeworkAssignments;
            domain.Subject = dto.Subject;
            domain.Date = dto.Date;

            await _context.Haldurs.AddAsync(domain);
            await _context.SaveChangesAsync();

            return domain;
        }

        public async Task<Haldur> Details(Guid id)
        {
            var result = await _context.Haldurs
                .FirstOrDefaultAsync(x => x.Id == id);

            return result;
        }

        public async Task<Haldur> Update(HaldurDto dto)
        {
            var domain = await _context.Haldurs
                .FirstOrDefaultAsync(x => x.Id == dto.Id);

            if (domain == null)
            {
                return null;
            }

            domain.HomeworkAssignments = dto.HomeworkAssignments;
            domain.Subject = dto.Subject;
            domain.Date = dto.Date;

            _context.Haldurs.Update(domain);
            await _context.SaveChangesAsync();

            return domain;
        }

        public async Task<Haldur> Delete(Guid id)
        {
            var result = await _context.Haldurs
                .FirstOrDefaultAsync(x => x.Id == id);

            if (result == null)
            {
                return null;
            }

            _context.Haldurs.Remove(result);
            await _context.SaveChangesAsync();

            return result;
        }
    }
}
