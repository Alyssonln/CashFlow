using CashFlow.Aplication.UseCase.Expense.Register;
using CashFlow.Communication.Request;
using CommonTestUtilities.Requests;

namespace Validator.Tests.Expenses.Register;

public class RegisterExpenseValidatorTests
{
    [Fact]
    public void Success()
    {
        //Arrange
        var validator = new RegisterExpenseValidator();
        var request = RequestRegisterExpenseJsonBuilder.Build();

        //Act
        var result = validator.Validate(request);

        //Assert
        Assert.True(result.IsValid);
    }
}   
