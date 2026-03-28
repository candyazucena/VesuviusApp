using System.Threading.Tasks;

namespace VesuviusApp.Shared.Helpers
{
    public interface IWeatherForecastService
    {
        Task<WeatherForecast[]> GetForecastAsync(int daysFromNow = 1, int count = 5);
    }
}
