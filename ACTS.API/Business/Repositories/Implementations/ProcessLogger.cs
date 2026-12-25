using ACTS.API.Business.Data.DbStrContext;
using ACTS.API.Business.Repositories.interfaces;
using System.Security.Policy;
using static ACTS.API.Business.Data.Entities.Loggers;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ACTS.API.Business.Repositories.Implementations
{
    public class ProcessLogger(IServiceScopeFactory scopes, ILogger<ProcessLogger> logger)
       : IProcessLogger
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="level"></param>
        /// <param name="process"></param>
        /// <param name="message"></param>
        /// <param name="ex"></param>
        /// <returns></returns>
        public async Task LogAsync(
            string level, string process, string message, Exception? ex = null)
        {
            try
            {
                using var scope = scopes.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<StargateDbContext>();
                db.ProcessLogs.Add(new ProcessLog
                {
                    Level = level,
                    Process = process,
                    Message = message,
                    Exception = ex?.ToString()
                });
                await db.SaveChangesAsync();
            }
            catch (Exception logError)
            {
                logger.LogError(logError, "Could not save the log for {Process}", process);
            }
        }
        }

    }