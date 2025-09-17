using AccountingSoftware.Models;
using AccountingSoftware.Models.DTO;
using System.Collections.Generic;

namespace AccountingSoftware.Services.Interfaces
{
    public interface IJournalEntryService
    {
        JournalEntryDTO CreateJournalEntry(AddJournalEntryDTO journalEntry);
        JournalEntryDTO GetJournalEntryById(long journalId);
        JournalEntryDTO GetJournalEntryByJournalNo(string journalNo);
        List<JournalEntryDTO> GetAllJournalEntries();
        List<JournalEntryDTO> GetJournalEntryByEntryDate(System.DateTime entryDate);
        List<JournalEntryDTO> GetJournalEntryByDateRange(System.DateTime startDate, System.DateTime endDate);

        List<JournalEntryRowDto> GetByJournalEntryRows();
    }
}