using CatFactsAPI.Models;

namespace CatFactsAPI.Services
{
    public interface IGiphyService
    {
        Task<ApiResponse<string>> BuscarGifAsync(string vl_sConsulta);
    }
} 