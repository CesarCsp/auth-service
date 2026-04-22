//namespace AuthService.Infrastructure.Persistence.Repositories;

//using AuthService.Domain.Entities;
//using AuthService.Domain.Repositories;
//using AuthService.Infrastructure.Persistence;
//using Microsoft.EntityFrameworkCore;

///// <summary>
///// ⚠️ DEPRECADO: Ya no se usa este repositorio.
///// Los refresh tokens se almacenan en Redis via RedisService
///// </summary>
//[Obsolete("Use RedisService instead. This repository is no longer used.")]
//public class RefreshTokenRepository : IRefreshTokenRepository
//{
//    private readonly AuthDbContext _dbContext;

//    public RefreshTokenRepository(AuthDbContext dbContext)
//    {
//        _dbContext = dbContext;
//    }

//    public async Task AddRefreshTokenAsync(RefreshToken refreshToken)
//    {
//        await _dbContext.RefreshTokens.AddAsync(refreshToken);
//        await _dbContext.SaveChangesAsync();
//    }

//    public async Task<RefreshToken?> GetRefreshTokenAsync(string token)
//    {
//        return await _dbContext.RefreshTokens
//            .FirstOrDefaultAsync(rt => rt.Token == token);
//    }

//    public async Task RevokeRefreshTokenAsync(string token)
//    {
//        var refreshToken = await GetRefreshTokenAsync(token);
//        if (refreshToken != null)
//        {
//            refreshToken.Revoke();
//            _dbContext.RefreshTokens.Update(refreshToken);
//            await _dbContext.SaveChangesAsync();
//        }
//    }

//    public async Task<List<RefreshToken>> GetUserRefreshTokensAsync(Guid userId)
//    {
//        return await _dbContext.RefreshTokens
//            .Where(rt => rt.UserId == userId && !rt.IsRevoked)
//            .ToListAsync();
//    }
//}