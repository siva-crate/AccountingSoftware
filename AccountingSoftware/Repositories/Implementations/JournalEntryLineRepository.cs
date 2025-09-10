using AccountingSoftware.Models;
using AccountingSoftware.Repositories.Interfaces;
using NHibernate;
using System.Collections.Generic;
using System.Linq;

namespace AccountingSoftware.Repositories.Implementations
{
    public class JournalEntryLineRepository : IJournalEntryLineRepository
    {
        private readonly ISession _session;

        public JournalEntryLineRepository(ISession session)
        {
            _session = session;
        }

        public JournalEntryLine CreateJournalEntryLine(JournalEntryLine journalEntryLine)
        {
            using (var tx = _session.BeginTransaction())
            {
                journalEntryLine.ChartOfAccounts=_session.Get<ChartOfAccounts>(journalEntryLine.AccountID);
                journalEntryLine.JournalEntry = _session.Get<JournalEntry>(journalEntryLine.JournalID);
                _session.Save(journalEntryLine);
                tx.Commit();
                return journalEntryLine;
            }
        }

        public JournalEntryLine GetJournalEntryLineById(int lineId)
        {
            return _session.Get<JournalEntryLine>(lineId);
        }

        public List<JournalEntryLine> GetJournalEntryLinesByJournalId(int journalId)
        {
            return _session.Query<JournalEntryLine>()
                .Where(jel => jel.JournalID == journalId)
                .ToList();
        }

        public List<JournalEntryLine> GetAllJournalEntryLines()
        {
            return _session.Query<JournalEntryLine>().ToList();
        }
    }
}
