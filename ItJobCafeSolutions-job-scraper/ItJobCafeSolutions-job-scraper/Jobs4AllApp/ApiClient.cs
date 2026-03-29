
using Jobs4AllApp.Models;
using Jobs4AllApp.Utilities;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Web;
using ErrorLog = Jobs4AllApp.Models.ErrorLog;

namespace Jobs4AllApp
{
    public class ApiClient
    {
        private HttpClient _httpClient;
        public ApiClient()
        {
        }
        public string BuildSamUrl(string CompanyName, string mode = "", int start = 1, int length = 10)
        {
            string url = string.Empty;
            if (!string.IsNullOrEmpty(CompanyName))
            {
                string baseUrl = ConfigurationManager.AppSettings["DashBoardApi"];
                string api_key = ConfigurationManager.AppSettings["ApiKey"];
               
            }
            return url;
        }
        public string BuildCompleteUri(string relativePath)
        {
            string url = string.Empty;
            string baseUrl = ConfigurationManager.AppSettings["baseUrl"];          
            if (string.IsNullOrEmpty(baseUrl))
            {
                url = CombineUriToString(GetBaseUrl(), relativePath);
            }
            else
            {
                    url = CombineUriToString(baseUrl, relativePath);               
            }
            return url;
        }

        public string CombineUriToString(string baseUri, string relativeOrAbsoluteUri)
         {
            return new Uri(new Uri(baseUri), relativeOrAbsoluteUri).ToString();
        }

        public string GetBaseUrl()
        {
            var request = HttpContext.Current.Request;
            var address = string.Format("{0}://{1}", request.Url.Scheme, request.Url.Authority);
            return address;
        }

        public HttpClient Client
        {
            get
            {
                if (this._httpClient == null)
                {
                    HttpClient client = new HttpClient();
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    if (HttpContext.Current.Request.Cookies["Token"] != null)
                    {
                        var securitytoken = HttpContext.Current.Request.Cookies["Token"].Value;
                        if (!string.IsNullOrEmpty(securitytoken))
                        {
                            var UserID = HttpContext.Current.Request.Cookies["UserID"].Value;
                            var token = EncryptionHelper.Decrypt(securitytoken, UserID);
                            client.DefaultRequestHeaders.Add("Authorization", "Bearer " + token);
                        }
                        this._httpClient = client;
                    }
                    else
                        this._httpClient = client;

                }

                return this._httpClient;
            }
        }



        public HttpClient NewsClient
        {
            get
            {
                if (this._httpClient == null)
                {
                    HttpClient client = new HttpClient();
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    if (HttpContext.Current.Request.Cookies["PortalToken"] != null)
                    {
                        var securitytoken = "934388348888";
                        if (!string.IsNullOrEmpty(securitytoken))
                        {
                            //var UserID = HttpContext.Current.Request.Cookies["JobBoardUserID"].Value;
                            client.DefaultRequestHeaders.Add("Authorization", "Bearer " + securitytoken);
                            client.DefaultRequestHeaders.Add("Appname", "ItjobCafeJobboard");
                        }
                        this._httpClient = client;
                    }
                    else
                        this._httpClient = client;
                }
                return this._httpClient;
            }
        }


        public async Task<HttpResponseMessage> PostFormEncodedContent(string requestUri, FormUrlEncodedContent values)
        {
            var response = await Client.PostAsync(requestUri, values);
            return response;
        }
        public async Task<HttpResponseMessage> PostAsync(string requestUri, HttpContent content)
        {
            var completeUri = this.BuildCompleteUri(requestUri);
            HttpResponseMessage apiResponse = new HttpResponseMessage();
            try
            {
                this.Client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                apiResponse = await this.Client.PostAsync(completeUri, content);
                if (apiResponse.IsSuccessStatusCode)
                {
                    string responseData = apiResponse.Content.ReadAsStringAsync().Result;
                    if (!string.IsNullOrWhiteSpace(responseData))
                    {
                      
                    }
                }
                else
                {
                    // TODO: Log Errors
                }

                return apiResponse;
            }
            catch (Exception ex)
            {
               // ErrorLog.LogError(ex.Message, "Error in API Post Method");
                return apiResponse;
            }
        }

        public async Task<HttpResponseMessage> PostJsonEncodedContent<T>(string relativePath, T content)
        {
            HttpResponseMessage apiResponse = new HttpResponseMessage();
            if (this.Client != null)
            {
                try
                {
                    var completeUri = this.BuildCompleteUri(relativePath);
                    this.Client.DefaultRequestHeaders.Accept.Clear();
                    this.Client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    apiResponse = await this.Client.PostAsJsonAsync(completeUri, content);
                    return apiResponse;
                }
                catch (Exception ex)
                {
                   // ItjobCafeApp.Models.ErrorLog.LogError(ex.Message, "Error In API Interface");
                    return apiResponse;
                }
            }
            return apiResponse;

        }

        public async Task<HttpResponseMessage> PutJsonEncodedContent<T>(string relativePath, T content)
        {
            HttpResponseMessage apiResponse = new HttpResponseMessage();
            if (this.Client != null)
            {
                try
                {
                    var completeUri = this.BuildCompleteUri(relativePath);
                    this.Client.DefaultRequestHeaders.Accept.Clear();
                    this.Client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    apiResponse = await this.Client.PutAsJsonAsync(completeUri, content);

                    return apiResponse;
                }
                catch (Exception ex)
                {
                    ErrorLog.LogError(ex.Message, "Error In API Interface");

                }
            }
            return apiResponse;
        }

        public ApiResponse Update<T>(string relativePath, T content)
        {
            var response = new ApiResponse();
            if (this.Client != null)
            {
                try
                {
                    var completeUri = this.BuildCompleteUri(relativePath);
                    this.Client.DefaultRequestHeaders.Accept.Clear();
                    this.Client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    var result = this.Client.PutAsJsonAsync(completeUri, content);
                    string responseData = result.Result.Content.ReadAsStringAsync().Result;
                    if (result.Result.IsSuccessStatusCode)
                    {
                        //if (string.IsNullOrWhiteSpace(responseData))
                        //{
                        //    response.IsSuccessful = true;
                        //    response.Data = responseData;
                        //}
                        response.IsSuccessful = true;
                        response.Data = responseData;
                    }
                    else
                    {
                        if (!string.IsNullOrWhiteSpace(responseData))
                        {
                            response.IsSuccessful = false;
                            var model = JsonConvert.DeserializeObject<ErrorMsg>(response.Data);
                            response.ErrorMsg = model.Message;
                        }
                    }
                }
                catch (Exception ex)
                {
                    response.IsSuccessful = false;
                    ErrorLog.LogError(ex.Message, "Error In API Interface");

                }
            }
            return response;
        }

        public ApiResponse Save<T>(string relativePath, T content)
        {
            ApiResponse apiResponse = new ApiResponse();
            if (this.Client != null)
            {
                try
                {
                    var completeUri = this.BuildCompleteUri(relativePath);
                    this.Client.DefaultRequestHeaders.Accept.Clear();
                    this.Client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    var result = this.Client.PostAsJsonAsync(completeUri, content);
                    result.Wait();
                    if (result.Result.IsSuccessStatusCode)
                    {
                        apiResponse.IsSuccessful = true;
                        string responseData = result.Result.Content.ReadAsStringAsync().Result;
                        if (string.IsNullOrWhiteSpace(responseData))
                        {
                            apiResponse.IsSuccessful = true;
                            apiResponse.Data = responseData;
                        }
                    }
                    else
                    {
                        string responseData = result.Result.Content.ReadAsStringAsync().Result;
                        apiResponse.IsSuccessful = false;
                        var model = JsonConvert.DeserializeObject<ErrorMsg>(responseData);

                        apiResponse.Data = "";
                        apiResponse.ErrorMsg = model.Message;
                    }

                    return apiResponse;
                }
                catch (Exception ex)
                {
                    apiResponse.IsSuccessful = false;
                    ErrorLog.LogError(ex.Message, "Error In API Interface");
                    return apiResponse;
                }
            }
            return apiResponse;
        }
        
        //added by uma

        public ApiResponse SavePayment<T>(string relativePath, T content)
        {
            string Transactionid = string.Empty;
            string Status = string.Empty;
            ApiResponse apiResponse = new ApiResponse();
            if (this.Client != null)
            {
                try
                {
                    var completeUri = this.BuildCompleteUri(relativePath);
                    this.Client.DefaultRequestHeaders.Accept.Clear();
                    this.Client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    var result = this.Client.PostAsJsonAsync(completeUri, content);
                    result.Wait();
                    if (result.Result.IsSuccessStatusCode)
                    {
                        apiResponse.IsSuccessful = true;
                        if (result.Result.Headers.Contains("Transactionid"))
                        {    //need to check for tractionid ref
                            var accestoken = result.Result.Headers.GetValues("Transactionid");
                            foreach (var item in accestoken)
                            {
                                if (item != null)
                                {
                                    Transactionid = item.ToString();
                                }
                            }

                            apiResponse.Data = Transactionid;
                        }
                        //string responseData = result.Result.Content.ReadAsStringAsync().Result;

                        //if (string.IsNullOrWhiteSpace(responseData))
                        //{
                        //    apiResponse.IsSuccessful = true;
                        //    apiResponse.Data = responseData;
                        //}
                   
                    else if (result.Result.Headers.Contains("Status"))
                    {
                        var statustoken = result.Result.Headers.GetValues("Status");
                        foreach (var item in statustoken)
                        {
                            if (item != null)
                            {
                                Status = item.ToString();
                            }
                        }
                        apiResponse.Data = Status;
                    }
                   }
                    else
                    {
                        string responseData = result.Result.Content.ReadAsStringAsync().Result;
                        apiResponse.IsSuccessful = false;
                        var model = JsonConvert.DeserializeObject<ErrorMsg>(responseData);

                        apiResponse.Data = "";
                        apiResponse.ErrorMsg = model.Message;
                    }

                    return apiResponse;
                }
                catch (Exception ex)
                {
                    apiResponse.IsSuccessful = false;
                    ErrorLog.LogError(ex.Message, "Error In API Interface");
                    return apiResponse;
                }
            }
            return apiResponse;
        }

        //end changes



        public ApiResponse DeleteAsyc(string relativePath)
        {
            var completeUri = this.BuildCompleteUri(relativePath);
            ApiResponse response = new ApiResponse();
            try
            {
                var deleteResult = Client.DeleteAsync(new Uri(completeUri));
                if (deleteResult.Result.IsSuccessStatusCode)
                {
                    string responseData = deleteResult.Result.Content.ReadAsStringAsync().Result;
                    if (string.IsNullOrWhiteSpace(responseData))
                    {
                        response.IsSuccessful = true;
                        response.Data = responseData;
                    }
                }
                else
                {
                    string responseData = deleteResult.Result.Content.ReadAsStringAsync().Result;

                    response.IsSuccessful = false;
                    response.Data = null;
                    response.ErrorMsg = responseData;
                    // response.StatusCode = "34343";
                }

                return response;
            }
            catch (Exception ex)
            {
                var mes = ex;
                response.IsSuccessful = false;
                response.Data = null;
                //response.StatusCode = "34343";

            }
            return response;
        }

        public ApiResponse GetAsync(string relativePath)
        {
            var completeUri = this.BuildCompleteUri(relativePath);
            ApiResponse response = new ApiResponse();
            try
            {
                if (this.Client != null)
                {
                    this.Client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    var output = Client.GetAsync(new Uri(completeUri));
                    output.Wait();
                    if (output.Result.IsSuccessStatusCode)
                    {
                        string responseData = output.Result.Content.ReadAsStringAsync().Result;
                        if (!string.IsNullOrWhiteSpace(responseData))
                        {
                            response.IsSuccessful = true;
                            response.Data = responseData;
                        }
                    }
                    else
                    {
                        string responseData = output.Result.Content.ReadAsStringAsync().Result;
                        if (!string.IsNullOrWhiteSpace(responseData))
                        {
                            response.IsSuccessful = false;
                            response.ErrorMsg = responseData;
                        }
                    }
                }
                return response;
            }
            catch (Exception ex)
            {
                ErrorLog.LogError(ex.Message, "Error In API Interface");
                response.IsSuccessful = false;
                return response;
            }

        }

    }
}

/// <summary>
/// APIClinet Interface
/// </summary>

public interface IApiClient
{
    ApiResponse GetAsync(string relativePath);
    Task<HttpResponseMessage> PostAsync(string requestUri, HttpContent content);
    Task<HttpResponseMessage> PostFormEncodedContent(string requestUri, FormUrlEncodedContent values);
    Task<HttpResponseMessage> PostJsonEncodedContent<T>(string requestUri, T content);
    Task<HttpResponseMessage> PutJsonEncodedContent<T>(string requestUri, T content);
    ApiResponse DeleteAsyc(string relativePath);
    ApiResponse Update<T>(string relativePath, T content);
    ApiResponse Save<T>(string relativePath, T content);

}

/// <summary>
/// API Response Message 
/// </summary>
[Serializable]
public class ApiResponse
{
    private bool _successful;
    private string _data;
    public ApiResponse()
    {
        this._data = string.Empty;
        this._successful = false;

    }
    public string Data { get; set; }
    public bool IsSuccessful { get; set; }    
    public string ErrorMsg { get; set; }
    public string StatusCode { get; set; }
}

public class ErrorMsg
{
    public string Message { get; set; }
}