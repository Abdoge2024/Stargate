namespace ACTS.API.Business.Repositories.interfaces
{
    /// <summary>
    /// 
    /// </summary>
    public interface IProcessLogger
    {
        Task LogAsync(string level, string process, string message, Exception? ex = null);
    }
}
