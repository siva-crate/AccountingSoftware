using AccountingSoftware.Models;
using AccountingSoftware.Models.DTO;
using System.Collections.Generic;

namespace AccountingSoftware.Services.Interfaces
{
    public interface IJournalEntryLineService
    {
        JournalEntryLineDTO CreateJournalEntryLine(JournalEntryLine journalEntryLine);
        JournalEntryLineDTO GetJournalEntryLineById(int lineId);
        List<JournalEntryLineDTO> GetJournalEntryLinesByJournalId(int journalId);
        List<JournalEntryLineDTO> GetAllJournalEntryLines();
    }
}