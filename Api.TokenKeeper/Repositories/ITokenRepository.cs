using Api.TokenKeeper.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Api.TokenKeeper.Repositories
{
    public interface ITokenRepository
    {
        DbSet<Token> Tokens { get; }
        bool Commit();
    }
}
