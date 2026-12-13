using BankApi.Domain.Entities;

namespace BankApi.Application.Common.Abstractions;

public interface IPasswordService
{
    string Hash(User user, string password);
    bool Verify(User user, string password);
}