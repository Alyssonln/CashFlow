using CashFlow.Communication.Enums;
using CashFlow.Communication.Request;
using CashFlow.Communication.Response;

namespace CashFlow.Aplication.UseCase.Expense.Register;

public class RegisterExpenseUseCase
{
    public ResponseRegisterExpenseJson Execute(RequestRegisterExpenseJson request)
    {
        Validator(request);

        return new ResponseRegisterExpenseJson();
    }

    private void Validator(RequestRegisterExpenseJson request)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
        {
            throw new ArgumentException("The title is required.");
        }

        if(request.Amount <= 0)
        {
            throw new ArgumentException("The amount must be greater than zero.");
        }

        if(DateTime.Compare(request.Date, DateTime.UtcNow) > 0)
        {
            throw new ArgumentException("Expenses cannot be for the future.");
        }

        if(!Enum.IsDefined(typeof(PaymentType), request.PaymentType))
        {
            throw new ArgumentException("Payment type is not valid.");
        }
    }
}
