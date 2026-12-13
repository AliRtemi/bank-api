using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankApi.Domain.Enums;

public enum AccountType
{
    Checking,
    Savings
}

public enum AccountStatus
{
    Active,
    Frozen,
    Closed
}

public enum TransactionType
{
    Deposit,
    Withdrawal,
    TransferOut,
    TransferIn
}

public enum UserRole
{
    Customer,
    Admin
}