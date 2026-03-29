using ItjobCafeApi.Models;
namespace ItjobCafeApi.Providers
{
    public interface ILoggerProvider
    {
        int CreateJobLog(LogModel log);
        int CreateEmailTrack(EmailTrackModel log);
    }
}
