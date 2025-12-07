using ATTESTRH.Core.Entities;
using ATTESTRH.Core.Interfaces;
using ATTESTRH.Infrastructure.Services;
using Moq;
using Xunit;

namespace ATTESTRH.Tests.Services;

public class UserServiceTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly UserService _userService;

    public UserServiceTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _userService = new UserService(_unitOfWorkMock.Object);
    }

    [Fact]
    public async Task GetUserByMatriculeAsync_WithValidMatricule_ReturnsUser()
    {
        // Arrange
        var matricule = "12345";
        var user = new User
        {
            Id = 1,
            Matricule = matricule,
            Nom = "Dupont",
            Prenom = "Jean",
            IsActive = true,
            Poste = "Développeur",
            Direction = "IT"
        };

        _unitOfWorkMock.Setup(x => x.Users.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<User, bool>>>()))
            .ReturnsAsync(new List<User> { user });

        _unitOfWorkMock.Setup(x => x.UserRoles.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<UserRole, bool>>>()))
            .ReturnsAsync(new List<UserRole>());

        // Act
        var result = await _userService.GetUserByMatriculeAsync(matricule);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(matricule, result.Matricule);
        Assert.Equal("Dupont", result.Nom);
        Assert.Equal("Jean", result.Prenom);
    }

    [Fact]
    public async Task IsAdministratorAsync_WithAdminRole_ReturnsTrue()
    {
        // Arrange
        var matricule = "12345";
        var user = new User { Id = 1, Matricule = matricule };
        var role = new Role { Id = 1, Name = "Administrateur" };
        var userRole = new UserRole { UserId = 1, RoleId = 1 };

        _unitOfWorkMock.Setup(x => x.Users.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<User, bool>>>()))
            .ReturnsAsync(new List<User> { user });

        _unitOfWorkMock.Setup(x => x.UserRoles.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<UserRole, bool>>>()))
            .ReturnsAsync(new List<UserRole> { userRole });

        _unitOfWorkMock.Setup(x => x.Roles.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Role, bool>>>()))
            .ReturnsAsync(new List<Role> { role });

        // Act
        var result = await _userService.IsAdministratorAsync(matricule);

        // Assert
        Assert.True(result);
    }
}
