using AccountingSoftware.Models;
using AccountingSoftware.Repositories.Interfaces;
using NHibernate;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AccountingSoftware.Repositories.Implementations
{
    public class LedgerRepository : ILedgerRepository
    {
        private readonly ISession _session;

        public LedgerRepository(ISession session)
        {
            _session = session;
        }

        public Ledger CreateLedgerAccount(Ledger ledger)
        {
            using (var tx = _session.BeginTransaction())
            {
                _session.Save(ledger);
                tx.Commit();
                return ledger;
            }
        }

        public Ledger GetLedgerById(int ledgerId)
        {
            return _session.Get<Ledger>(ledgerId);
        }

        public List<Ledger> GetLedgersByJournalId(int journalId)
        {
            return _session.Query<Ledger>()
                .Where(l => l.JournalID == journalId)
                .ToList();
        }

        public List<Ledger> GetLedgersByAccountId(int accountId)
        {
            return _session.Query<Ledger>()
                .Where(l => l.AccountID == accountId)
                .ToList();
        }

        public List<Ledger> GetAllLedgers()
        {
            return _session.Query<Ledger>().ToList();
        }

        public List<Ledger> GetLedgersByEntryDate(DateTime entryDate)
        {
            return _session.Query<Ledger>()
                .Where(l => l.EntryDate.Date == entryDate.Date)
                .ToList();
        }

        public List<Ledger> GetLedgersByDateRange(DateTime startDate, DateTime endDate)
        {
            return _session.Query<Ledger>()
                .Where(l => l.EntryDate.Date >= startDate.Date && l.EntryDate.Date <= endDate.Date)
                .ToList();
        }
    }
}
