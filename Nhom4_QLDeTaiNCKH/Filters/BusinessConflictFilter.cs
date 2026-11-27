using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Nhom4_QLDeTaiNCKH.Filters;

public class BusinessConflictFilter : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        var exception = context.Exception;
        var sql = exception as SqlException ?? exception.InnerException as SqlException;
        if (exception is not DbUpdateConcurrencyException && sql?.Number is not (1205 or 2601 or 2627)) return;
        context.Result = new ViewResult { ViewName = "BusinessConflict", StatusCode = 409 };
        context.ExceptionHandled = true;
    }
}
