using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using ServicioPedidos.Application.Common;
using ServicioPedidos.Application.Interfaces;

namespace ServicioPedidos.Infrastructure.Services;

public sealed class JsonPlaceholderCustomerClient(HttpClient httpClient) : ICustomerClient
{
    public async Task<bool> ExistsAsync(int customerId, CancellationToken cancellationToken = default)
    {
        try
        {
            using var response = await httpClient.GetAsync($"users/{customerId}", cancellationToken);

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return false;
            }

            if (!response.IsSuccessStatusCode)
            {
                throw new ExternalServiceException($"Customer service returned status code {(int)response.StatusCode}.");
            }

            var customer = await response.Content.ReadFromJsonAsync<JsonPlaceholderCustomer>(cancellationToken);
            if (customer is null || customer.Id != customerId)
            {
                throw new ExternalServiceException("Customer service returned an invalid response.");
            }

            return true;
        }
        catch (ExternalServiceException)
        {
            throw;
        }
        catch (TaskCanceledException exception) when (!cancellationToken.IsCancellationRequested)
        {
            throw new ExternalServiceException("Customer service request timed out.", exception);
        }
        catch (HttpRequestException exception)
        {
            throw new ExternalServiceException("Customer service request failed.", exception);
        }
        catch (InvalidOperationException exception)
        {
            throw new ExternalServiceException("Customer service response could not be processed.", exception);
        }
        catch (JsonException exception)
        {
            throw new ExternalServiceException("Customer service returned invalid JSON.", exception);
        }
    }

    private sealed record JsonPlaceholderCustomer(int Id);
}
