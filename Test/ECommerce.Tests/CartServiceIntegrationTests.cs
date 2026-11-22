using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Tests;

using AutoMapper;
using global::Service.Cart;
using Infrastructure.Contracts.Service;
using Infrastructure.Shared;
using Infrastructure.Shared.Dto.Cart;
using Microsoft.EntityFrameworkCore;
using Moq;
using RabbitMQHelper.Contract;
using Repository;
using Repository.ECommerce.UnitOfWork;
using Service.Cart;
using Xunit;


public class CartServiceIntegrationTests : IDisposable
{
    private readonly ECommerceContext _context;
    private readonly IECommerceUnitOfWork _unitOfWork;
    private readonly Mock<IMapper> _mapperMock;
    private readonly Mock<IQueuePool> _queueClientMock;
    private readonly CartService _cartService;

    public CartServiceIntegrationTests()
    {
        var options = new DbContextOptionsBuilder<ECommerceContext>()
            .UseSqlServer(
                "Server=(localdb)\\MSSQLLocalDB;" +
                "Database=ECommerce_IntegrationTest;" +
                "Trusted_Connection=True;" +
                "TrustServerCertificate=True;")
            .Options;

        _context = new ECommerceContext(options);

        // Creates the database/schema for the integration test.
        _context.Database.EnsureCreated();

        _unitOfWork = new ECommerceUnitOfWork(_context);

        _mapperMock = new Mock<IMapper>();

        _queueClientMock = new Mock<IQueuePool>();

        _cartService = new CartService(
            _unitOfWork,
            _mapperMock.Object,
            _queueClientMock.Object);
    }

    [Fact]
    public async Task ConfirmCart_ShouldDecreaseProductStock_AndAcceptFactor()
    {
        // Arrange

        var userId = 1;

        var product = new Entities.Models.ECommerce.Product
        {
            Id = 1001,
            Count = 10,
            IsActive = true
        };

        var factor = new Entities.Models.ECommerce.Factor
        {
            Id = 2001,
            EntityId = userId,
            DocumentId = null,
            Status = "DRAFT",
            FactorDate = DateTime.Now,
            Amount = 0,
            Discount = 0,
            FactorDetails = new List<Entities.Models.ECommerce.FactorDetail>()
        };

        var factorDetail = new Entities.Models.ECommerce.FactorDetail
        {
            Id = 3001,
            FactorId = factor.Id,
            ProductId = product.Id,
            Count = 2,
            Product = product,
        };

        factor.FactorDetails.Add(factorDetail);

        _context.Products.Add(product);
        _context.Factors.Add(factor);

        await _context.SaveChangesAsync();

        var currentUser = new CurrentUser
        {
            UserId = userId
        };

        // Act

        var result = await _cartService.ConfirmCart(currentUser);

        // Assert

        Assert.True(result);

        var savedProduct = await _context.Products
            .AsNoTracking()
            .SingleAsync(x => x.Id == product.Id);

        var savedFactor = await _context.Factors
            .AsNoTracking()
            .SingleAsync(x => x.Id == factor.Id);

        Assert.Equal(8, savedProduct.Count);

        Assert.Equal(1, savedFactor.DocumentId);

        Assert.Equal("ACCEPTED", savedFactor.Status);

        _queueClientMock.Verify(
            x => x.QueuePublish(
                RabbitMQHelper.Config.VirtualHostType.command,
                "FactorAccepted",
                null,
                It.IsAny<string>(),
                true),
            Times.Once);
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }
}
