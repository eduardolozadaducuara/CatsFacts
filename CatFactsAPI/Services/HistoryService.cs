using CatFactsAPI.Data;
using CatFactsAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace CatFactsAPI.Services
{
    public class HistoryService : IHistoryService
    {
        private readonly ApplicationDbContext vg_oContextoBaseDatos;

        public HistoryService(ApplicationDbContext vl_oContextoBaseDatos)
        {
            vg_oContextoBaseDatos = vl_oContextoBaseDatos ?? throw new ArgumentNullException(nameof(vl_oContextoBaseDatos));
        }

        public async Task<ApiResponse<IEnumerable<SearchHistory>>> ObtenerHistorialAsync()
        {
            try
            {
                var vl_oHistorial = await vg_oContextoBaseDatos.SearchHistory
                    .OrderByDescending(h => h.SearchDate)
                    .ToListAsync();
                
                return ApiResponse<IEnumerable<SearchHistory>>.CreateSuccess(vl_oHistorial);
            }
            catch (Exception vl_oError)
            {
                return ApiResponse<IEnumerable<SearchHistory>>.CreateError(vl_oError);
            }
        }

        public async Task<ApiResponse<SearchHistory>> GuardarBusquedaAsync(SearchHistory vl_oNuevaBusqueda)
        {
            try
            {
                if (vl_oNuevaBusqueda == null)
                {
                    return ApiResponse<SearchHistory>.CreateError("No podemos guardar una búsqueda vacía");
                }

                if (vl_oNuevaBusqueda.SearchDate == default)
                {
                    vl_oNuevaBusqueda.SearchDate = DateTime.UtcNow;
                }

                vg_oContextoBaseDatos.SearchHistory.Add(vl_oNuevaBusqueda);
                await vg_oContextoBaseDatos.SaveChangesAsync();

                return ApiResponse<SearchHistory>.CreateSuccess(vl_oNuevaBusqueda);
            }
            catch (Exception vl_oError)
            {
                return ApiResponse<SearchHistory>.CreateError(vl_oError);
            }
        }
    }
} 