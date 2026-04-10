using Api.TokenKeeper.Models;
using Api.TokenKeeper.Payloads;
using Api.TokenKeeper.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Api.TokenKeeper.Providers
{
    public class TokenProvider : ITokenProvider
    {
        private readonly ITokenRepository _tokenRepository;

        public TokenProvider([FromServices] ITokenRepository repository)
        {
            _tokenRepository = repository;
        }

        private Token Create(TokenPayload token)
        {
            Console.WriteLine("Recebi token: " + token.tokenName);

            Token tokenEntity = FactoryEntity(token);

            if (EntityCheck(tokenEntity))
                _tokenRepository.Tokens.Add(tokenEntity);

            _tokenRepository.Commit();

            return tokenEntity;
        }

        private static Token FactoryEntity(TokenPayload token)
        {
            return new Token()
            {
                type = (TokenApi)Enum.Parse(typeof(TokenApi), token.tokenName),
                token = token.token,
                companyId = token.companyId
            };
        }

        public Token Update(TokenPayload token)
        {
            var tokenSaved = GetByName((TokenApi)Enum.Parse(typeof(TokenApi), token.tokenName));

            if (tokenSaved == null)
                return Create(token);

            Token tokenEntity = FactoryEntity(token);

            if (EntityCheck(tokenEntity))
                _tokenRepository.Tokens.Update(tokenEntity);

            _tokenRepository.Commit();

            return tokenEntity;
        }

        public Token GetByName(TokenApi tokeName)
        {
            return _tokenRepository.Tokens.AsNoTracking().FirstOrDefault(t => t.type == tokeName);
        }

        private bool EntityCheck(Token token)
        {
            if (token.token.Equals(string.Empty))
                return false;
            return true;
        }
    }
}
