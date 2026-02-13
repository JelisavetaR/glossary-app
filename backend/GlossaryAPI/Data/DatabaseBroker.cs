using Microsoft.EntityFrameworkCore;
using GlossaryAPI.Models;
using System.Linq;


namespace GlossaryAPI.Data
{
    public class DatabaseBroker
    {
        private readonly GlossaryDbContext _context;

        public DatabaseBroker(GlossaryDbContext context)
        {
            _context = context;
        }

        public async Task<List<GlossaryTerm>> GetAllTermsAsync()
        {
            return await _context.GlossaryTerms
                                 .OrderBy(t => t.Term)
                                 .ToListAsync();
        }

        public async Task<List<GlossaryTerm>> GetTermsByAuthorAsync(string author)
        {
            return await _context.GlossaryTerms
                .Where(t => t.Author == author)
                .OrderBy(t => t.Term)
                .ToListAsync();
        }

        public async Task<GlossaryTerm> AddTermAsync(string term, string definition, string author)
        {
            var newTerm = new GlossaryTerm
            {
                Term = term,
                Definition = definition,
                Author = author,
                Status = TermStatus.Draft
            };

            _context.GlossaryTerms.Add(newTerm);
            await _context.SaveChangesAsync();

            return newTerm;
        }

        public virtual async Task<GlossaryTerm?> GetByIdAsync(int id)
        {
            return await _context.GlossaryTerms.FindAsync(id);
        }

        public virtual async Task UpdateAsync(GlossaryTerm term)
        {
            _context.GlossaryTerms.Update(term);
            await _context.SaveChangesAsync();
        }

        public virtual async Task DeleteAsync(GlossaryTerm term)
        {
            _context.GlossaryTerms.Remove(term);
            await _context.SaveChangesAsync();
        }

        public async Task<List<GlossaryTerm>> GetPublishedTermsAsync()
        {
            return await _context.GlossaryTerms
                .Where(t => t.Status == TermStatus.Published)
                .OrderBy(t => t.Term)
                .ToListAsync();
        }

    }
}
