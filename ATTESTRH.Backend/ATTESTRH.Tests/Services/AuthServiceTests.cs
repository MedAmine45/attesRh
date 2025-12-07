using ATTESTRH.Core.DTOs;
using ATTESTRH.Core.Entities;
using ATTESTRH.Core.Interfaces;
using ATTESTRH.Infrastructure.Services;
using Moq;
using Xunit;

namespace ATTESTRH.Tests.Services;

public class AuthServiceTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IJwtService> _jwtServiceMock;
    private readonly AuthService _authService;

    public AuthServiceTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _jwtServiceMock = new Mock<IJwtService>();
        _authService = new AuthService(_unitOfWorkMock.Object, _jwtServiceMock.Object);
    }

    [Fact]
    public async Task LoginAsync_WithValidMatricule_ReturnsLoginResponse()
    {
        // Arrange
        var matricule = "12345";
        var user = new User
        {
            Id = 1,
            Matricule = matricule,
            Nom = "Dupont",
            Prenom = "Jean",
            IsActive = true
        };

        var request = new LoginRequestDto { Matricule = matricule };

        _unitOfWorkMock.Setup(x => x.Users.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<User, bool>>>()))
            .ReturnsAsync(new List<User> { user });

        _unitOfWorkMock.Setup(x => x.UserRoles.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<UserRole, bool>>>()))
            .ReturnsAsync(new List<UserRole>());

        _jwtServiceMock.Setup(x => x.GenerateToken(It.IsAny<User>(), It.IsAny<List<string>>(), It.IsAny<List<string>>()))
            .Returns("fake-jwt-token");

        // Act
        var result = await _authService.LoginAsync(request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("fake-jwt-token", result.Token);
        Assert.Equal(matricule, result.Matricule);
        Assert.Equal("Dupont", result.Nom);
        Assert.Equal("Jean", result.Prenom);
    }

    [Fact]
    public async Task LoginAsync_WithInvalidMatricule_ThrowsUnauthorizedAccessException()
    {
        // Arrange
        var request = new LoginRequestDto { Matricule = "invalid" };

        _unitOfWorkMock.Setup(x => x.Users.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<User, bool>>>()))
            .ReturnsAsync(new List<User>());

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => _authService.LoginAsync(request));
    }

    [Fact]
    public async Task ValidateTokenAsync_WithValidToken_ReturnsValidResult()
    {
        // Arrange
        var token = "valid-token";
        var matricule = "12345";

        _jwtServiceMock.Setup(x => x.ValidateToken(token)).Returns(true);
        _jwtServiceMock.Setup(x => x.GetMatriculeFromToken(token)).Returns(matricule);
        _jwtServiceMock.Setup(x => x.GetRolesFromToken(token)).Returns(new List<string> { "Collaborateur" });

        // Act
        var result = await _authService.ValidateTokenAsync(token);

        // Assert
        Assert.True(result.IsValid);
        Assert.Equal(matricule, result.Matricule);
        Assert.Contains("Collaborateur", result.Roles);
    }
}
