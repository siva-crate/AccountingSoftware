using AccountingSoftware.Models;
using System;
using System.Collections.Generic;

namespace AccountingSoftware.Repositories.Interfaces
{
    public interface ILedgerRepository
    {
        Ledger CreateLedgerAccount(Ledger ledger);
        Ledger GetLedgerById(int ledgerId);
        List<Ledger> GetLedgersByJournalId(int journalId);
        List<Ledger> GetLedgersByAccountId(int accountId);
        List<Ledger> GetAllLedgers();
        List<Ledger> GetLedgersByEntryDate(DateTime entryDate);
        List<Ledger> GetLedgersByDateRange(DateTime startDate, DateTime endDate);
    }
}