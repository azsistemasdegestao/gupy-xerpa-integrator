using Api.TokenKeeper.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace TestSystem
{
    public class BrinoxDB : DbContext
    {

        private readonly JsonSerializerOptions jsonOptions;


        public BrinoxDB(DbContextOptions<BrinoxDB> options) : base(options)
        {
            jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                IgnoreNullValues = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                DictionaryKeyPolicy = JsonNamingPolicy.CamelCase,
                AllowTrailingCommas = true,
            };
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            var tokens = modelBuilder.Entity<Token>();
            
            tokens.HasKey(t => t.type);
            tokens.Property(t => t.token).IsRequired();
            tokens.Property(t => t.companyId);
        }
    }
}
