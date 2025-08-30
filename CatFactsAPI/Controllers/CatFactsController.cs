using CatFactsAPI.Models;
using CatFactsAPI.Services;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace CatFactsAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class CatFactsController : ControllerBase
    {
        private readonly ICatFactService vg_oServicioDatosGatos;
        private readonly IGiphyService vg_oServicioGifs;
        private readonly IHistoryService vg_oServicioHistorial;

        public CatFactsController(
            ICatFactService vl_oServicioDatosGatos,
            IGiphyService vl_oServicioGifs,
            IHistoryService vl_oServicioHistorial)
        {
            vg_oServicioDatosGatos = vl_oServicioDatosGatos ?? throw new ArgumentNullException(nameof(vl_oServicioDatosGatos));
            vg_oServicioGifs = vl_oServicioGifs ?? throw new ArgumentNullException(nameof(vl_oServicioGifs));
            vg_oServicioHistorial = vl_oServicioHistorial ?? throw new ArgumentNullException(nameof(vl_oServicioHistorial));
        }

        [HttpGet("fact")]
        [ProducesResponseType(typeof(ApiResponse<CatFactResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<CatFactResponse>>> ObtenerDatoAleatorio()
        {
            try
            {
                var vl_oResultadoDato = await vg_oServicioDatosGatos.ObtenerDatoAleatorioAsync();
                
                if (!vl_oResultadoDato.Success)
                {
                    return StatusCode(StatusCodes.Status500InternalServerError, vl_oResultadoDato);
                }
                
                return Ok(vl_oResultadoDato);
            }
            catch (Exception vl_oError)
            {
                var vl_oRespuestaError = ApiResponse<CatFactResponse>.CreateError(vl_oError);
                return StatusCode(StatusCodes.Status500InternalServerError, vl_oRespuestaError);
            }
        }

        [HttpGet("gif")]
        [ProducesResponseType(typeof(ApiResponse<GifSearchResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<GifSearchResponse>>> BuscarGif([FromQuery, Required] string query)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(query))
                {
                    var vl_sMensajeError = "Necesitamos palabras para buscar un GIF";
                    var vl_oRespuestaError = ApiResponse<GifSearchResponse>.CreateError(vl_sMensajeError);
                    return BadRequest(vl_oRespuestaError);
                }

                var vl_aPalabras = query.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                var vl_sPrimerasTresPalabras = string.Join(" ", vl_aPalabras.Take(3));

                var vl_oResultadoGif = await vg_oServicioGifs.BuscarGifAsync(vl_sPrimerasTresPalabras);
                
                if (!vl_oResultadoGif.Success)
                {
                    return StatusCode(StatusCodes.Status500InternalServerError, vl_oResultadoGif);
                }

                var vl_oRespuestaBusqueda = new GifSearchResponse
                {
                    Query = query,
                    FirstThreeWords = vl_sPrimerasTresPalabras,
                    GifUrl = vl_oResultadoGif.Data,
                    SearchTimestamp = DateTime.UtcNow.ToString("O"),
                    Success = true
                };

                var vl_oEntradaHistorial = new SearchHistory
                {
                    SearchDate = DateTime.UtcNow,
                    CompleteFact = query,
                    SearchQuery = vl_sPrimerasTresPalabras,
                    GifUrl = vl_oResultadoGif.Data ?? ""
                };

                await vg_oServicioHistorial.GuardarBusquedaAsync(vl_oEntradaHistorial);

                var vl_oRespuestaExito = ApiResponse<GifSearchResponse>.CreateSuccess(vl_oRespuestaBusqueda);
                return Ok(vl_oRespuestaExito);
            }
            catch (Exception vl_oError)
            {
                var vl_oRespuestaError = ApiResponse<GifSearchResponse>.CreateError(vl_oError);
                return StatusCode(StatusCodes.Status500InternalServerError, vl_oRespuestaError);
            }
        }

        [HttpGet("history")]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<SearchHistory>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<IEnumerable<SearchHistory>>>> ObtenerHistorial()
        {
            try
            {
                var vl_oResultadoHistorial = await vg_oServicioHistorial.ObtenerHistorialAsync();
                
                if (!vl_oResultadoHistorial.Success)
                {
                    return StatusCode(StatusCodes.Status500InternalServerError, vl_oResultadoHistorial);
                }
                
                return Ok(vl_oResultadoHistorial);
            }
            catch (Exception vl_oError)
            {
                var vl_oRespuestaError = ApiResponse<IEnumerable<SearchHistory>>.CreateError(vl_oError);
                return StatusCode(StatusCodes.Status500InternalServerError, vl_oRespuestaError);
            }
        }
    }
} 