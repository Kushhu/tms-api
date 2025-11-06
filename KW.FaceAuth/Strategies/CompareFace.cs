// <copyright file="CompareFace.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2025 All Rights Reserved
// </copyright>
// <author>Ruchit</author>
// <date>20-02-2025</date>
// <summary>Class for CompareFace</summary>

using KW.FaceAuth.Models;
using System.Text.Json;

namespace KW.FaceAuth.Strategies
{
    public abstract class CompareFace
    {
        /// <summary>
        /// Instance of the HttpClient
        /// </summary>
        protected readonly HttpClient _httpClient;

        /// <summary>
        /// Instance of the Face Auth Configuration
        /// </summary>
        protected readonly IKWFaceAuthConfiguration _kwFaceAuthConfiguration;

        /// <summary>
        /// Constructor of the CompareFace
        /// </summary>
        /// <param name="kwFaceAuthConfiguration"></param>
        protected CompareFace(IKWFaceAuthConfiguration kwFaceAuthConfiguration)
        {
            _kwFaceAuthConfiguration = kwFaceAuthConfiguration;
            _httpClient = new HttpClient();
        }

        /// <summary>
        /// Set Authentication token in HttpClient instance
        /// </summary>
        protected void SetAuthenticationToken()
        {
            _httpClient.DefaultRequestHeaders.Add(_kwFaceAuthConfiguration.KeyName!, _kwFaceAuthConfiguration.ApiKey);
        }

        /// <summary>
        /// Make HTTP Post request
        /// </summary>
        /// <param name="url"></param>
        /// <param name="content"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        protected async Task<HttpResponseMessage> PostAsync(string url, StringContent content)
        {
            try
            {
                return await _httpClient.PostAsync(url, content);
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message, ex);
            }
        }

        /// <summary>
        /// Deserialize HttpResponseMessage into class instance
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="response"></param>
        /// <returns></returns>
        public async Task<T?> DeserializeResponse<T>(HttpResponseMessage response)
        {
            string responseData = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<T>(responseData, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }
    }
}
