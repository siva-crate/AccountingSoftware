using AccountingSoftware.Models;
using System;
using System.Collections.Generic;

namespace AccountingSoftware.Repositories.Interfaces
{
    public interface IJournalEntryRepository
    {
        JournalEntry CreateJournalEntry(JournalEntry journalEntry);

        JournalEntry GetJournalEntryById(long journalId);

        JournalEntry GetJournalEntryByJournalNo(string journalNo);

        List<JournalEntry> GetAllJournalEntries();

        List<JournalEntry> GetJournalEntryByEntryDate(DateTime EntryDate);

        List<JournalEntry> GetJournalEntryByDateRange(DateTime startDate , DateTime endDate);
    }
}