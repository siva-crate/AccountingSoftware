using System;
using System.Collections.Generic;

namespace AccountingSoftware.Services.Interfaces
{
    public interface IAccountService
    {
        bool CalculateTrialBalance();
        bool GetTrialBalanceByDate(DateTime startDate, DateTime endDate);
    }
}