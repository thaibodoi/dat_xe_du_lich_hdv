using ViVu.Admin.Models;
using Newtonsoft.Json;
using System;
using System.Configuration;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace ViVu.Admin.Services
{
    /// <summary>
    /// Lớp dùng chung gọi HTTP/JSON sang ThueXeAPI (tách hoàn toàn khỏi project Backend).
    /// </summary>
    public static class ThueXeApiClient
    {
        private static readonly HttpClient Client = new HttpClient();

        public static string BaseUrl
        {
            get
            {
                string url = ConfigurationManager.AppSettings["ApiBaseUrl"];
                return string.IsNullOrWhiteSpace(url) ? "http://localhost:59948" : url.TrimEnd('/');
            }
        }

        public static ApiResponseDto<T> Send<T>(HttpMethod method, string endpoint, object body = null, string token = null)
        {
            string url = BaseUrl + (endpoint.StartsWith("/") ? endpoint : "/" + endpoint);
            return Task.Run(async () =>
            {
                using (var req = new HttpRequestMessage(method, url))
                {
                    if (!string.IsNullOrWhiteSpace(token))
                    {
                        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                    }

                    if (body != null)
                    {
                        string json = JsonConvert.SerializeObject(body);
                        req.Content = new StringContent(json, Encoding.UTF8, "application/json");
                    }

                    using (var res = await Client.SendAsync(req).ConfigureAwait(false))
                    {
                        string raw = await res.Content.ReadAsStringAsync().ConfigureAwait(false);
                        var parsed = JsonConvert.DeserializeObject<ApiResponseDto<T>>(raw);
                        if (parsed == null)
                        {
                            return new ApiResponseDto<T>
                            {
                                Code = (int)res.StatusCode,
                                Message = res.IsSuccessStatusCode ? "Thành công" : "Lỗi gọi API",
                                Detail = raw
                            };
                        }
                        if (parsed.Code == 0) parsed.Code = (int)res.StatusCode;
                        return parsed;
                    }
                }
            }).GetAwaiter().GetResult();
        }

        public static ApiResponseDto<T> Get<T>(string endpoint, string token = null)
        {
            return Send<T>(HttpMethod.Get, endpoint, null, token);
        }

        public static ApiResponseDto<T> Post<T>(string endpoint, object body, string token = null)
        {
            return Send<T>(HttpMethod.Post, endpoint, body, token);
        }

        public static ApiResponseDto<T> Put<T>(string endpoint, object body, string token = null)
        {
            return Send<T>(HttpMethod.Put, endpoint, body, token);
        }

        public static ApiResponseDto<T> Delete<T>(string endpoint, string token = null)
        {
            return Send<T>(HttpMethod.Delete, endpoint, null, token);
        }

        public static ApiResponseDto<UploadResultDto> UploadImage(Stream fileStream, string fileName, string token)
        {
            string url = BaseUrl + "/api/xe/upload";
            return Task.Run(async () =>
            {
                using (var form = new MultipartFormDataContent())
                using (var content = new StreamContent(fileStream))
                using (var req = new HttpRequestMessage(HttpMethod.Post, url))
                {
                    if (!string.IsNullOrWhiteSpace(token))
                    {
                        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                    }
                    form.Add(content, "file", fileName);
                    req.Content = form;

                    using (var res = await Client.SendAsync(req).ConfigureAwait(false))
                    {
                        string raw = await res.Content.ReadAsStringAsync().ConfigureAwait(false);
                        return JsonConvert.DeserializeObject<ApiResponseDto<UploadResultDto>>(raw);
                    }
                }
            }).GetAwaiter().GetResult();
        }
    }
}
