using GlossaryAPI.Data;
using GlossaryAPI.Models;
using System.Linq;

namespace GlossaryAPI.Services
{
    public class GlossaryService
    {
        private readonly DatabaseBroker _broker;

        public GlossaryService(DatabaseBroker broker)
        {
            _broker = broker;
        }

        public async Task PublishAsync(int id, string currentAuthor)
        {
            var term = await _broker.GetByIdAsync(id);

            if (term == null)
                throw new KeyNotFoundException("Term not found");

            if (!string.Equals(term.Author, currentAuthor, StringComparison.OrdinalIgnoreCase))
                throw new UnauthorizedAccessException("You can publish only your own terms");

            if (string.IsNullOrWhiteSpace(term.Term))
                throw new Exception("Term cannot be empty");

            if (term.Definition == null || term.Definition.Length < 30)
                throw new Exception("Definition must be at least 30 characters");

            var forbiddenWords = new[] { "lorem", "test", "sample" };
            if (forbiddenWords.Any(w => term.Definition.Contains(w, StringComparison.OrdinalIgnoreCase)))
                throw new Exception("Definition contains forbidden words");

            term.Status = TermStatus.Published;
            await _broker.UpdateAsync(term);
        }


        public async Task ArchiveAsync(int id, string currentAuthor)
        {
            var term = await _broker.GetByIdAsync(id);

            if (term == null)
                throw new KeyNotFoundException("Term not found");

            if (!string.Equals(term.Author, currentAuthor, StringComparison.OrdinalIgnoreCase))
                throw new UnauthorizedAccessException("You can archive only your own terms");

            if (term.Status != TermStatus.Published)
                throw new InvalidOperationException("Only published terms can be archived");

            term.Status = TermStatus.Archived;
            await _broker.UpdateAsync(term);
        }


        public async Task DeleteAsync(int id, string currentAuthor)
        {
            var term = await _broker.GetByIdAsync(id);

            if (term == null)
                throw new KeyNotFoundException("Term not found");

            if (term.Status != TermStatus.Draft)
                throw new Exception("Only draft terms can be deleted");

            if (term.Author != currentAuthor)
                throw new Exception("You can delete only your own draft terms");

            await _broker.DeleteAsync(term);
        }
    }
}
