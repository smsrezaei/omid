using AutoMapper;
using Entities.Models.ECommerce;
using Infrastructure.Shared;
using Infrastructure.Shared.Dto.Cart;
using Infrastructure.Shared.Dto.FactorDto;
using Moq;
using RabbitMQHelper.Contract;
using Repository.ECommerce.UnitOfWork;
using Service.Cart;
using System.Linq.Expressions;

namespace ECommerce.Tests;

public class CartServiceTests
{
    private readonly Mock<IECommerceUnitOfWork> _unitOfWork;
    private readonly Mock<IMapper> _mapper;
    private readonly Mock<IQueuePool> _queueClient;

    private readonly CartService _service;

    public CartServiceTests()
    {
        _unitOfWork = new Mock<IECommerceUnitOfWork>();
        _mapper = new Mock<IMapper>();
        _queueClient = new Mock<IQueuePool>();

        _service = new CartService(
            _unitOfWork.Object,
            _mapper.Object,
            _queueClient.Object
        );

    }
    [Fact]
    public async Task AddProductToCart_ProductDoesNotExist_ShouldThrowException()
    {
        // Arrange

        var userId = 100;

        var currentUser = new CurrentUser
        {
            UserId = userId
        };

        var request = new CartRequestDto
        {
            ProductId = 999
        };

        var user = new Person
        {
            UserId = userId,
            Name = "Ali",
            Family = "Rezaei"
        };

        var factor = new Factor
        {
            Id = 1,
            EntityId = userId,
            DocumentId = null,
        };

        _unitOfWork
            .Setup(x => x.PersonRepository
                .FindByCondition(It.IsAny<Expression<Func<Person, bool>>>()))
            .Returns(new List<Person>
            {
            user
            }.AsQueryable());

        _unitOfWork
            .Setup(x => x.FactorRepository
                .FindByCondition(It.IsAny<Expression<Func<Factor, bool>>>()))
            .Returns(new List<Factor>
            {
            factor
            }.AsQueryable());

        _unitOfWork
            .Setup(x => x.ProductRepository
                .FindByCondition(It.IsAny<Expression<Func<Product, bool>>>()))
            .Returns(new List<Product>()
                .AsQueryable());

        // Act & Assert

        var exception = await Assert.ThrowsAsync<Exception>(
            () => _service.AddProductToCart(request, currentUser));

        Assert.Contains(
            "this product does not exist",
            exception.Message);
    }
    [Fact]
    public async Task AddProductToCart_ProductExists_ShouldAddProduct()
    {
        // Arrange

        var userId = 100;
        var productId = 10;

        var currentUser = new CurrentUser
        {
            UserId = userId
        };

        var request = new CartRequestDto
        {
            ProductId = productId
        };

        var user = new Person
        {
            UserId = userId,
            Name = "Ali",
            Family = "Rezaei"
        };

        var factor = new Factor
        {
            Id = 1,
            EntityId = userId,
            DocumentId = null,
        };

        var product = new Product
        {
            Id = productId,
            IsActive = true,
            Count = 10
        };

        var response = new FactorResponseDto();

        _unitOfWork
            .Setup(x => x.PersonRepository
                .FindByCondition(It.IsAny<Expression<Func<Person, bool>>>()))
            .Returns(new List<Person>
            {
            user
            }.AsQueryable());

        _unitOfWork
            .Setup(x => x.FactorRepository
                .FindByCondition(It.IsAny<Expression<Func<Factor, bool>>>()))
            .Returns(new List<Factor>
            {
            factor
            }.AsQueryable());

        _unitOfWork
            .Setup(x => x.ProductRepository
                .FindByCondition(It.IsAny<Expression<Func<Product, bool>>>()))
            .Returns(new List<Product>
            {
            product
            }.AsQueryable());

        _unitOfWork
            .Setup(x => x.Save(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        _mapper
            .Setup(x => x.Map<FactorResponseDto>(It.IsAny<Factor>()))
            .Returns(response);

        // Act

        var result = await _service.AddProductToCart(
            request,
            currentUser);

        // Assert

        Assert.NotNull(result);

        Assert.Single(factor.FactorDetails);

        Assert.Equal(
            productId,
            factor.FactorDetails.First().ProductId);

        _unitOfWork.Verify(
            x => x.FactorRepository.Update(factor),
            Times.Once);

        _unitOfWork.Verify(
            x => x.Save(It.IsAny<CancellationToken>()),
            Times.Once);
    }
    [Fact]
    public async Task RemoveProductFromCart_WhenCountGreaterThanOne_ShouldDecreaseCount()
    {
        // Arrange

        var userId = 100;
        var productId = 10;

        var currentUser = new CurrentUser
        {
            UserId = userId
        };

        var request = new CartRequestDto
        {
            ProductId = productId
        };

        var detail = new FactorDetail
        {
            Id = 1,
            ProductId = productId,
            Count = 3
        };

        var factor = new Factor
        {
            Id = 1,
            EntityId = userId,
            DocumentId = null,
            FactorDetails =
        {
            detail
        }
        };

        _unitOfWork
            .Setup(x => x.FactorRepository
                .FindByCondition(It.IsAny<Expression<Func<Factor, bool>>>()))
            .Returns(new List<Factor>
            {
            factor
            }.AsQueryable());

        _unitOfWork
            .Setup(x => x.Save(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        _mapper
            .Setup(x => x.Map<FactorResponseDto>(
                It.IsAny<Factor>()))
            .Returns(new FactorResponseDto());

        // Act

        await _service.RemoveProductFromCart(
            request,
            currentUser);

        // Assert

        Assert.Equal(2, detail.Count);

        _unitOfWork.Verify(
            x => x.FactorDetailRepository.Delete(
                It.IsAny<FactorDetail>()),
            Times.Never);

        _unitOfWork.Verify(
            x => x.Save(It.IsAny<CancellationToken>()),
            Times.Once);
    }
    [Fact]
    public async Task GetCartStatus_WhenCartExists_ReturnsFactor()
    {
        // Arrange

        var currentUser = new CurrentUser
        {
            UserId = 100
        };

        var factor = new Factor
        {
            Id = 1,
            EntityId = 100,
            DocumentId = null,
        };

        var expectedResponse = new FactorResponseDto();

        var factorQuery = new List<Factor>
            {
                factor
            }.AsQueryable();

        _unitOfWork
            .Setup(x => x.FactorRepository
                .FindByCondition(It.IsAny<Expression<Func<Factor, bool>>>()))
            .Returns(factorQuery);

        _mapper
            .Setup(x => x.Map<FactorResponseDto>(factor))
            .Returns(expectedResponse);

        // Act

        var result = await _service.GetCartStatus(currentUser);

        // Assert

        Assert.NotNull(result);
        Assert.Same(expectedResponse, result);

        _mapper.Verify(
            x => x.Map<FactorResponseDto>(factor),
            Times.Once);
    }
    [Fact]
    public async Task ClearCart_WhenCartExists_DeletesAllDetails()
    {
        // Arrange

        var currentUser = new CurrentUser
        {
            UserId = 100
        };

        var details = new List<FactorDetail>
    {
        new FactorDetail
        {
            Id = 1,
            ProductId = 10,
            Count = 2
        },
        new FactorDetail
        {
            Id = 2,
            ProductId = 20,
            Count = 1
        }
    };

        var factor = new Factor
        {
            Id = 1,
            EntityId = 100,
            DocumentId = null,
            FactorDetails = details
        };

        var factorQuery = new List<Factor>
            {
                factor
            }.AsQueryable();

        _unitOfWork
            .Setup(x => x.FactorRepository
                .FindByCondition(It.IsAny<Expression<Func<Factor, bool>>>()))
            .Returns(factorQuery);

        _mapper
            .Setup(x => x.Map<FactorResponseDto>(
                It.IsAny<Factor>()))
            .Returns(new FactorResponseDto());

        // Act

        await _service.ClearCart(currentUser);

        // Assert

        _unitOfWork.Verify(
            x => x.FactorDetailRepository.DeleteRange(details),
            Times.Once);

        _unitOfWork.Verify(
            x => x.FactorRepository.Update(factor),
            Times.Once);

        _unitOfWork.Verify(
            x => x.Save(It.IsAny<CancellationToken>()),
            Times.Once);
    }
}