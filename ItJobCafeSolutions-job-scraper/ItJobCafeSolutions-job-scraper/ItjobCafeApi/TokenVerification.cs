using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;

namespace ItjobCafeApi
{
    public class TokenVerification: DelegatingHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, System.Threading.CancellationToken cancellationToken)
        {
            //var bearerToken = request.GetQueryNameValuePairs().
            //    Where(kvp => kvp.Key == "bearertoken")
            //    .Select(kvp => kvp.Value)
            //    .FirstOrDefault();

            ////QueryString exists and Header doesn't
            //if (!string.IsNullOrWhiteSpace(bearerToken) && !request.Headers.Any(x => x.Key == "Authorization"))
            //{
            //    request.Headers.Add("Authorization", "Bearer " + bearerToken);
            //}

              var requesturl= request.RequestUri;

            return base.SendAsync(request, cancellationToken);
        }
    }

    
}