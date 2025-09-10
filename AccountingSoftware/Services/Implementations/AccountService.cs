using AccountingSoftware.Models;
using AccountingSoftware.Services.Interfaces;
using System;
using System.Linq;
using System.Collections.Generic;

namespace AccountingSoftware.Services.Implementations
{
    public class AccountService : IAccountService
    {
        private readonly ILedgerService _ledgerService;
        private readonly IChartOfAccountsService _chartOfAccountsService;

        public AccountService(ILedgerService ledgerService, IChartOfAccountsService chartOfAccountsService)
        {
            _ledgerService = ledgerService;
            _chartOfAccountsService = chartOfAccountsService;
        }

        public bool CalculateTrialBalance()
        {
            var ledgers = _ledgerService.GetAllLedgers();
            return IsTrialBalanceBalanced(ledgers);
        }

        public bool GetTrialBalanceByDate(DateTime startDate, DateTime endDate)
        {
            var ledgers = _ledgerService.GetLedgersByDateRange(startDate, endDate);
            return IsTrialBalanceBalanced(ledgers);
        }

        // Trial balance calculation
        private bool IsTrialBalanceBalanced(IEnumerable<Ledger> ledgers)
        {
            var grouped = ledgers.GroupBy(l => l.AccountID);

            decimal grandTotalDebit = 0, grandTotalCredit = 0;

            foreach (var group in grouped)
            {
                decimal totalDebit = group.Sum(l => l.Debit);
                decimal totalCredit = group.Sum(l => l.Credit);

                decimal debitBalance = 0, creditBalance = 0;
                if (totalDebit > totalCredit)
                    debitBalance = totalDebit - totalCredit;
                else if (totalCredit > totalDebit)
                    creditBalance = totalCredit - totalDebit;

                grandTotalDebit += debitBalance;
                grandTotalCredit += creditBalance;
            }

            return grandTotalDebit == grandTotalCredit;
        }
    }
}