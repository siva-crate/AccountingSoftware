using AccountingSoftware.Models;
using AccountingSoftware.Repositories.Interfaces;
using NHibernate;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AccountingSoftware.Repositories.Implementations
{
    public class JournalEntryRepository : IJournalEntryRepository
    {
        private readonly ISession _session;

        public JournalEntryRepository(ISession session)
        {
            _session = session;
        }

        public JournalEntry CreateJournalEntry(JournalEntry journalEntry)
        {
            using (var tx = _session.BeginTransaction())
            {
              
                _session.Save(journalEntry);
                tx.Commit();
                return journalEntry;
            }
        }

        public JournalEntry GetJournalEntryById(long journalId)
        {
            return _session.Get<JournalEntry>((int)journalId);
        }

        public JournalEntry GetJournalEntryByJournalNo(string journalNo)
        {
            return _session.Query<JournalEntry>()
                .FirstOrDefault(j => j.JournalNo == journalNo);
        }

        public List<JournalEntry> GetAllJournalEntries()
        {
            return _session.Query<JournalEntry>().ToList();
        }

        public List<JournalEntry> GetJournalEntryByEntryDate(DateTime entryDate)
        {
            return _session.Query<JournalEntry>()
                .Where(j => j.EntryDate.Date == entryDate.Date)
                .ToList();
        }

        public List<JournalEntry> GetJournalEntryByDateRange(DateTime startDate, DateTime endDate)
        {
            return _session.Query<JournalEntry>()
                .Where(j => j.EntryDate.Date >= startDate.Date && j.EntryDate.Date <= endDate.Date)
                .ToList();
        }
    }
}
