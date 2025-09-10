using AccountingSoftware.Models;
using AccountingSoftware.Repositories.Interfaces;
using AccountingSoftware.Services.Interfaces;
using System;
using System.Collections.Generic;

namespace AccountingSoftware.Services.Implementations
{
    public class LedgerService : ILedgerService
    {
        private readonly ILedgerRepository _repository;

        public LedgerService(ILedgerRepository repository)
        {
            _repository = repository;
        }

        public Ledger CreateLedgerAccount(Ledger ledger) => _repository.CreateLedgerAccount(ledger);
        public Ledger GetLedgerById(int ledgerId) => _repository.GetLedgerById(ledgerId);
        public List<Ledger> GetLedgersByJournalId(int journalId) => _repository.GetLedgersByJournalId(journalId);
        public List<Ledger> GetLedgersByAccountId(int accountId) => _repository.GetLedgersByAccountId(accountId);
        public List<Ledger> GetAllLedgers() => _repository.GetAllLedgers();
        public List<Ledger> GetLedgersByEntryDate(DateTime entryDate) => _repository.GetLedgersByEntryDate(entryDate);
        public List<Ledger> GetLedgersByDateRange(DateTime startDate, DateTime endDate) => _repository.GetLedgersByDateRange(startDate, endDate);
    }
}