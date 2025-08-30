using CatFactsAPI.Models;

namespace CatFactsAPI.Services
{
    public interface IHistoryService
    {
        Task<ApiResponse<IEnumerable<SearchHistory>>> ObtenerHistorialAsync();
        Task<ApiResponse<SearchHistory>> GuardarBusquedaAsync(SearchHistory vl_oNuevaBusqueda);
    }
} 