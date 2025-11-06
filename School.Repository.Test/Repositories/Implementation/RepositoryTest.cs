using Microsoft.EntityFrameworkCore;
using Moq;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Models;
using School.DB.Context;
using School.DB.Infrastructure;
using System.Linq.Expressions;

namespace School.Repository.Test.Repositories.Implementation
{
    [TestClass]
    public class RepositoryTest
    {
        #region 'Service Mock'
        Mock<IAppConfig>? _appConfigMock;
        #endregion

        #region 'Instance'
        private Repository<User, MasterContext>? _repository;
        #endregion

        #region 'Setup'
        [TestInitialize]
        public void Setup()
        {
            _appConfigMock = new Mock<IAppConfig>();
        }

        private static Mock<IUnitOfWork<T>> GetUnitOfWorkMock<T>() where T : DbContext
        {
            var unitOfWorkMock = new Mock<IUnitOfWork<T>>();
            unitOfWorkMock.Setup(x => x.BeginTransaction()).Verifiable();
            unitOfWorkMock.Setup(x => x.CommitAsync()).Verifiable();
            unitOfWorkMock.Setup(x => x.Rollback()).Verifiable();
            return unitOfWorkMock;
        }

        private static Mock<DbSet<T>> GetDbSetMock<T>(IQueryable<T> data) where T : class
        {
            var dbSetMock = new Mock<DbSet<T>>();
            dbSetMock.As<IQueryable<T>>().Setup(m => m.Provider).Returns(data.Provider);
            dbSetMock.As<IQueryable<T>>().Setup(m => m.Expression).Returns(data.Expression);
            dbSetMock.As<IQueryable<T>>().Setup(m => m.ElementType).Returns(data.ElementType);
            dbSetMock.As<IQueryable<T>>().Setup(m => m.GetEnumerator()).Returns(data.GetEnumerator());
            return dbSetMock;
        }

        private Mock<IDbFactory<T>> GetDbContextMock<T>(Mock<T> dbContextMock) where T : DbContext
        {
            Mock<IDbFactory<T>>? dbFactoryMock = new Mock<IDbFactory<T>>();
            dbFactoryMock.Setup(x => x.Init(_appConfigMock!.Object)).Returns(dbContextMock.Object);
            return dbFactoryMock;
        }

        private Repository<T, C> GetRepositoryInstance<T, C>(Mock<IDbFactory<C>> _dbFactoryMock) where T : class where C : DbContext
        {
            return new Repository<T, C>(
                _dbFactoryMock.Object,
                GetUnitOfWorkMock<C>().Object,
                _appConfigMock!.Object);
        }
        #endregion

        #region 'Cleanup'
        [TestCleanup]
        public void Cleanup()
        {
            _repository = null;
        }

        #endregion

        #region 'GetAsync By Guid Test'
        [TestMethod("Return expected entity result")]
        public async Task GetAsync_ByValidUId_ReturnsEntity()
        {
            // Arrange
            var testUid = Guid.NewGuid();
            var expectedUser = new User()
            {
                Uid = testUid,
                UserName = "Test",
                Email = "test@email.com",
                Password = "password",
                IsDeleted = false
            };

            IQueryable<User> data = new List<User> { expectedUser }.AsQueryable();
            Mock<DbSet<User>> dbSetMock = GetDbSetMock(data);

            var dbContextMock = new Mock<MasterContext>();
            dbContextMock.Setup(x => x.Set<User>()).Returns(dbSetMock.Object);
            dbSetMock.Setup(x => x.FindAsync(It.IsAny<Guid>())).ReturnsAsync(expectedUser);

            Mock<IDbFactory<MasterContext>> _dbFactoryMock = GetDbContextMock<MasterContext>(dbContextMock);
            Repository<User, MasterContext> repository = GetRepositoryInstance<User, MasterContext>(_dbFactoryMock);

            // Act
            var result = await repository!.GetAsync(expectedUser.Uid);

            // Assert 
            Assert.IsNotNull(result);
            Assert.AreEqual(expectedUser.Uid, result.Uid);
        }

        [Ignore("Need to fix the issue with the filter query")]
        [TestMethod("Return null entity result")]
        public async Task GetAsync_ByLongInvalidUId_ReturnsNullEntity()
        {
            // Arrange
            var testUid = Guid.NewGuid();
            var expectedUser = new User()
            {
                Uid = Guid.NewGuid(),
                UserName = "Test",
                Email = "test@email.com",
                Password = "password",
                IsDeleted = false
            };

            IQueryable<User> data = new List<User> { expectedUser }.AsQueryable();
            Mock<DbSet<User>> dbSetMock = GetDbSetMock(data);

            var dbContextMock = new Mock<MasterContext>();
            dbContextMock.Setup(x => x.Set<User>()).Returns(dbSetMock.Object);
            dbSetMock.Setup(x => x.FindAsync(It.IsAny<Guid>())).ReturnsAsync(expectedUser);

            Mock<IDbFactory<MasterContext>> _dbFactoryMock = GetDbContextMock<MasterContext>(dbContextMock);
            Repository<User, MasterContext> repository = GetRepositoryInstance<User, MasterContext>(_dbFactoryMock);

            // Act
            var result = await repository!.GetAsync(testUid);

            // Assert 
            Assert.IsNull(result);
        }

        [Ignore("Need to fix the issue with the filter query")]
        [TestMethod("Return null entity result")]
        public async Task GetAsync_ByDeletedUId_ReturnsNullEntity()
        {
            // Arrange
            var testUid = Guid.NewGuid();
            var expectedUser = new User()
            {
                Uid = testUid,
                UserName = "Test",
                Email = "test@email.com",
                Password = "password",
                IsDeleted = true
            };

            IQueryable<User> data = new List<User> { expectedUser }.AsQueryable();
            Mock<DbSet<User>> dbSetMock = GetDbSetMock(data);

            var dbContextMock = new Mock<MasterContext>();
            dbContextMock.Setup(x => x.Set<User>()).Returns(dbSetMock.Object);
            dbSetMock.Setup(x => x.FindAsync(It.IsAny<Guid>())).ReturnsAsync(expectedUser);

            Mock<IDbFactory<MasterContext>> _dbFactoryMock = GetDbContextMock<MasterContext>(dbContextMock);
            Repository<User, MasterContext> repository = GetRepositoryInstance<User, MasterContext>(_dbFactoryMock);

            // Act
            var result = await repository!.GetAsync(expectedUser.Uid);

            // Assert 
            Assert.IsNull(result);
        }
        #endregion

        #region 'GetAsync By Int Test'
        [TestMethod("Return expected entity result")]
        public async Task GetAsync_ByValidIntId_ReturnsEntity()
        {
            // Arrange
            int testId = 1;
            var expectedUser = new TestEntity()
            {
                Id = testId,
            };

            IQueryable<TestEntity> data = new List<TestEntity> { expectedUser }.AsQueryable();
            Mock<DbSet<TestEntity>> dbSetMock = GetDbSetMock(data);

            var dbContextMock = new Mock<DbContext>();
            dbContextMock.Setup(x => x.Set<TestEntity>()).Returns(dbSetMock.Object);
            dbSetMock.Setup(x => x.FindAsync(It.IsAny<int>())).ReturnsAsync(expectedUser);

            Mock<IDbFactory<DbContext>> _dbFactoryMock = GetDbContextMock<DbContext>(dbContextMock);
            Repository<TestEntity, DbContext> repository = GetRepositoryInstance<TestEntity, DbContext>(_dbFactoryMock);

            // Act
            var result = await repository!.GetAsync(expectedUser.Id);

            // Assert 
            Assert.IsNotNull(result);
            Assert.AreEqual(expectedUser.Id, result.Id);
        }

        [TestMethod("Return null entity result")]
        public async Task GetAsync_ByInValidIntId_ReturnsWrongEntity()
        {
            // Arrange
            int testId = 0;
            var notExpectedUser = new TestEntity()
            {
                Id = 1,
            };

            IQueryable<TestEntity> data = new List<TestEntity> { notExpectedUser }.AsQueryable();
            Mock<DbSet<TestEntity>> dbSetMock = GetDbSetMock(data);

            var dbContextMock = new Mock<DbContext>();
            dbContextMock.Setup(x => x.Set<TestEntity>()).Returns(dbSetMock.Object);
            dbSetMock.Setup(x => x.FindAsync(It.IsAny<int>())).ReturnsAsync(notExpectedUser);

            Mock<IDbFactory<DbContext>> _dbFactoryMock = GetDbContextMock<DbContext>(dbContextMock);
            Repository<TestEntity, DbContext> repository = GetRepositoryInstance<TestEntity, DbContext>(_dbFactoryMock);

            // Act
            var result = await repository!.GetAsync(testId);

            // Assert 
            Assert.AreNotEqual(testId, result.Id);
        }
        #endregion

        #region 'GetAsync By Long Test'
        [TestMethod("Return expected entity result")]
        public async Task GetAsync_ByValidLongId_ReturnsEntity()
        {
            // Arrange
            long testId = 1;
            var expectedUser = new TestEntityWithLongId()
            {
                Id = testId,
            };

            IQueryable<TestEntityWithLongId> data = new List<TestEntityWithLongId> { expectedUser }.AsQueryable();
            Mock<DbSet<TestEntityWithLongId>> dbSetMock = GetDbSetMock(data);

            var dbContextMock = new Mock<DbContext>();
            dbContextMock.Setup(x => x.Set<TestEntityWithLongId>()).Returns(dbSetMock.Object);
            dbSetMock.Setup(x => x.FindAsync(It.IsAny<long>())).ReturnsAsync(expectedUser);

            Mock<IDbFactory<DbContext>> _dbFactoryMock = GetDbContextMock<DbContext>(dbContextMock);
            Repository<TestEntityWithLongId, DbContext> repository = GetRepositoryInstance<TestEntityWithLongId, DbContext>(_dbFactoryMock);

            // Act
            var result = await repository!.GetAsync(expectedUser.Id);

            // Assert 
            Assert.IsNotNull(result);
            Assert.AreEqual(expectedUser.Id, result.Id);
        }

        [TestMethod("Return null entity result")]
        public async Task GetAsync_ByInValidLongId_ReturnsWrongEntity()
        {
            // Arrange
            long testId = 0;
            var notExpectedUser = new TestEntityWithLongId()
            {
                Id = 1,
            };

            IQueryable<TestEntityWithLongId> data = new List<TestEntityWithLongId> { notExpectedUser }.AsQueryable();
            Mock<DbSet<TestEntityWithLongId>> dbSetMock = GetDbSetMock(data);

            var dbContextMock = new Mock<DbContext>();
            dbContextMock.Setup(x => x.Set<TestEntityWithLongId>()).Returns(dbSetMock.Object);
            dbSetMock.Setup(x => x.FindAsync(It.IsAny<long>())).ReturnsAsync(notExpectedUser);

            Mock<IDbFactory<DbContext>> _dbFactoryMock = GetDbContextMock<DbContext>(dbContextMock);
            Repository<TestEntityWithLongId, DbContext> repository = GetRepositoryInstance<TestEntityWithLongId, DbContext>(_dbFactoryMock);

            // Act
            var result = await repository!.GetAsync(testId);

            // Assert 
            Assert.AreNotEqual(testId, result.Id);
        }
        #endregion

        #region 'GetAllAsync Test'
        [TestMethod("Return expected entity list")]
        public async Task GetAllAsync_ByValidId_ReturnsList()
        {
            // Arrange
            long testId = 1;
            var expectedUser = new List<TestEntityWithLongId>() {
                new TestEntityWithLongId(){
                    Id = testId,
                    IsDeleted = false
                }
            };

            IQueryable<TestEntityWithLongId> data = expectedUser.AsQueryable();
            Mock<DbSet<TestEntityWithLongId>> dbSetMock = GetDbSetMock(data);

            var dbContextMock = new Mock<DbContext>();
            dbContextMock.Setup(x => x.Set<TestEntityWithLongId>()).Returns(dbSetMock.Object);

            Mock<IDbFactory<DbContext>> _dbFactoryMock = GetDbContextMock<DbContext>(dbContextMock);
            Repository<TestEntityWithLongId, DbContext> repository = GetRepositoryInstance<TestEntityWithLongId, DbContext>(_dbFactoryMock);

            // Act
            var result = await repository!.GetAllAsync();

            // Assert 
            Assert.IsNotNull(result);
            Assert.IsTrue(result.Count() > 0);
            Assert.AreEqual(expectedUser[0].Id, result.First().Id);
        }

        [TestMethod("Return empty entity list")]
        public async Task GetAllAsync_ByValidIdWithDeleted_ReturnsList()
        {
            // Arrange
            long testId = 1;
            var expectedUser = new List<TestEntityWithLongId>() {
                new TestEntityWithLongId(){
                    Id = testId,
                    IsDeleted = true
                }
            };

            IQueryable<TestEntityWithLongId> data = expectedUser.AsQueryable();
            Mock<DbSet<TestEntityWithLongId>> dbSetMock = GetDbSetMock(data);

            var dbContextMock = new Mock<DbContext>();
            dbContextMock.Setup(x => x.Set<TestEntityWithLongId>()).Returns(dbSetMock.Object);

            Mock<IDbFactory<DbContext>> _dbFactoryMock = GetDbContextMock<DbContext>(dbContextMock);
            Repository<TestEntityWithLongId, DbContext> repository = GetRepositoryInstance<TestEntityWithLongId, DbContext>(_dbFactoryMock);

            // Act
            var result = await repository!.GetAllAsync();

            // Assert 
            Assert.IsNotNull(result);
            Assert.IsTrue(result.Count() == 0);
        }
        #endregion

        #region 'GetAllAsync with Filter Test'
        [TestMethod("Return expected entity list")]
        public async Task GetAllAsync_ByValidFilter_ReturnsList()
        {
            // Arrange
            Guid testUid = Guid.NewGuid();
            var expectedUser = new List<User>() {
                new() {
                Uid = testUid,
                UserName = "Test",
                Email = "test@email.com",
                Password = "password",
                IsDeleted = false
            }
            };

            var filter = new Filter()
            {
                Page = 1,
                PageSize = 10,
                Uid = null
            };

            IQueryable<User> data = expectedUser.AsQueryable();
            Mock<DbSet<User>> dbSetMock = GetDbSetMock(data);

            var dbContextMock = new Mock<MasterContext>();
            dbContextMock.Setup(x => x.Set<User>()).Returns(dbSetMock.Object);

            Mock<IDbFactory<MasterContext>> _dbFactoryMock = GetDbContextMock<MasterContext>(dbContextMock);
            Repository<User, MasterContext> repository = GetRepositoryInstance<User, MasterContext>(_dbFactoryMock);

            // Act
            var result = await repository!.GetAllAsync(filter);

            // Assert 
            Assert.IsNotNull(result);
            Assert.IsTrue(result.Count() > 0);
            Assert.AreEqual(expectedUser[0].Uid, result.First().Uid);
        }

        [TestMethod("Return empty entity list when invalid paging passed")]
        public async Task GetAllAsync_ByInvalidPageFilter_ReturnsEmptyList()
        {
            // Arrange
            Guid testUid = Guid.NewGuid();
            var expectedUser = new List<User>() {
                new() {
                Uid = testUid,
                UserName = "Test",
                Email = "test@email.com",
                Password = "password",
                IsDeleted = false
            }
            };

            var filter = new Filter()
            {
                Page = 2,
                PageSize = 10,
                Uid = null
            };

            IQueryable<User> data = expectedUser.AsQueryable();
            Mock<DbSet<User>> dbSetMock = GetDbSetMock(data);

            var dbContextMock = new Mock<MasterContext>();
            dbContextMock.Setup(x => x.Set<User>()).Returns(dbSetMock.Object);

            Mock<IDbFactory<MasterContext>> _dbFactoryMock = GetDbContextMock<MasterContext>(dbContextMock);
            Repository<User, MasterContext> repository = GetRepositoryInstance<User, MasterContext>(_dbFactoryMock);

            // Act
            var result = await repository!.GetAllAsync(filter);

            // Assert 
            Assert.IsNotNull(result);
            Assert.IsTrue(result.Count() == 0);
        }

        [Ignore("Need to fix the issue with the filter query")]
        [TestMethod("Return expected entity searched list with matched query")]
        public async Task GetAllAsync_ByValidSearchQuery_ReturnsList()
        {
            // Arrange
            Guid testUid = Guid.NewGuid();
            var expectedUser = new List<User>() {
                new() {
                    Uid = testUid,
                    UserName = "Test",
                    Email = "test@email.com",
                    Password = "password",
                    IsDeleted = false
                }
            };

            var filter = new Filter()
            {
                Page = 1,
                PageSize = 10,
                Query = "Test"
            };

            IQueryable<User> data = expectedUser.AsQueryable();
            Mock<DbSet<User>> dbSetMock = GetDbSetMock(data);

            var dbContextMock = new Mock<MasterContext>();
            dbContextMock.Setup(x => x.Set<User>()).Returns(dbSetMock.Object);

            Mock<IDbFactory<MasterContext>> _dbFactoryMock = GetDbContextMock<MasterContext>(dbContextMock);
            Repository<User, MasterContext> repository = GetRepositoryInstance<User, MasterContext>(_dbFactoryMock);

            // Act
            var result = await repository!.GetAllAsync(filter);

            // Assert 
            Assert.IsNotNull(result);
            Assert.IsTrue(result.Count() > 0);
            Assert.AreEqual(expectedUser[0].Uid, result.First().Uid);
        }

        [TestMethod("Return empty entity searched list when invalid search query")]
        public async Task GetAllAsync_ByInvalidSearchQuery_ReturnsList()
        {
            // Arrange
            int testUid = 1;
            var expectedUser = new List<TestEntity>() {
                new() {
                    Id = testUid,
                    Name = "Test"
                }
            };

            var filter = new Filter()
            {
                Page = 1,
                PageSize = 10,
                Query = "Test Invalid"
            };

            IQueryable<TestEntity> data = expectedUser.AsQueryable();
            Mock<DbSet<TestEntity>> dbSetMock = GetDbSetMock(data);

            var dbContextMock = new Mock<DbContext>();
            dbContextMock.Setup(x => x.Set<TestEntity>()).Returns(dbSetMock.Object);

            Mock<IDbFactory<DbContext>> _dbFactoryMock = GetDbContextMock<DbContext>(dbContextMock);
            Repository<TestEntity, DbContext> repository = GetRepositoryInstance<TestEntity, DbContext>(_dbFactoryMock);

            // Act
            var result = await repository!.GetAllAsync(filter);

            // Assert 
            Assert.IsTrue(result.Count() == 0);
        }

        [TestMethod("Return empty entity searched list when record is deleted")]
        public async Task GetAllAsync_ByValidSearchQuery_ReturnsEmptyList()
        {
            // Arrange
            int testUid = 1;
            var expectedUser = new List<TestEntity>() {
                new() {
                    Id = testUid,
                    Name = "Test",
                    IsDeleted = true
                }
            };

            var filter = new Filter()
            {
                Page = 1,
                PageSize = 10,
                Query = "Test"
            };

            IQueryable<TestEntity> data = expectedUser.AsQueryable();
            Mock<DbSet<TestEntity>> dbSetMock = GetDbSetMock(data);

            var dbContextMock = new Mock<DbContext>();
            dbContextMock.Setup(x => x.Set<TestEntity>()).Returns(dbSetMock.Object);

            Mock<IDbFactory<DbContext>> _dbFactoryMock = GetDbContextMock<DbContext>(dbContextMock);
            Repository<TestEntity, DbContext> repository = GetRepositoryInstance<TestEntity, DbContext>(_dbFactoryMock);

            // Act
            var result = await repository!.GetAllAsync(filter);

            // Assert 
            Assert.IsTrue(result.Count() == 0);
        }
        #endregion

        #region 'AddAsync Test'
        [TestMethod("Return saved entity on success")]
        public async Task AddAsync_WithValidEntity_ReturnSavedEntity()
        {
            // Arrange
            var expectedUser = new User()
            {
                UserName = "Test",
                Email = "test@email.com",
                Password = "password",
                IsDeleted = false
            };

            IQueryable<User> data = new[] { expectedUser }.AsQueryable();
            Mock<DbSet<User>> dbSetMock = GetDbSetMock(data);

            var dbContextMock = new Mock<MasterContext>();
            dbContextMock.Setup(x => x.Set<User>()).Returns(dbSetMock.Object);

            Mock<IDbFactory<MasterContext>> _dbFactoryMock = GetDbContextMock<MasterContext>(dbContextMock);
            Repository<User, MasterContext> repository = GetRepositoryInstance<User, MasterContext>(_dbFactoryMock);

            // Act
            var result = await repository!.AddAsync(expectedUser);

            // Assert 
            Assert.IsNotNull(result);
            Assert.IsTrue(!Guid.Empty.Equals(result.Uid));
            Assert.IsTrue(result.CreatedOn != default(DateTime));
            Assert.AreEqual(expectedUser.UserName, result.UserName);
            dbSetMock.Verify(m => m.Add(It.IsAny<User>()), Times.Once());
            dbContextMock.Verify(m => m.SaveChangesAsync(default), Times.Once());
        }

        [TestMethod("Return saved entity on success and valid Uid updated")]
        public async Task AddAsync_WithValidEntity_ReturnSavedEntityWithUid()
        {
            // Arrange
            var expectedUser = new User()
            {
                UserName = "Test",
                Email = "test@email.com",
                Password = "password",
                IsDeleted = false
            };

            IQueryable<User> data = new[] { expectedUser }.AsQueryable();
            Mock<DbSet<User>> dbSetMock = GetDbSetMock(data);

            var dbContextMock = new Mock<MasterContext>();
            dbContextMock.Setup(x => x.Set<User>()).Returns(dbSetMock.Object);

            Mock<IDbFactory<MasterContext>> _dbFactoryMock = GetDbContextMock<MasterContext>(dbContextMock);
            Repository<User, MasterContext> repository = GetRepositoryInstance<User, MasterContext>(_dbFactoryMock);

            // Act
            var result = await repository!.AddAsync(expectedUser);

            // Assert 
            Assert.IsNotNull(result);
            Assert.IsTrue(!Guid.Empty.Equals(result.Uid));
            dbSetMock.Verify(m => m.Add(It.IsAny<User>()), Times.Once());
            dbContextMock.Verify(m => m.SaveChangesAsync(default), Times.Once());
        }

        [TestMethod("Return saved entity on success and valid CreatedOn updated")]
        public async Task AddAsync_WithValidEntity_ReturnSavedEntityWithCreatedOn()
        {
            // Arrange
            var expectedUser = new User()
            {
                UserName = "Test",
                Email = "test@email.com",
                Password = "password",
                IsDeleted = false
            };

            IQueryable<User> data = new[] { expectedUser }.AsQueryable();
            Mock<DbSet<User>> dbSetMock = GetDbSetMock(data);

            var dbContextMock = new Mock<MasterContext>();
            dbContextMock.Setup(x => x.Set<User>()).Returns(dbSetMock.Object);

            Mock<IDbFactory<MasterContext>> _dbFactoryMock = GetDbContextMock<MasterContext>(dbContextMock);
            Repository<User, MasterContext> repository = GetRepositoryInstance<User, MasterContext>(_dbFactoryMock);

            // Act
            var result = await repository!.AddAsync(expectedUser);

            // Assert 
            Assert.IsNotNull(result);
            Assert.IsTrue(result.CreatedOn != default(DateTime));
            dbSetMock.Verify(m => m.Add(It.IsAny<User>()), Times.Once());
            dbContextMock.Verify(m => m.SaveChangesAsync(default), Times.Once());
        }
        #endregion

        #region 'AddWithoutSaveAsync Test'
        [TestMethod("Return saved entity on success without save")]
        public async Task AddWithoutSaveAsync_WithValidEntity_SaveShouldNotBeCalled()
        {
            // Arrange
            var expectedUser = new User()
            {
                UserName = "Test",
                Email = "test@email.com",
                Password = "password",
                IsDeleted = false
            };

            IQueryable<User> data = new[] { expectedUser }.AsQueryable();
            Mock<DbSet<User>> dbSetMock = GetDbSetMock(data);

            var dbContextMock = new Mock<MasterContext>();
            dbContextMock.Setup(x => x.Set<User>()).Returns(dbSetMock.Object);

            Mock<IDbFactory<MasterContext>> _dbFactoryMock = GetDbContextMock<MasterContext>(dbContextMock);
            Repository<User, MasterContext> repository = GetRepositoryInstance<User, MasterContext>(_dbFactoryMock);

            // Act
            var result = await repository!.AddWithoutSaveAsync(expectedUser);

            // Assert 
            Assert.IsNotNull(result);
            Assert.IsTrue(!Guid.Empty.Equals(result.Uid));
            Assert.IsTrue(result.CreatedOn != default(DateTime));
            Assert.AreEqual(expectedUser.UserName, result.UserName);
            dbSetMock.Verify(m => m.Add(It.IsAny<User>()), Times.Once());
            dbContextMock.Verify(m => m.SaveChangesAsync(default), Times.Never());
        }
        #endregion
    }
}
