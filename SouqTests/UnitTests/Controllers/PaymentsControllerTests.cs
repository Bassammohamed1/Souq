using ApplicationLayer.DTOs.Payments;
using ApplicationLayer.Interfaces.ServicesInterfaces;
using FakeItEasy;
using Microsoft.AspNetCore.Mvc;
using PresentationLayer.Controllers;
using Xunit;

namespace SouqTests.UnitTests.Controllers;

public class PaymentsControllerTests
{
    [Fact]
    public async Task PaypalOrder_WhenCreationSucceeds_ReturnsPaypalOrderId()
    {
        // Arrange
        var departments = A.Fake<IDepartmentsService>();
        var payments = A.Fake<IPaymentsService>();
        var paymentMethods = A.Fake<IPaymentMethodsImplementations>();
        var cancellationToken = new CancellationTokenSource().Token;
        A.CallTo(() => paymentMethods.CreatePaypalOrder(125, cancellationToken))
            .Returns(new CreatePaypalOrderDTO { Succeed = true, ResponseID = "paypal-order-1" });
        var sut = new PaymentsController(departments, payments, paymentMethods);

        // Act
        var result = await sut.PaypalOrder(125, cancellationToken);

        // Assert
        var response = Assert.IsType<OkObjectResult>(result);
        Assert.Equal("paypal-order-1", response.Value?.GetType().GetProperty("id")?.GetValue(response.Value));
        A.CallTo(() => paymentMethods.CreatePaypalOrder(125, cancellationToken)).MustHaveHappenedOnceExactly();
    }
}
