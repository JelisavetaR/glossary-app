using GlossaryAPI.Data;
using GlossaryAPI.Models;
using System.Threading.Tasks;

namespace GlossaryAPI.Tests
{
    public class FakeDatabaseBroker : DatabaseBroker
    {
        private readonly GlossaryTerm? _term;

        public bool UpdateCalled { get; private set; }
        public bool DeleteCalled { get; private set; }

        public FakeDatabaseBroker(GlossaryTerm? termToReturn) : base(null!)
        {
            _term = termToReturn;
        }

        public override Task<GlossaryTerm?> GetByIdAsync(int id)
            => Task.FromResult(_term);

        public override Task UpdateAsync(GlossaryTerm term)
        {
            UpdateCalled = true;
            return Task.CompletedTask;
        }

        public override Task DeleteAsync(GlossaryTerm term)
        {
            DeleteCalled = true;
            return Task.CompletedTask;
        }
    }
}
