using CashFlow.Communication.Request;
using CashFlow.Communication.Response;
using CashFlow.Exception.ExceptionsBase;
using CashFlow.Infrastructure.DataAccess;
using ExpenseEntity = CashFlow.Domain.Entities.Expense;

namespace CashFlow.Aplication.UseCase.Expense.Register;

public class RegisterExpenseUseCase
{
    public ResponseRegisterExpenseJson Execute(RequestRegisterExpenseJson request)
    {
        Validator(request);

        var entity = new ExpenseEntity
        {
            Amount = request.Amount,
            Description = request.Description,
            Date = request.Date,
            Title = request.Title,
            PaymentType = (Domain.Enums.PaymentType)request.PaymentType,
        };

        return new ResponseRegisterExpenseJson();
    }

    private void Validator(RequestRegisterExpenseJson request)
    {
        var validator = new RegisterExpenseValidator().Validate(request);

        if (!validator.IsValid)
        {
            var errorMessages = validator.Errors.Select(f => f.ErrorMessage).ToList();

            throw new ErrorOnValidationException(errorMessages);
        }
    }
}
