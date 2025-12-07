using ATTESTRH.Core.Entities;

namespace ATTESTRH.Core.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IGenericRepository<User> Users { get; }
    IGenericRepository<Role> Roles { get; }
    IGenericRepository<UserRole> UserRoles { get; }
    IGenericRepository<AttestationTemplate> AttestationTemplates { get; }
    IGenericRepository<AttestationHistory> AttestationHistories { get; }
    IGenericRepository<ContractHistory> ContractHistories { get; }
    IGenericRepository<Formation> Formations { get; }
    IGenericRepository<AccessLog> AccessLogs { get; }

    Task<int> SaveChangesAsync();
    Task BeginTransactionAsync();
    Task CommitTransactionAsync();
    Task RollbackTransactionAsync();
}
