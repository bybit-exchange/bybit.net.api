using bybit.net.api.Services;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

namespace bybit.net.api.ApiServiceImp
{
    public class BybitCardService : BybitApiService
    {
        public BybitCardService(string apiKey, string apiSecret, string? url = null, string recvWindow = BybitConstants.DEFAULT_REC_WINDOW, bool debugMode = false)
            : this(httpClient: new HttpClient(), apiKey: apiKey, apiSecret: apiSecret, url: url, recvWindow: recvWindow, debugMode: debugMode)
        {
        }

        public BybitCardService(HttpClient httpClient, string apiKey, string apiSecret, string? url = null, string recvWindow = BybitConstants.DEFAULT_REC_WINDOW, bool debugMode = false)
            : base(httpClient: httpClient, apiKey: apiKey, apiSecret: apiSecret, url: url, recvWindow: recvWindow, debugMode: debugMode)
        {
        }

        private const string GET_CARD_LIMIT = "/v5/card/limit/get";
        /// <summary>
        /// Query card limits
        /// </summary>
        public async Task<string?> GetCardLimit(string cardId)
        {
            var query = new Dictionary<string, object>
            {
                { "cardId", cardId }
            };
            var result = await this.SendSignedAsync<string>(GET_CARD_LIMIT, HttpMethod.Post, query: query);
            return result;
        }
        private const string LIST_CARD = "/v5/card/list";
        /// <summary>
        /// Query card list
        /// </summary>
        public async Task<string?> ListCard(string? includeFinalCards = null)
        {
            var query = new Dictionary<string, object>();
            BybitParametersUtils.AddOptionalParameters(query,
                ("includeFinalCards", includeFinalCards)
            );
            var result = await this.SendSignedAsync<string>(LIST_CARD, HttpMethod.Post, query: query);
            return result;
        }
    }
}
