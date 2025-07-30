using Examen.Web.Models;
using Examen.Web.Models.insurance.FacturaDetalle;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace Examen.Web.Services.insurance
{
    public class FacturaDetalleHttpService : IFacturaDetalleHttpService
    {
        private readonly IHttpClientFactory httpClient;
        private readonly ILogger<FacturaDetalleHttpService> logger;

        public FacturaDetalleHttpService(IHttpClientFactory httpClient, ILogger<FacturaDetalleHttpService> logger)
        {
            this.httpClient = httpClient;
            this.logger = logger;
        }

        public async Task<OperationResult> GetAllAsync()
        {
            OperationResult operationResult = new OperationResult();
            try
            {
                using (var client = httpClient.CreateClient("ExamenApi"))
                {
                    var response = await client.GetAsync("FacturasDetalle/GetFacturasDetalle");
                    if (response.IsSuccessStatusCode)
                    {
                        var json = await response.Content.ReadAsStringAsync();
                        var result = JsonSerializer.Deserialize<OperationResult>(json);

                        operationResult.success = result.success;
                        operationResult.message = result.message;

                        if (result.data is JsonElement jsonElement)
                        {
                            var detalles = jsonElement.Deserialize<List<GetFacturaDetalleDto>>();
                            operationResult.data = detalles;
                        }
                    }
                    else
                    {
                        operationResult.success = false;
                        operationResult.message = "Error añadiendo factura detalles";
                    }
                }
            }
            catch (Exception ex)
            {
                operationResult.success = false;
                operationResult.message = $"Ha ocurrido un error: {ex.Message}";
                logger.LogError(ex, "Error en GetAllAsync");
            }

            return operationResult;
        }

        public async Task<OperationResult> GetByFacturaIdAsync(int facturaId)
        {
            var allResult = await GetAllAsync(); 
            var filteredResult = new OperationResult();

            if (allResult.success)
            {
                var lista = allResult.data as List<GetFacturaDetalleDto>;
                var filtrados = lista.Where(x => x.FacturaId == facturaId).ToList();

                filteredResult.success = true;
                filteredResult.message = "Detalles filtrados correctamente";
                filteredResult.data = filtrados;
            }
            else
            {
                filteredResult.success = false;
                filteredResult.message = allResult.message;
            }

            return filteredResult;
        }

        public async Task<OperationResult> DeleteByFacturaIdAsync(int facturaId)
        {
            OperationResult operationResult = new OperationResult();
            try
            {
                using (var client = httpClient.CreateClient("ExamenApi"))
                {
                    var response = await client.DeleteAsync($"FacturasDetalle/DeleteFacturaDetalle{facturaId}");
                    if (response.IsSuccessStatusCode)
                    {
                        var json = await response.Content.ReadAsStringAsync();
                        var result = JsonSerializer.Deserialize<OperationResult>(json);

                        operationResult.success = result.success;
                        operationResult.message = result.message;
                    }
                    else
                    {
                        operationResult.success = false;
                        operationResult.message = "Error eliminando factura detalles";
                    }
                }
            }
            catch (Exception ex)
            {
                operationResult.success = false;
                operationResult.message = $"Ha ocurrido un error: {ex.Message}";
                logger.LogError(ex, "Error in DeleteByFacturaIdAsync");
            }

            return operationResult;
        }

        public async Task<OperationResult> AddAsync(AddFacturaDetalleDto addDetalleDto)
        {
            OperationResult operationResult = new OperationResult();
            try
            {
                using (var client = httpClient.CreateClient("ExamenApi"))
                {
                    var content = new StringContent(
                        JsonSerializer.Serialize(addDetalleDto),
                        Encoding.UTF8,
                        "application/json"
                    );

                    var response = await client.PostAsync("FacturasDetalle/SaveFacturasDetalle", content);
                    if (response.IsSuccessStatusCode)
                    {
                        var json = await response.Content.ReadAsStringAsync();
                        var result = JsonSerializer.Deserialize<OperationResult>(json);

                        operationResult.success = result.success;
                        operationResult.message = result.message;
                        operationResult.data = result.data;
                    }
                    else
                    {
                        operationResult.success = false;
                        operationResult.message = "Error creating FacturaDetalle";
                    }
                }
            }
            catch (Exception ex)
            {
                operationResult.success = false;
                operationResult.message = $"An error occurred: {ex.Message}";
                logger.LogError(ex, "Error en AddAsync");
            }
            return operationResult;
        }

        public async Task<OperationResult> UpdateAsync(UpdateFacturaDetalleDto updateDetalleDto)
        {
            OperationResult operationResult = new OperationResult();
            try
            {
                using (var client = httpClient.CreateClient("ExamenApi"))
                {
                    var content = new StringContent(
                        JsonSerializer.Serialize(updateDetalleDto),
                        Encoding.UTF8,
                        "application/json"
                    );

                    var response = await client.PutAsync($"FacturasDetalle/ModifyFacturasDetalle{updateDetalleDto.DetalleFacturaId}", content);
                    if (response.IsSuccessStatusCode)
                    {
                        var json = await response.Content.ReadAsStringAsync();
                        var result = JsonSerializer.Deserialize<OperationResult>(json);

                        operationResult.success = result.success;
                        operationResult.message = result.message;
                        operationResult.data = result.data;
                    }
                    else
                    {
                        operationResult.success = false;
                        operationResult.message = "Error actualizando FacturaDetalle";
                    }
                }
            }
            catch (Exception ex)
            {
                operationResult.success = false;
                operationResult.message = $"Ha ocurrido un error: {ex.Message}";
                logger.LogError(ex, "Error en UpdateAsync");
            }
            return operationResult;
        }
    }
}
