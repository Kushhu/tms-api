using Moq;
using Newtonsoft.Json.Linq;
using School.Data.Constants;
using School.Data.Entities;
using School.Data.Helpers;
using School.Data.Models;
using School.DB.Context;
using School.JWT;
using School.Repository;
using System.Linq.Expressions;
using System.Net;


namespace School.Tenant.Service.Test.Services
{
    [TestClass]
    public class AuthServiceTest
    {
        #region 'Mock Services Instance'
        private Mock<IRepository<User, TenantContext>> _userRepositoryMock;
        private Mock<IRepository<Role, TenantContext>> _roleRepositoryMock;
        private Mock<IRepository<Token, TenantContext>> _tokenRepositoryMock;
        private Mock<IUserService> _userServiceMock;
        private Mock<ICallerService> _callerServiceMock;
        #endregion

        #region 'Actual Service Instance'
        private AuthService _authService;
        #endregion

        #region 'Initialization'
        [TestInitialize]
        public void Initialize()
        {
            _userRepositoryMock = new Mock<IRepository<User, TenantContext>>();
            _roleRepositoryMock = new Mock<IRepository<Role, TenantContext>>();
            _tokenRepositoryMock = new Mock<IRepository<Token, TenantContext>>();
            _userServiceMock = new Mock<IUserService>();
            _callerServiceMock = new Mock<ICallerService>();

            _authService = new AuthService(
                _userRepositoryMock.Object,
                _roleRepositoryMock.Object,
                _tokenRepositoryMock.Object,
                _userServiceMock.Object,
                _callerServiceMock.Object
            );

            JwtTokenConfig.Issuer = "localhost";
            JwtTokenConfig.Audience = "localhost";
            JwtTokenConfig.Secret = "THISISTHESECRETFORJWTGENERATIONZZZZZZ";
        }
        #endregion

        #region 'GenerateAccessToken Tests'
        [TestMethod]
        public async Task GenerateAccessToken_ValidLogin_ReturnsSuccessResponseWithAccessToken()
        {
            // Arrange
            var loginRequest = new LoginRequest
            {
                UserName = "testuser",
                Password = "testpassword"
            };

            var user = new User
            {
                Uid = Guid.NewGuid(),
                Password = Utility.GetHash("testpassword"),
                InfoCode = "ADM",
                Role = "Admin"
            };

            var userDetail = new UserDetail
            {
                FirstName = "Test"
            };

            var token = new Token
            {
                AccessExpire = DateTime.UtcNow.AddMinutes(30)
            };

            _userServiceMock.Setup(x => x.GetUserByUserName(loginRequest.UserName)).ReturnsAsync(user);
            _userServiceMock.Setup(x => x.GetUserDetailByUserUid(user.Uid)).ReturnsAsync(userDetail);
            _tokenRepositoryMock.Setup(x => x.Where(It.IsAny<Expression<Func<Token, bool>>>())).ReturnsAsync(new List<Token> { token }.AsQueryable());

            // Act
            var response = await _authService.GenerateAccessToken(loginRequest);

            // Assert
            Assert.AreEqual(Status.Succeeded, response.IsSuccess);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual(Message.LoggedInSuccess, response.Message);
            Assert.IsNotNull(response.Model);
            Assert.AreEqual(token.AccessToken, response.Model.AccessToken);
        }

        [TestMethod]
        public async Task GenerateAccessToken_InvalidLogin_ReturnsFailedResponseWithUnauthorizedStatus()
        {
            // Arrange
            var loginRequest = new LoginRequest
            {
                UserName = "testuser",
                Password = "testpassword"
            };

            var user = new User
            {
                Uid = Guid.NewGuid(),
                Password = Utility.GetHash("wrongpassword"),
                InfoCode = "ADM",
                Role = "Admin"
            };

            _userServiceMock.Setup(x => x.GetUserByUserName(loginRequest.UserName)).ReturnsAsync(user);

            // Act
            var response = await _authService.GenerateAccessToken(loginRequest);

            // Assert
            Assert.AreEqual(Status.Failed, response.IsSuccess);
            Assert.AreEqual(HttpStatusCode.Unauthorized, response.StatusCode);
            Assert.AreEqual(Message.InvalidLogin, response.Message);
            Assert.IsNull(response.Model);
        }

        [TestMethod]
        public async Task GenerateAccessToken_NoUserFound_ReturnsFailedResponseWithUnauthorizedStatus()
        {
            // Arrange
            var loginRequest = new LoginRequest
            {
                UserName = "testuser",
                Password = "testpassword"
            };

            _userServiceMock.Setup(x => x.GetUserByUserName(loginRequest.UserName)).ReturnsAsync((User)null!);

            // Act
            var response = await _authService.GenerateAccessToken(loginRequest);

            // Assert
            Assert.AreEqual(Status.Failed, response.IsSuccess);
            Assert.AreEqual(HttpStatusCode.Unauthorized, response.StatusCode);
            Assert.AreEqual(Message.NoUserFound, response.Message);
            Assert.IsNull(response.Model);
        }

        [TestMethod]
        public async Task GenerateAccessToken_ValidLoginWithExpiredToken_ReturnsSuccessResponseWithNewAccessToken()
        {
            // Arrange
            var loginRequest = new LoginRequest
            {
                UserName = "testuser",
                Password = "testpassword"
            };

            var user = new User
            {
                Uid = Guid.NewGuid(),
                Password = Utility.GetHash("testpassword"),
                InfoCode = "ADM",
                Role = "Admin"
            };

            var userDetail = new UserDetail
            {
                FirstName = "Test"
            };

            var expiredToken = new Token
            {
                AccessExpire = DateTime.UtcNow.AddMinutes(-30)
            };

            var newToken = new Token
            {
                AccessExpire = DateTime.UtcNow.AddMinutes(30),
                AccessToken = "newAccessToken"
            };

            _userServiceMock.Setup(x => x.GetUserByUserName(loginRequest.UserName)).ReturnsAsync(user);
            _userServiceMock.Setup(x => x.GetUserDetailByUserUid(user.Uid)).ReturnsAsync(userDetail);
            _tokenRepositoryMock.Setup(x => x.Where(It.IsAny<Expression<Func<Token, bool>>>())).ReturnsAsync(new List<Token> { expiredToken }.AsQueryable());
            _authService.GetType().GetMethod("RenewAccessToken", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!
                .Invoke(_authService, new object[] { user, userDetail, expiredToken });

            _tokenRepositoryMock.Setup(x => x.Where(It.IsAny<Expression<Func<Token, bool>>>())).ReturnsAsync(new List<Token> { newToken }.AsQueryable());

            // Act
            var response = await _authService.GenerateAccessToken(loginRequest);

            // Assert
            Assert.AreEqual(Status.Succeeded, response.IsSuccess);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual(Message.LoggedInSuccess, response.Message);
            Assert.IsNotNull(response.Model);
            Assert.AreEqual(newToken.AccessToken, response.Model.AccessToken);
        }
        #endregion

        #region 'GenerateAccessTokenByRefreshToken Tests'
        [TestMethod]
        public async Task GenerateAccessTokenByRefreshToken_ValidRefreshToken_ReturnsSuccessResponseWithAccessToken()
        {
            // Arrange
            var refreshTokenRequest = new RefreshTokenRequest
            {
                RefreshToken = "testRefreshToken",
            };

            var user = new User
            {
                Uid = Guid.NewGuid(),
                InfoCode = "ADM",
                Role = "Admin"
            };

            var userDetail = new UserDetail
            {
                FirstName = "Test"
            };

            var token = new Token
            {
                AccessExpire = DateTime.UtcNow.AddMinutes(30),
                RefressToken = "testRefreshToken",
                RefressExpire = DateTime.UtcNow.AddMinutes(30)
            };

            _callerServiceMock.Setup(x => x.UserUid).Returns(user.Uid);
            _userServiceMock.Setup(x => x.GetAsync(user.Uid)).ReturnsAsync(user);
            _userServiceMock.Setup(x => x.GetUserDetailByUserUid(user.Uid)).ReturnsAsync(userDetail);
            _tokenRepositoryMock.Setup(x => x.Where(It.IsAny<Expression<Func<Token, bool>>>())).ReturnsAsync(new List<Token> { token }.AsQueryable());

            // Act
            var response = await _authService.GenerateAccessTokenByRefreshToken(refreshTokenRequest);

            // Assert
            Assert.AreEqual(Status.Succeeded, response.IsSuccess);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual(Message.LoggedInSuccess, response.Message);
            Assert.IsNotNull(response.Model);
            Assert.AreEqual(token.AccessToken, response.Model.AccessToken);
        }

        [TestMethod]
        public async Task GenerateAccessTokenByRefreshToken_WithValidRefreshToken_ReturnsSuccessResponse()
        {
            // Arrange
            var refreshToken = new RefreshTokenRequest
            {
                RefreshToken = "valid_refresh_token"
            };

            Guid userId = Guid.NewGuid();
            Guid tenantId = Guid.NewGuid();

            var user = new User
            {
                Uid = userId,
                TenantId = tenantId,
                Role = "Admin",
                Password = Utility.GetHash("testpassword"),
                InfoCode = "ADM"
            };

            var userDetail = new UserDetail
            {
                UserId = userId,
                FirstName = "John",
                TenantId = tenantId
            };

            var token = new Token
            {
                RefressToken = "valid_refresh_token",
                AccessExpire = Utility.GetCurrentDateTime().AddMinutes(30),
                RefressExpire = Utility.GetCurrentDateTime().AddMinutes(60)
            };

            _callerServiceMock.Setup(x => x.UserUid).Returns(user.Uid);
            _userServiceMock.Setup(x => x.GetAsync(userId)).ReturnsAsync(user);
            _userServiceMock.Setup(x => x.GetUserDetailByUserUid(userId)).ReturnsAsync(userDetail);
            _tokenRepositoryMock.Setup(x => x.Where(It.IsAny<Expression<Func<Token, bool>>>())).ReturnsAsync(new List<Token> { token }.AsQueryable());

            // Act
            var response = await _authService.GenerateAccessTokenByRefreshToken(refreshToken);

            // Assert
            Assert.AreEqual(Status.Succeeded, response.IsSuccess);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual(Message.LoggedInSuccess, response.Message);
            Assert.IsNotNull(response.Model);
        }

        [TestMethod]
        public async Task GenerateAccessTokenByRefreshToken_WithInvalidRefreshToken_ReturnsInvalidRefreshTokenResponse()
        {
            // Arrange
            var refreshToken = new RefreshTokenRequest
            {
                RefreshToken = "invalid_refresh_token"
            };

            Guid userId = Guid.NewGuid();
            Guid tenantId = Guid.NewGuid();

            var user = new User
            {
                Uid = userId,
                TenantId = tenantId,
                Role = "Admin",
                Password = Utility.GetHash("testpassword"),
                InfoCode = "ADM"
            };

            var token = new Token
            {
                RefressToken = "valid_refresh_token",
                AccessExpire = Utility.GetCurrentDateTime().AddMinutes(30),
                RefressExpire = Utility.GetCurrentDateTime().AddMinutes(60)
            };

            _callerServiceMock.Setup(x => x.UserUid).Returns(user.Uid);
            _userServiceMock.Setup(x => x.GetAsync(userId)).ReturnsAsync(user);
            _tokenRepositoryMock.Setup(x => x.Where(It.IsAny<Expression<Func<Token, bool>>>())).ReturnsAsync(new List<Token> { token }.AsQueryable());

            // Act
            var response = await _authService.GenerateAccessTokenByRefreshToken(refreshToken);

            // Assert
            Assert.AreEqual(Status.Succeeded, response.IsSuccess);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual(Message.InvalidRefreshToken, response.Message);
            Assert.IsNull(response.Model);
        }

        [TestMethod]
        public async Task GenerateAccessTokenByRefreshToken_WithExpiredRefreshToken_ReturnsRefreshTokenExpiredResponse()
        {
            // Arrange
            var refreshToken = new RefreshTokenRequest
            {
                RefreshToken = "valid_refresh_token"
            };

            Guid userId = Guid.NewGuid();
            Guid tenantId = Guid.NewGuid();

            var user = new User
            {
                Uid = userId,
                TenantId = tenantId,
                Role = "Admin",
                Password = Utility.GetHash("testpassword"),
                InfoCode = "ADM"
            };

            var token = new Token
            {
                RefressToken = "valid_refresh_token",
                AccessExpire = Utility.GetCurrentDateTime().AddMinutes(-30),
                RefressExpire = Utility.GetCurrentDateTime().AddMinutes(-60)
            };

            _callerServiceMock.Setup(x => x.UserUid).Returns(user.Uid);
            _userServiceMock.Setup(x => x.GetAsync(userId)).ReturnsAsync(user);
            _tokenRepositoryMock.Setup(x => x.Where(It.IsAny<Expression<Func<Token, bool>>>())).ReturnsAsync(new List<Token> { token }.AsQueryable());

            // Act
            var response = await _authService.GenerateAccessTokenByRefreshToken(refreshToken);

            // Assert
            Assert.AreEqual(Status.Failed, response.IsSuccess);
            Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
            Assert.AreEqual(Message.RefreshTokenExpired, response.Message);
            Assert.IsNull(response.Model);
        }

        [TestMethod]
        public async Task GenerateAccessTokenByRefreshToken_WithNoUserFound_ReturnsNoUserFoundResponse()
        {
            // Arrange
            var refreshToken = new RefreshTokenRequest
            {
                RefreshToken = "valid_refresh_token"
            };
            Guid userId = Guid.NewGuid();

            _callerServiceMock.Setup(x => x.UserUid).Returns(userId);
            _userServiceMock.Setup(x => x.GetAsync(userId)).ReturnsAsync((User)null!);

            // Act
            var response = await _authService.GenerateAccessTokenByRefreshToken(refreshToken);

            // Assert
            Assert.AreEqual(Status.Failed, response.IsSuccess);
            Assert.AreEqual(HttpStatusCode.Unauthorized, response.StatusCode);
            Assert.AreEqual(Message.NoUserFound, response.Message);
            Assert.IsNull(response.Model);
        }

        [TestMethod]
        public async Task GenerateAccessTokenByRefreshToken_WithNoTokenFound_ReturnsInvalidTokenResponse()
        {
            // Arrange
            var refreshToken = new RefreshTokenRequest
            {
                RefreshToken = "valid_refresh_token"
            };

            Guid userId = Guid.NewGuid();
            Guid tenantId = Guid.NewGuid();

            var user = new User
            {
                Uid = userId,
                TenantId = tenantId,
                Role = "Admin",
                Password = Utility.GetHash("testpassword"),
                InfoCode = "ADM"
            };

            var token = new Token
            {
                RefressToken = "valid_refresh_token",
                AccessExpire = Utility.GetCurrentDateTime().AddMinutes(-30),
                RefressExpire = Utility.GetCurrentDateTime().AddMinutes(-60)
            };

            _callerServiceMock.Setup(x => x.UserUid).Returns(userId);
            _userServiceMock.Setup(x => x.GetAsync(userId)).ReturnsAsync(user);
            _tokenRepositoryMock.Setup(x => x.Where(It.IsAny<Expression<Func<Token, bool>>>())).ReturnsAsync(new List<Token> { token }.AsQueryable());

            // Act
            var response = await _authService.GenerateAccessTokenByRefreshToken(refreshToken);

            // Assert
            Assert.AreEqual(Status.Failed, response.IsSuccess);
            Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
            Assert.AreEqual(Message.RefreshTokenExpired, response.Message);
            Assert.IsNull(response.Model);
        }
        #endregion

        #region 'Logout Tests'
        [TestMethod]
        public async Task Logout_Should_Return_Success_Response()
        {
            // Arrange
            Guid userId = Guid.NewGuid();
            Guid tenantId = Guid.NewGuid();

            var user = new User
            {
                Uid = userId,
                TenantId = tenantId,
                Role = "Admin",
                Password = Utility.GetHash("testpassword"),
                InfoCode = "ADM"
            };

            var token = new Token
            {
                Uid = Guid.NewGuid(),
                RefressToken = "valid_refresh_token",
                AccessExpire = Utility.GetCurrentDateTime().AddMinutes(-30),
                RefressExpire = Utility.GetCurrentDateTime().AddMinutes(-60)
            };

            _callerServiceMock.Setup(c => c.UserUid).Returns(user.Uid);
            _userServiceMock.Setup(u => u.GetAsync(user.Uid)).ReturnsAsync(user);
            _tokenRepositoryMock.Setup(x => x.Where(It.IsAny<Expression<Func<Token, bool>>>())).ReturnsAsync(new List<Token> { token }.AsQueryable());
            _tokenRepositoryMock.Setup(u => u.DeleteAsync(token)).ReturnsAsync(1);

            // Act
            var response = await _authService.Logout();

            // Assert
            Assert.AreEqual(Status.Succeeded, response.IsSuccess);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual(Message.LoggedOutSuccess, response.Message);
            Assert.IsNull(response.Model);
        }

        [TestMethod]
        public async Task Logout_Should_Return_Unauthorized_Response_When_User_Not_Found()
        {
            // Arrange
            Guid userId = Guid.NewGuid();
            User user = null!;
            _callerServiceMock.Setup(c => c.UserUid).Returns(userId);
            _userServiceMock.Setup(u => u.GetAsync(userId))!.ReturnsAsync(user);

            // Act
            var response = await _authService.Logout();

            // Assert
            Assert.AreEqual(Status.Failed, response.IsSuccess);
            Assert.AreEqual(HttpStatusCode.Unauthorized, response.StatusCode);
            Assert.AreEqual(Message.NoUserFound, response.Message);
            Assert.IsNull(response.Model);
        }

        [TestMethod]
        public async Task Logout_Should_Return_Unauthorized_Response_When_Token_Not_Found()
        {
            // Arrange
            Guid userId = Guid.NewGuid();
            Guid tenantId = Guid.NewGuid();

            var user = new User
            {
                Uid = userId,
                TenantId = tenantId,
                Role = "Admin",
                Password = Utility.GetHash("testpassword"),
                InfoCode = "ADM"
            };

            Token token = null!;

            _callerServiceMock.Setup(c => c.UserUid).Returns(user.Uid);
            _userServiceMock.Setup(u => u.GetAsync(user.Uid)).ReturnsAsync(user);
            _tokenRepositoryMock.Setup(x => x.Where(It.IsAny<Expression<Func<Token, bool>>>())).ReturnsAsync(new List<Token> { token }.AsQueryable());

            // Act
            var response = await _authService.Logout();

            // Assert
            Assert.AreEqual(Status.Succeeded, response.IsSuccess);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual(Message.LoggedOutSuccess, response.Message);
            Assert.IsNull(response.Model);
        }
        #endregion

        [TestMethod]
        public async Task GetLoggedInUserRole_ShouldReturnFailResponse_WhenUserIsNull()
        {
            // Arrange
            Guid userId = Guid.NewGuid();
            User user = null;

            var token = new Token
            {
                Uid = Guid.NewGuid(),
                RefressToken = "valid_refresh_token",
                AccessExpire = Utility.GetCurrentDateTime().AddMinutes(-30),
                RefressExpire = Utility.GetCurrentDateTime().AddMinutes(-60)
            };

            _callerServiceMock.Setup(c => c.UserUid).Returns(userId);
            _userServiceMock.Setup(u => u.GetAsync(userId))!.ReturnsAsync(user);

            // Act
            var response = await _authService.GetLoggedInUserRole();

            // Assert
            Assert.AreEqual(Status.Failed, response.IsSuccess);
            Assert.AreEqual(HttpStatusCode.Unauthorized, response.StatusCode);
            Assert.AreEqual(Message.NoUserFound, response.Message);
            Assert.IsNull(response.Model);
        }

        [TestMethod]
        public async Task GetLoggedInUserRole_ShouldReturnFailResponse_WhenTokenIsNull()
        {
            // Arrange
            Guid userId = Guid.NewGuid();
            Guid tenantId = Guid.NewGuid();

            var user = new User
            {
                Uid = userId,
                TenantId = tenantId,
                Role = "Admin",
                Password = Utility.GetHash("testpassword"),
                InfoCode = "ADM"
            };

            Token token = null!;

            _callerServiceMock.Setup(c => c.UserUid).Returns(user.Uid);
            _userServiceMock.Setup(u => u.GetAsync(user.Uid)).ReturnsAsync(user);
            _tokenRepositoryMock.Setup(x => x.Where(It.IsAny<Expression<Func<Token, bool>>>())).ReturnsAsync(new List<Token> { token }.AsQueryable());

            // Act
            var response = await _authService.GetLoggedInUserRole();

            // Assert
            Assert.AreEqual(Status.Failed, response.IsSuccess);
            Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
            Assert.AreEqual(Message.NotFound, response.Message);
            Assert.IsNull(response.Model);
        }

        [TestMethod]
        public async Task GetLoggedInUserRole_ShouldReturnSuccessResponse_WhenTokenIsValid()
        {
            // Arrange
            Guid userId = Guid.NewGuid();
            Guid tenantId = Guid.NewGuid();

            var user = new User
            {
                Uid = userId,
                TenantId = tenantId,
                Role = "Admin",
                Password = Utility.GetHash("testpassword"),
                InfoCode = "ADM"
            };

            var token = new Token
            {
                Uid = Guid.NewGuid(),
                RefressToken = "valid_refresh_token",
                AccessExpire = Utility.GetCurrentDateTime().AddMinutes(-30),
                RefressExpire = Utility.GetCurrentDateTime().AddMinutes(-60)
            };

            _callerServiceMock.Setup(c => c.UserUid).Returns(user.Uid);
            _callerServiceMock.Setup(c => c.Role).Returns(user.Role);
            _userServiceMock.Setup(u => u.GetAsync(user.Uid)).ReturnsAsync(user);
            _tokenRepositoryMock.Setup(x => x.Where(It.IsAny<Expression<Func<Token, bool>>>())).ReturnsAsync(new List<Token> { token }.AsQueryable());

            // Act
            var response = await _authService.GetLoggedInUserRole();

            // Assert
            Assert.AreEqual(Status.Succeeded, response.IsSuccess);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual(user.Role, response.Model);
        }
    }
}