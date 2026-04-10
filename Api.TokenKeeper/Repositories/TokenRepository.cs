using Api.TokenKeeper.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Api.TokenKeeper.Repositories
{
    public class TokenRepository : ITokenRepository
    {
        private readonly DbContext context;

        public DbSet<Token> Tokens { get; private set; }

        public TokenRepository(DbContext dbContext)
        {
            context = dbContext;
            Tokens = dbContext.Set<Token>();
        }

        public bool Commit()
        {
            if (context.SaveChanges() <= 0)
                return false;
            return true;
        }
    }
}
