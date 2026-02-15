using System;
using System.Collections.Generic;
using System.Runtime;
using System.Text;

namespace HamzaGamesData
{

    public static class clsGlobalClass
    {



    }

    public enum enCashType
    {
        SyriatelCash = 0,
        ShamCash = 1,
        ShamUsd = 2,
        Usdt = 3
    }

    
    public enum enTransactionType
    {
        Withdraw = 0,
        Deposit = 1
    }
    
    
    public enum enUserRole
    {
        User = 0,
        Admin = 1
    }
   
    
    public enum enAccountStatus
    {
        NotActive = 0,
        Active = 1
    }


    public enum enTransactionStatus
    {
        Pending = 0,
        Canceled = 1,
        Done = 2
    }

    public enum enOrdersStatus
    {
        BeforePending = 0,
        Pending = 1,
        Canceled = 2,
        Done = 3

    }

}
