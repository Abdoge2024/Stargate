
    using global::ACTS.API.Business.Repositories.interfaces;
    using Microsoft.AspNetCore.Mvc.Controllers;
    using Microsoft.Data.SqlClient;
    using Microsoft.EntityFrameworkCore;


    namespace ACTS.API.Middleware
    {
        public class ProcessLoggingMiddleware(RequestDelegate next, IProcessLogger log)
        {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="context"></param>
        /// <returns></returns>
            public async Task InvokeAsync(HttpContext context)
            {
                var process = context.GetEndpoint()?.Metadata
                    .GetMetadata<ControllerActionDescriptor>()?.ActionName;

                if (process is null) // non-API requests
                {
                    await next(context);
                    return;
                }

                try
                {
                    await next(context);

                    var status = context.Response.StatusCode;
                    await log.LogAsync(status < 400 ? "Success" : "Error",
                        process, $"Returned {status}");
                }
                catch (Exception ex) when (!context.Response.HasStarted)
                {
                    await log.LogAsync("Error", process, ex.Message, ex);

                    var status = ex switch
                    {
                        ArgumentException => 400,
                        KeyNotFoundException => 404,
                        InvalidOperationException => 409,
                        DbUpdateException
                        { InnerException: SqlException { Number: 2601 or 2627 } } => 409,
                        _ => 500
                    };

                    context.Response.StatusCode = status;
                    await context.Response.WriteAsJsonAsync(new
                    {
                        success = false,
                        message = status == 500 || ex is DbUpdateException
                            ? "The request could not be completed."
                            : ex.Message
                    });
                }
            }
        }
    }
