using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;
using Microsoft.EntityFrameworkCore;
using Ulesannete.Core.Domain;
using Ulesannete.Core.Dto;
using Ulesannete.Data;

namespace Ulesannete.ApplicationServices.Services
{
    public class HaldurServices
    {
        private readonly HaldurContext _context;

        public HaldurServices
            (
                HaldurContext context
            )
        {
            _context = context;
        }

        public async Task<Haldur> Create(HaldurDto dto)
        {
            Haldur domain = new();

            domain.Id = Guid.NewGuid();
            domain.HomeworkAssignments = dto.HomeworkAssignments;
            domain.Subject = dto.Subject;
            domain.Date = DateTime.Now;



            await _context.Haldurs.AddAsync(domain);
            await _context.SaveChangesAsync();


            return domain;
        }
        //siia teha meetod nimega Details Async
        //see ainult pärib andmed contextist
        public async Task<Haldur> Details(Guid id)
        {
            Haldur domain = new();

            var result = await _context.Haldurs
                .FirstOrDefaultAsync(x => x.Id == id);

            return result;
        }
        public async Task<Haldur> Update(HaldurDto dto)
        {
            //RealEstate domain = new();
            var domain = await _context.Haldurs
                .FirstOrDefaultAsync(x => x.Id == x.Id);

            domain.HomeworkAssignments = dto.HomeworkAssignments;
            domain.Subject = dto.Subject;
            domain.Date = DateTime.Now;

            _context.Haldurs.Update(domain);
            await _context.SaveChangesAsync();

            return domain;
        }

        public async Task<Haldur> Delete(Guid id)
        {
            var result = await _context.Haldurs
                .FirstOrDefaultAsync(x => x.Id == id);

            _context.Haldurs.Remove(result);
            await _context.SaveChangesAsync();

            return result;

        }

    }
}