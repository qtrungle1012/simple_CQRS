using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using Moq;
using Xunit;
using StockApi.Application.Features.Stocks.Commands.CreateStock;
using StockApi.Application.Features.Stocks.Commands.UpdateStock;
using StockApi.Application.Features.Stocks.Commands.DeleteStock;
using StockApi.Application.Features.Stocks.DTOs;
using StockApi.Domain.Entities;
using StockApi.Domain.Interfaces;

namespace StockApi.UnitTests.Handlers.StockTest
{
    public class StockCommandHandlerTests
    {
        private readonly Mock<IStockRepository> _stockRepositoryMock;
        private readonly Mock<IMapper> _mapperMock;

        private readonly CreateStockCommandHandler _handlerCreate;
        private readonly UpdateStockCommandHandler _handlerUpdate;
        private readonly DeleteStockCommandHandler _handlerDelete;

        public StockCommandHandlerTests()
        {
            _stockRepositoryMock = new Mock<IStockRepository>();
            _mapperMock = new Mock<IMapper>();

            _handlerCreate = new CreateStockCommandHandler(_stockRepositoryMock.Object, _mapperMock.Object);
            _handlerUpdate = new UpdateStockCommandHandler(_stockRepositoryMock.Object, _mapperMock.Object);
            _handlerDelete = new DeleteStockCommandHandler(_stockRepositoryMock.Object);
        }

      
        [Fact]
        public async Task Test_HandlerCreateStock()
        {
            // Arrange
            var command = new CreateStockCommand
            {
                Symbol = "AAPL",
                CompanyName = "Apple Inc.",
                Purchase = 150,
                LastDiv = 0.82m,
                Industry = "Technology",
                MarketCap = 2000000000000
            };

            var createdEntity = new Stock
            {
                Id = 1,
                Symbol = command.Symbol,
                CompanyName = command.CompanyName,
                Purchase = command.Purchase,
                LastDiv = command.LastDiv,
                Industry = command.Industry,
                MarketCap = command.MarketCap
            };

            _stockRepositoryMock.Setup(x => x.CreateAsync(It.IsAny<Stock>()))
                .ReturnsAsync(createdEntity);

            _mapperMock.Setup(m => m.Map<StockDto>(It.IsAny<Stock>()))
                .Returns((Stock s) => new StockDto
                {
                    Id = s.Id,
                    Symbol = s.Symbol,
                    CompanyName = s.CompanyName
                });

            // Act
            var result = await _handlerCreate.Handle(command, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(command.Symbol, result.Symbol);
            Assert.Equal(command.CompanyName, result.CompanyName);
            _stockRepositoryMock.Verify(x => x.CreateAsync(It.IsAny<Stock>()), Times.Once);
        }

        
        [Fact]
        public async Task Test_HandlerUpdateStock()
        {
            // Arrange
            var oldStock = new Stock
            {
                Id = 1,
                Symbol = "OLD",
                CompanyName = "Old Corp",
                Purchase = 100,
                LastDiv = 0.5m,
                Industry = "Finance",
                MarketCap = 500000
            };

            _stockRepositoryMock.Setup(x => x.GetByIdAsync(oldStock.Id))
                .ReturnsAsync(oldStock);

            var command = new UpdateStockCommand
            {
                Id = 1,
                Symbol = "AAPL",
                CompanyName = "Apple Inc.",
                Purchase = 150,
                LastDiv = 0.82m,
                Industry = "Technology",
                MarketCap = 2000000000000
            };

            _mapperMock.Setup(m => m.Map<StockDto>(It.IsAny<Stock>()))
                .Returns((Stock s) => new StockDto
                {
                    Id = s.Id,
                    Symbol = s.Symbol,
                    CompanyName = s.CompanyName
                });

            // Act
            var result = await _handlerUpdate.Handle(command, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(command.Symbol, result.Symbol);
            Assert.Equal(command.CompanyName, result.CompanyName);
            _stockRepositoryMock.Verify(x => x.UpdateAsync(command.Id, It.IsAny<Stock>()), Times.Once);
        }

      
        [Fact]
        public async Task Test_HandlerDeleteStock()
        {
            // Arrange
            var oldStock = new Stock
            {
                Id = 1,
                Symbol = "AAPL",
                CompanyName = "Apple Inc."
            };

            _stockRepositoryMock.Setup(x => x.GetByIdAsync(oldStock.Id))
                .ReturnsAsync(oldStock);

            _stockRepositoryMock.Setup(x => x.DeleteAsync(oldStock.Id))
                .ReturnsAsync(1);

            var command = new DeleteStockCommand { Id = 1 };

            // Act
            var result = await _handlerDelete.Handle(command, CancellationToken.None);

            // Assert
            Assert.Equal(1, result);
            _stockRepositoryMock.Verify(x => x.DeleteAsync(oldStock.Id), Times.Once);
        }
    }
}
