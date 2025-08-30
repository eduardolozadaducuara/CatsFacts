using CatFactsAPI.Models;
using Microsoft.Extensions.Configuration;
using System.Text.Json;

namespace CatFactsAPI.Services
{
    public class GiphyService : IGiphyService
    {
        private readonly HttpClient vg_oClienteHttp;
        private readonly IConfiguration vg_oConfiguracion;
        private readonly string vg_sClaveApi;
        private readonly string vg_sUrlBase = "https://api.giphy.com/v1/gifs";

        public GiphyService(
            HttpClient vl_oClienteHttp,
            IConfiguration vl_oConfiguracion)
        {
            vg_oClienteHttp = vl_oClienteHttp ?? throw new ArgumentNullException(nameof(vl_oClienteHttp));
            vg_oConfiguracion = vl_oConfiguracion ?? throw new ArgumentNullException(nameof(vl_oConfiguracion));
            
            vg_sClaveApi = vl_oConfiguracion["Giphy:ApiKey"] ?? "voaNIOg1u7ONPbckzWK71C48YqCOkhVP";
        }

        public async Task<ApiResponse<string>> BuscarGifAsync(string vl_sConsulta)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(vl_sConsulta))
                {
                    return ApiResponse<string>.CreateError("Necesitamos palabras para buscar un GIF");
                }

                var vl_sUrl = $"{vg_sUrlBase}/search?api_key={vg_sClaveApi}&q={Uri.EscapeDataString(vl_sConsulta)}&limit=1&rating=g";
                
                var vl_oRespuesta = await vg_oClienteHttp.GetAsync(vl_sUrl);
                
                if (!vl_oRespuesta.IsSuccessStatusCode)
                {
                    return ApiResponse<string>.CreateError($"Giphy nos dio un error: {vl_oRespuesta.StatusCode}");
                }

                var vl_sContenido = await vl_oRespuesta.Content.ReadAsStringAsync();
                var vl_oRespuestaGiphy = JsonSerializer.Deserialize<RespuestaGiphy>(vl_sContenido);

                if (vl_oRespuestaGiphy?.data?.Length > 0)
                {
                    var vl_sUrlGif = vl_oRespuestaGiphy.data[0].images.original.url;
                    return ApiResponse<string>.CreateSuccess(vl_sUrlGif);
                }

                return ApiResponse<string>.CreateError("No encontramos GIFs para esa búsqueda");
            }
            catch (Exception vl_oError)
            {
                return ApiResponse<string>.CreateError(vl_oError);
            }
        }

        private class RespuestaGiphy
        {
            public DatosGif[] data { get; set; } = Array.Empty<DatosGif>();
        }

        private class DatosGif
        {
            public ImagenesGif images { get; set; } = new ImagenesGif();
        }

        private class ImagenesGif
        {
            public InfoImagen original { get; set; } = new InfoImagen();
        }

        private class InfoImagen
        {
            public string url { get; set; } = string.Empty;
        }
    }
} 