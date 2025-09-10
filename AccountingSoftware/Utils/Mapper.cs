using AccountingSoftware.Models;
using AccountingSoftware.Models.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AccountingSoftware.Utils
{
    public static class Mapper
    {
        public static ChartOfAccountsDTO ToDto(ChartOfAccounts entity)
        {
            if (entity == null) return null;

            return new ChartOfAccountsDTO
            {
                AccountID = entity.AccountID,
                AccountCode = entity.AccountCode,
                AccountName = entity.AccountName,
                AccountType = entity.AccountType,
                IsActive = entity.IsActive,
                CreatedAt = entity.CreatedAt,  // formatting handled in DTO
                OpeningBalance = entity.OpeningBalance,
                Description = entity.Description
            };
        }

        public static JournalEntryDTO ToDto(JournalEntry entity)
        {
            if (entity == null) return null;

            return new JournalEntryDTO
            {
                JournalID = entity.JournalID,
                JournalNo = entity.JournalNo,
                EntryDate = entity.EntryDate,
                Description = entity.Description,
                CreatedAt = entity.CreatedAt
            };
        }

        public static JournalEntryLineDTO ToDto(JournalEntryLine entity)
        {
            if (entity == null) return null;

            return new JournalEntryLineDTO
            {
                LineID = entity.LineID,
                JournalID = entity.JournalID,
                AccountID = entity.AccountID,
                Debit = entity.Debit,
                Credit = entity.Credit,
                LF = entity.LF,
                CreatedAt = entity.CreatedAt
            };
        }

        public static LedgerDTO ToDTO(Ledger entity)
        {
            if (entity == null) return null;

            return new LedgerDTO
            {
                LedgerID = entity.LedgerID,
                AccountID = entity.AccountID,
                JournalID = entity.JournalID,
                EntryDate = entity.EntryDate,
                Debit = entity.Debit,
                Credit = entity.Credit,
                RunningBalance = entity.RunningBalance
            };
        }

        

        public static JournalEntry ToEntity(JournalEntryDTO dto)
        {
            if (dto == null) return null;

            return new JournalEntry
            {
                JournalID = dto.JournalID,  // For create this will be 0
                JournalNo = dto.JournalNo,
                EntryDate = dto.EntryDate,
                Description = dto.Description,
                CreatedAt = dto.CreatedAt
            };
        }

        public static JournalEntry ToEntity(AddJournalEntryDTO dto)
        {
            if (dto == null) return null;

            return new JournalEntry
            {
                JournalID = dto.JournalID,  // For create this will be 0
                JournalNo = dto.JournalNo,
                EntryDate = dto.EntryDate,
                Description = dto.Description,
                CreatedAt = dto.CreatedAt
            };
        }


        public static ChartOfAccounts ToEntity(ChartOfAccountsDTO dto)
        {
            if (dto == null) return null;

            return new ChartOfAccounts
            {
                AccountID = dto.AccountID,       // 0 for create, populated for update
                AccountCode = dto.AccountCode,
                AccountName = dto.AccountName,
                AccountType = dto.AccountType,
                IsActive = dto.IsActive,
                CreatedAt = dto.CreatedAt,
                OpeningBalance = dto.OpeningBalance,
                Description = dto.Description
            };
        }



        // DTO → Entity
        public static JournalEntryLine ToEntity(JournalEntryLineDTO dto)
        {
            if (dto == null) return null;

            return new JournalEntryLine
            {
                LineID = dto.LineID,       // 0 for create
                JournalID = dto.JournalID,
                AccountID = dto.AccountID,
                Debit = dto.Debit,
                Credit = dto.Credit,
                LF = dto.LF,
                CreatedAt = dto.CreatedAt
            };
        }


        public static Ledger ToEntity(LedgerDTO dto)
        {
            if (dto == null) return null;

            return new Ledger
            {
                LedgerID = dto.LedgerID,   // 0 for new
                AccountID = dto.AccountID,
                JournalID = dto.JournalID,
                EntryDate = dto.EntryDate,
                Debit = dto.Debit,
                Credit = dto.Credit,
                RunningBalance = dto.RunningBalance
            };
        }

    }
}