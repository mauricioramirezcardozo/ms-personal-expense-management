using Core.Entities;
using Core.Interfaces.Repository;
using Core.Request;
using Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class UserRepository(ApplicationDbContext context) : IUserRepository
{
    public async Task<User> GetUserByEmail(string email, CancellationToken cancellationToken)
    {
        return await context.Users.FirstOrDefaultAsync(u => u.Email == email, cancellationToken);
    }

    public async Task<int> UpdateUserPassword(User user, CancellationToken cancellationToken)
    {
        return await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<User> CreateUser(User user, CancellationToken cancellationToken)
    {
        await context.Users.AddAsync(user, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return user;
    }

    public async Task<int> UpdateUser(User user, CancellationToken cancellationToken)
    {
        return await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<List<User>> GetUsers(UserPaginationRequest userPaginationRequest, CancellationToken cancellationToken)
    {
        return await context.Users
            .Where(x => x.IsBlocked == userPaginationRequest.IsBlocked)
            .Where(x => x.IsDeleted == userPaginationRequest.IsDeleted)
            .OrderBy(x => x.Id)
            .Skip((userPaginationRequest.Page - 1) * userPaginationRequest.PageSize)
            .Take(userPaginationRequest.PageSize)
            .ToListAsync(cancellationToken);
    }
}