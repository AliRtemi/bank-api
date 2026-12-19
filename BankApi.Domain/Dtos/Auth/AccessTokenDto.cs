using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankApi.Domain.Dtos.Auth;

public sealed record AccessTokenDto(string Token, DateTimeOffset ExpiresAt);