using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Admin.Core.Integration
{
    public class HttpRequestBuilder
    {
        private HttpMethod method = null;
        private string requestUri = "";
        private HttpContent content = null;
        private string bearerToken = "";
        private string acceptHeader = "application/json";
        private TimeSpan timeout = new TimeSpan(0, 5, 0);

        public HttpRequestBuilder() { }

        public HttpRequestBuilder AddMethod(HttpMethod method)
        {
            this.method = method;
            return this;
        }

        public HttpRequestBuilder AddRequestUri(string requestUri)
        {
            this.requestUri = requestUri;
            return this;
        }

        public HttpRequestBuilder AddContent(HttpContent content)
        {
            this.content = content;
            return this;
        }

        public HttpRequestBuilder AddBearerToken(string bearerToken)
        {
            this.bearerToken = bearerToken;
            return this;
        }

        public HttpRequestBuilder AddAcceptHeader(string acceptHeader)
        {
            this.acceptHeader = acceptHeader;
            return this;
        }

        public HttpRequestBuilder AddTimeout(TimeSpan timeout)
        {
            this.timeout = timeout;
            return this;
        }

        public async Task<HttpResponseMessage> SendAsync()
        {
            try
            {
                // Check required arguments  
                EnsureArguments();

                // Setup request  
                var request = new HttpRequestMessage
                {
                    Method = method,
                    RequestUri = new Uri(requestUri)
                };

                if (content != null)
                    request.Content = content;

                if (!string.IsNullOrEmpty(bearerToken))
                    request.Headers.Authorization =
                      new AuthenticationHeaderValue("Bearer", bearerToken);

                request.Headers.Accept.Clear();
                if (!string.IsNullOrEmpty(acceptHeader))
                    request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue(acceptHeader));

                // Setup client  
                var client = new HttpClient
                {
                    Timeout = timeout
                };

                return await client.SendAsync(request);
            }
            catch (Exception)
            {

                throw;
            }
        }

        private void EnsureArguments()
        {
            if (this.method == null)
                throw new ArgumentNullException("Method");

            if (string.IsNullOrEmpty(this.requestUri))
                throw new ArgumentNullException("Request Uri");
        }
    }
}
