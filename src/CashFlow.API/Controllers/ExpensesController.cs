using CashFlow.Aplication.UseCase.Expense.Register;
using CashFlow.Communication.Request;
using CashFlow.Communication.Response;
using CashFlow.Exception.ExceptionsBase;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CashFlow.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ExpensesController : ControllerBase
{
    [HttpPost]
    public IActionResult Register([FromBody] RequestRegisterExpenseJson request)
    {
        var response = new RegisterExpenseUseCase().Execute(request);

        return Created(string.Empty, response);
    }
}
