using Examen.Web.Models;
using Examen.Web.Models.insurance.Factura;
using Examen.Web.Models.insurance.FacturaDetalle;
using System.Text;
using System.Text.Json;

namespace Examen.Web.Services.insurance
{
    public class FacturaHttpService : IFacturaHttpService
    {
        private readonly IHttpClientFactory httpClient;
        private readonly ILogger<FacturaHttpService> logger;
        private readonly IConfiguration configuration;
        public FacturaHttpService(IHttpClientFactory httpClient, ILogger<FacturaHttpService> logger, IConfiguration configuration)
        {
            this.httpClient = httpClient;
            this.logger = logger;
            this.configuration = configuration;
        }

        public async Task<OperationResult> AddAsync(AddFacturaDto addDto)
        {
            OperationResult operationResult = new OperationResult();
            try
            {
                using (var client = httpClient.CreateClient("ExamenApi"))
                {
                    var content = new StringContent(
                        JsonSerializer.Serialize(addDto),
                        Encoding.UTF8,
                        "application/json"
                    );

                    var response = await client.PostAsync("Facturas/SaveFacturasDetalle", content);

                    if (response.IsSuccessStatusCode)
                    {
                        var json = await response.Content.ReadAsStringAsync();
                        var result = JsonSerializer.Deserialize<OperationResult>(json);

                        operationResult.success = result.success;
                        operationResult.message = result.message;

                        if (result.data is JsonElement jsonElement)
                        {
                            var facturaCreada = jsonElement.Deserialize<GetFacturaDto>();
                            operationResult.data = facturaCreada;
                        }
                    }
                    else
                    {
                        operationResult.success = false;
                        operationResult.message = "Error creando datos";
                    }
                }
            }
            catch (Exception ex)
            {
                operationResult.success = false;
                operationResult.message = $"Ha ocurrido un error: {ex.Message}";
                logger.LogError(ex, "Error en AddAsync");
            }

            return operationResult;
        }

        public async Task<OperationResult> DeleteAsync(int id)
        {
            OperationResult operationResult = new OperationResult();
            try
            {
                using (var client = httpClient.CreateClient("ExamenApi"))
                {
                    var response = await client.DeleteAsync($"Facturas/DeleteFacturas{id}");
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
                        operationResult.message = "Error eliminandos datos";
                    }
                }
            }
            catch (Exception ex)
            {
                operationResult.success = false;
                operationResult.message = $"Ha ocurrido un error: {ex.Message}";
                logger.LogError(ex, "Error en DeleteAsync");
            }

            return operationResult;
        }


        public async Task<OperationResult> GetAllAsync()
        {
            OperationResult operationResult = new OperationResult();
            try
            {
                using (var client = httpClient.CreateClient("ExamenApi"))
                {
                    var response = await client.GetAsync("Facturas/GetFacturas");
                    if (response.IsSuccessStatusCode)
                    {
                        var json = await response.Content.ReadAsStringAsync();
                        var data = JsonSerializer.Deserialize<List<GetFacturaDto>>(json);
                        operationResult.success = true;
                        operationResult.data = data;
                    }
                    else
                    {
                        operationResult.success = false;
                        operationResult.message = "Error obteniendo datos";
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

        public async Task<OperationResult> GetByIdAsync(int id)
        {
            OperationResult operationResult = new OperationResult();
            try
            {
                using (var client = httpClient.CreateClient("ExamenApi"))
                {
                    var response = await client.GetAsync($"Facturas/GetByID{id}");
                    if (response.IsSuccessStatusCode)
                    {
                        var json = await response.Content.ReadAsStringAsync();
                        var result = JsonSerializer.Deserialize<OperationResult>(json);

                        operationResult.success = result.success;
                        operationResult.message = result.message;

                        if (result.data is JsonElement jsonElement)
                        {
                            var data = jsonElement.Deserialize<GetFacturaDto>();
                            operationResult.data = data;
                        }
                    }
                    else
                    {
                        operationResult.success = false;
                        operationResult.message = "Error añadiendo datos";
                    }
                }
            }
            catch (Exception ex)
            {
                operationResult.success = false;
                operationResult.message = $"Ha ocurrido un error: {ex.Message}";
                logger.LogError(ex, "Error en GetByIdAsync");
            }
            return operationResult;
        }

        public async Task<OperationResult> UpdateAsync(GetFacturaDto model)
        {
            OperationResult operationResult = new OperationResult();
            try
            {
                using (var client = httpClient.CreateClient("ExamenApi"))
                {
                    var content = new StringContent(
                        JsonSerializer.Serialize(model),
                        Encoding.UTF8,
                        "application/json"
                    );

                    var response = await client.PutAsync($"Facturas/ModifyFacturas{model.FacturaId}", content);
                    if (response.IsSuccessStatusCode)
                    {
                        var json = await response.Content.ReadAsStringAsync();
                        var result = JsonSerializer.Deserialize<OperationResult>(json);

                        operationResult.success = result.success;
                        operationResult.message = result.message;

                        if (result.data is JsonElement jsonElement)
                        {
                            var updated = jsonElement.Deserialize<GetFacturaDto>();
                            operationResult.data = updated;
                        }
                    }
                    else
                    {
                        operationResult.success = false;
                        operationResult.message = "Error actualizando datos";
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

        public Task<OperationResult> UpdateAsync(UpdateFacturaDetalleDto updateDetalleDto)
        {
            throw new NotImplementedException();
        }

        public Task<OperationResult> AddAsync(AddFacturaDetalleDto addDetalleDto)
        {
            throw new NotImplementedException();
        }
    }
}
