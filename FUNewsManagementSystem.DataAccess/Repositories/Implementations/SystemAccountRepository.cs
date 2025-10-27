using FUNewsManagementSystem.DataAccess.Entities;
using FUNewsManagementSystem.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FUNewsManagementSystem.DataAccess.Repositories.Implementations
{
    public class SystemAccountRepository : ISystemAccountRepository
    {
        private readonly FUNewsManagementDbContext _context;
        private readonly ILogger<SystemAccountRepository> _logger;

        public SystemAccountRepository(FUNewsManagementDbContext context, ILogger<SystemAccountRepository> logger)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<IEnumerable<SystemAccount>> GetAllAsync()
        {
            _logger.LogInformation("Fetching all accounts");
            return await _context.SystemAccounts
                .AsNoTracking()
                .OrderBy(a => a.AccountId)
                .ToListAsync();
        }

        public async Task<SystemAccount> GetByIdAsync(short id)
        {
            _logger.LogInformation("Fetching account with ID: {AccountId}", id);
            return await _context.SystemAccounts
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.AccountId == id);
        }

        public async Task<SystemAccount> GetByEmailAsync(string email)
        {
            _logger.LogInformation("Fetching account with email: {Email}", email);
            if (string.IsNullOrWhiteSpace(email))
            {
                _logger.LogWarning("Email is empty");
                return null;
            }

            email = email.Trim().ToLower();
            return await _context.SystemAccounts
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.AccountEmail.ToLower() == email);
        }

        public async Task AddAsync(SystemAccount account)
        {
            _logger.LogInformation("Adding account: {AccountEmail}", account.AccountEmail);
            account.AccountEmail = account.AccountEmail?.Trim();
            account.AccountName = account.AccountName?.Trim();
            account.AccountRole ??= 0;

            await _context.SystemAccounts.AddAsync(account);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Account added successfully: {AccountEmail}", account.AccountEmail);
        }

        public async Task UpdateAsync(SystemAccount account)
        {
            _logger.LogInformation("Updating account: {AccountId}", account.AccountId);

            // 🔥 Clear ChangeTracker để tránh conflict
            _context.ChangeTracker.Clear();

            _context.SystemAccounts.Update(account);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Account updated successfully: {AccountId}", account.AccountId);
        }

        // 🔥 DELETE TỐI ƯU - ExecuteDeleteAsync (EF Core 7+)
        public async Task DeleteAsync(short id)
        {
            _logger.LogInformation("Deleting account: {AccountId}", id);

            var rowsAffected = await _context.SystemAccounts
                .Where(a => a.AccountId == id)
                .ExecuteDeleteAsync();

            if (rowsAffected == 0)
            {
                _logger.LogWarning("Account not found: {AccountId}", id);
                throw new KeyNotFoundException($"Account with ID {id} not found");
            }

            _logger.LogInformation("Account deleted successfully: {AccountId}", id);
        }

        // 🔥 Nếu dùng EF Core 6 trở xuống, dùng cách này
        /*
        public async Task DeleteAsync(short id)
        {
            _logger.LogInformation("Deleting account: {AccountId}", id);

            // Clear toàn bộ tracking
            _context.ChangeTracker.Clear();

            // Tạo stub entity
            var account = new SystemAccount { AccountId = id };
            _context.SystemAccounts.Remove(account);

            try
            {
                await _context.SaveChangesAsync();
                _logger.LogInformation("Account deleted successfully: {AccountId}", id);
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new KeyNotFoundException($"Account with ID {id} not found");
            }
        }
        */

        public async Task<IEnumerable<SystemAccount>> SearchAsync(string keyword, int? role)
        {
            _logger.LogInformation("Searching accounts with keyword: {Keyword}, role: {Role}", keyword, role);

            var query = _context.SystemAccounts.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                keyword = keyword.Trim();
                query = query.Where(a =>
                    a.AccountName.Contains(keyword) ||
                    a.AccountEmail.Contains(keyword));
            }

            if (role.HasValue)
                query = query.Where(a => a.AccountRole == role);

            return await query
                .OrderBy(a => a.AccountId)
                .ToListAsync();
        }

        public async Task<bool> CanDeleteAsync(short id)
        {
            _logger.LogInformation("Checking if account can be deleted: {AccountId}", id);
            return !await _context.NewsArticles
                .AsNoTracking()
                .AnyAsync(n => n.CreatedById == id || n.UpdatedById == id);
        }
    }
}