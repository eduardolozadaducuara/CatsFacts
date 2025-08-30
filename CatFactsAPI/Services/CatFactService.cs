using CatFactsAPI.Models;
using System.Text.Json;

namespace CatFactsAPI.Services
{
    public class CatFactService : ICatFactService
    {
        private readonly HttpClient vg_oClienteHttp;
        private readonly string vg_sUrlApi = "https://catfact.ninja/fact";
        private readonly JsonSerializerOptions vg_oOpcionesJson;

        public CatFactService(HttpClient vl_oClienteHttp)
        {
            vg_oClienteHttp = vl_oClienteHttp ?? throw new ArgumentNullException(nameof(vl_oClienteHttp));
            
            vg_oOpcionesJson = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
        }

        public async Task<ApiResponse<CatFactResponse>> ObtenerDatoAleatorioAsync()
        {
            try
            {
                var vl_oRespuesta = await vg_oClienteHttp.GetAsync(vg_sUrlApi);
                
                if (!vl_oRespuesta.IsSuccessStatusCode)
                {
                    return ApiResponse<CatFactResponse>.CreateError($"La API externa nos dio un error: {vl_oRespuesta.StatusCode}");
                }

                var vl_sContenido = await vl_oRespuesta.Content.ReadAsStringAsync();
                var vl_oDatoGato = JsonSerializer.Deserialize<CatFactResponse>(vl_sContenido, vg_oOpcionesJson);

                if (vl_oDatoGato == null)
                {
                    return ApiResponse<CatFactResponse>.CreateError("No pudimos procesar la respuesta de la API externa");
                }

                return ApiResponse<CatFactResponse>.CreateSuccess(vl_oDatoGato);
            }
            catch (Exception vl_oError)
            {
                return ApiResponse<CatFactResponse>.CreateError(vl_oError);
            }
        }
    }
} 