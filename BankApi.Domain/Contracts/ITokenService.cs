using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BankApi.Domain.Dtos.Auth;
using BankApi.Domain.Entities;

namespace BankApi.Domain.Contracts;

public interface ITokenService
{
    AccessTokenDto CreateToken(User user);
}