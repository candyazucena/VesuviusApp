using HaldexApp.Server.Data;
using HaldexApp.Server.Extensions;
using HaldexApp.Server.Services;
using LanguageExt;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace HaldexApp.Tests
{
    public class BoxServiceTests
    {
        //System under test
        private readonly BoxService _sut; 
        private readonly Mock<AppDbContext> _dbContextMock = new();
        public BoxServiceTests()
        {
            _sut = new BoxService(_dbContextMock.Object);
        }

        [Fact]
        public void GetById_ShouldReturnBox_WhenBoxExists()
        {
            // Arrange
            var id = Guid.NewGuid();
            //_dbContextMock

            // Act
            var box = _sut.GetBox(id).SingleOrDefault();

            // Assert
            Assert.Equal(id, box.Id);
        }
    }
}
