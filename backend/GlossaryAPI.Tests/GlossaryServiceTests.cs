using System;
using System.Threading.Tasks;
using GlossaryAPI.Models;
using GlossaryAPI.Services;
using Xunit;

namespace GlossaryAPI.Tests
{
    public class GlossaryServiceTests
    {
        [Fact]
        public async Task Publish_Fails_If_Term_Not_Found()
        {
            var broker = new FakeDatabaseBroker(termToReturn: null);
            var service = new GlossaryService(broker);

            await Assert.ThrowsAsync<KeyNotFoundException>(() => service.PublishAsync(999, "user1"));
        }

        [Fact]
        public async Task Publish_Fails_If_Term_Is_Empty()
        {
            var term = new GlossaryTerm
            {
                Id = 10,
                Term = "   ",
                Definition = "This definition is definitely longer than 30 characters.",
                Status = TermStatus.Draft
            };

            var broker = new FakeDatabaseBroker(term);
            var service = new GlossaryService(broker);

            await Assert.ThrowsAsync<Exception>(() => service.PublishAsync(term.Id, "user1"));
        }

        [Fact]
        public async Task Publish_Fails_If_Definition_Too_Short()
        {
            var term = new GlossaryTerm
            {
                Id = 1,
                Term = "Test",
                Definition = "Too short",
                Status = TermStatus.Draft
            };

            var broker = new FakeDatabaseBroker(term);
            var service = new GlossaryService(broker);

            await Assert.ThrowsAsync<Exception>(() => service.PublishAsync(term.Id, "user1"));
        }

        [Fact]
        public async Task Publish_Fails_If_Forbidden_Word_Present()
        {
            var term = new GlossaryTerm
            {
                Id = 2,
                Term = "Test",
                Definition = "This definition contains lorem and is long enough....",
                Status = TermStatus.Draft
            };

            var broker = new FakeDatabaseBroker(term);
            var service = new GlossaryService(broker);

            await Assert.ThrowsAsync<Exception>(() => service.PublishAsync(term.Id, "user1"));
        }

        [Fact]
        public async Task Publish_Succeeds_When_Valid()
        {
            var term = new GlossaryTerm
            {
                Id = 3,
                Term = "ValidTerm",
                Definition = "This is a valid definition that is long enough.",
                Status = TermStatus.Draft
            };

            var broker = new FakeDatabaseBroker(term);
            var service = new GlossaryService(broker);

            await service.PublishAsync(term.Id, "user1");

            Assert.Equal(TermStatus.Published, term.Status);
            Assert.True(broker.UpdateCalled);
        }

        [Fact]
        public async Task Archive_Fails_If_Term_Not_Found()
        {
            var broker = new FakeDatabaseBroker(termToReturn: null);
            var service = new GlossaryService(broker);

            await Assert.ThrowsAsync<KeyNotFoundException>(() => service.ArchiveAsync(999, "user1"));
        }

        [Fact]
        public async Task Archive_Fails_If_Not_Published()
        {
            var term = new GlossaryTerm
            {
                Id = 4,
                Status = TermStatus.Draft
            };

            var broker = new FakeDatabaseBroker(term);
            var service = new GlossaryService(broker);

            await Assert.ThrowsAsync<InvalidOperationException>(() => service.ArchiveAsync(term.Id, "user1"));
        }

        [Fact]
        public async Task Archive_Succeeds_If_Published()
        {
            var term = new GlossaryTerm
            {
                Id = 5,
                Status = TermStatus.Published
            };

            var broker = new FakeDatabaseBroker(term);
            var service = new GlossaryService(broker);

            await service.ArchiveAsync(term.Id, "user1");

            Assert.Equal(TermStatus.Archived, term.Status);
            Assert.True(broker.UpdateCalled);
        }

        [Fact]
        public async Task Delete_Fails_If_Term_Not_Found()
        {
            var broker = new FakeDatabaseBroker(termToReturn: null);
            var service = new GlossaryService(broker);

            await Assert.ThrowsAsync<KeyNotFoundException>(() => service.DeleteAsync(999, "user1"));
        }

        [Fact]
        public async Task Delete_Fails_If_Not_Draft()
        {
            var term = new GlossaryTerm
            {
                Id = 6,
                Status = TermStatus.Published,
                Author = "user1"
            };

            var broker = new FakeDatabaseBroker(term);
            var service = new GlossaryService(broker);

            await Assert.ThrowsAsync<Exception>(() => service.DeleteAsync(term.Id, "user1"));
        }

        [Fact]
        public async Task Delete_Fails_If_Not_Author()
        {
            var term = new GlossaryTerm
            {
                Id = 7,
                Status = TermStatus.Draft,
                Author = "user1"
            };

            var broker = new FakeDatabaseBroker(term);
            var service = new GlossaryService(broker);

            await Assert.ThrowsAsync<Exception>(() => service.DeleteAsync(term.Id, "otheruser"));
        }

        [Fact]
        public async Task Delete_Succeeds_If_Draft_And_Author()
        {
            var term = new GlossaryTerm
            {
                Id = 8,
                Status = TermStatus.Draft,
                Author = "user1"
            };

            var broker = new FakeDatabaseBroker(term);
            var service = new GlossaryService(broker);

            await service.DeleteAsync(term.Id, "user1");

            Assert.True(broker.DeleteCalled);
        }
    }
}
