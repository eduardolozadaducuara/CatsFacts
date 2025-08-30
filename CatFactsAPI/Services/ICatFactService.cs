using CatFactsAPI.Models;

namespace CatFactsAPI.Services
{
    public interface ICatFactService
    {
        Task<ApiResponse<CatFactResponse>> ObtenerDatoAleatorioAsync();
    }
} 