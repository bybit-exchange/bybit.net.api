using bybit.net.api.Services;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

namespace bybit.net.api.ApiServiceImp
{
    public class BybitInstitutionService : BybitApiService
    {
        public BybitInstitutionService(string apiKey, string apiSecret, string? url = null, string recvWindow = BybitConstants.DEFAULT_REC_WINDOW, bool debugMode = false)
            : this(httpClient: new HttpClient(), apiKey: apiKey, apiSecret: apiSecret, url: url, recvWindow: recvWindow, debugMode: debugMode)
        {
        }

        public BybitInstitutionService(HttpClient httpClient, string apiKey, string apiSecret, string? url = null, string recvWindow = BybitConstants.DEFAULT_REC_WINDOW, bool debugMode = false)
            : base(httpClient: httpClient, apiKey: apiKey, apiSecret: apiSecret, url: url, recvWindow: recvWindow, debugMode: debugMode)
        {
        }

        private const string QUERY_CONNECTION_LIMIT = "/v5/ins/connection-limit";
        /// <summary>
        /// Query Institutional Connection Limits
        /// </summary>
        public async Task<string?> QueryConnectionLimit()
        {
            var result = await this.SendSignedAsync<string>(QUERY_CONNECTION_LIMIT, HttpMethod.Get);
            return result;
        }
    }
}
