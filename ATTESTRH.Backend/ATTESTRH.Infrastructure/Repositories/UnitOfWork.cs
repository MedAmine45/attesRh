using ATTESTRH.Core.Entities;
using ATTESTRH.Core.Interfaces;
using ATTESTRH.Infrastructure.Data;
using Microsoft.EntityFrameworkCore.Storage;

namespace ATTESTRH.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;
    private IDbContextTransaction? _transaction;

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
        Users = new GenericRepository<User>(_context);
        Roles = new GenericRepository<Role>(_context);
        UserRoles = new GenericRepository<UserRole>(_context);
        AttestationTemplates = new GenericRepository<AttestationTemplate>(_context);
        AttestationHistories = new GenericRepository<AttestationHistory>(_context);
        ContractHistories = new GenericRepository<ContractHistory>(_context);
        Formations = new GenericRepository<Formation>(_context);
        AccessLogs = new GenericRepository<AccessLog>(_context);
    }

    public IGenericRepository<User> Users { get; private set; }
    public IGenericRepository<Role> Roles { get; private set; }
    public IGenericRepository<UserRole> UserRoles { get; private set; }
    public IGenericRepository<AttestationTemplate> AttestationTemplates { get; private set; }
    public IGenericRepository<AttestationHistory> AttestationHistories { get; private set; }
    public IGenericRepository<ContractHistory> ContractHistories { get; private set; }
    public IGenericRepository<Formation> Formations { get; private set; }
    public IGenericRepository<AccessLog> AccessLogs { get; private set; }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public async Task BeginTransactionAsync()
    {
        _transaction = await _context.Database.BeginTransactionAsync();
    }

    public async Task CommitTransactionAsync()
    {
        try
        {
            await _context.SaveChangesAsync();
            if (_transaction != null)
            {
                await _transaction.CommitAsync();
            }
        }
        catch
        {
            await RollbackTransactionAsync();
            throw;
        }
        finally
        {
            if (_transaction != null)
            {
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }
    }

    public async Task RollbackTransactionAsync()
    {
        if (_transaction != null)
        {
            await _transaction.RollbackAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public void Dispose()
    {
        _transaction?.Dispose();
        _context.Dispose();
    }
}
