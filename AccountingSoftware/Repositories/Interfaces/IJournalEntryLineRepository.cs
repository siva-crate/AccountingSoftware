using AccountingSoftware.Models;
using System.Collections.Generic;

namespace AccountingSoftware.Repositories.Interfaces
{
    public interface IJournalEntryLineRepository
    {
        JournalEntryLine CreateJournalEntryLine(JournalEntryLine journalEntryLine);
        JournalEntryLine GetJournalEntryLineById(int lineId);
        List<JournalEntryLine> GetJournalEntryLinesByJournalId(int journalId);
        List<JournalEntryLine> GetAllJournalEntryLines();
    }
}