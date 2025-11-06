// <copyright file="RecognitionService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>05-02-2025</date>
// <summary>Implementation of recognition interface</summary>

using Microsoft.Extensions.Configuration;
using School.Data.Models;
using School.Data.ViewModels;
using School.Tenant.Service.Services.Interface;
using System.Text;
using System.Text.Json;

namespace School.Tenant.Service.Services.Implementation
{
    /// <summary>
    /// Implementation of the recognition interface
    /// </summary>
    public class RecognitionService : IRecognitionService
    {
        #region 'Declaration'
        HttpClient http = new HttpClient();
        private readonly IConfiguration _configService;
        #endregion

        public RecognitionService(IConfiguration configService)
        {
            _configService = configService;
        }

        /// <summary>
        /// Get base 64 bit image, detect image and give response
        /// </summary>
        /// <param name="model">Object</param>
        /// <returns>using face auth api get response</returns>
        public async Task<HttpResponseMessage> Recognize(StudentAttendanceVm model)
        {
            RecognitionCongfig.FaceRecognitionApiUrl = _configService.GetSection("RecognitionCongfig:FaceRecognitionApiUrl").Value;
            RecognitionCongfig.DetProbThreshold = Convert.ToDecimal(_configService.GetSection("RecognitionCongfig:DetProbThreshold").Value);
            RecognitionCongfig.Limit = Convert.ToInt16(_configService.GetSection("RecognitionCongfig:Limit").Value);
            RecognitionCongfig.ApiKey = _configService.GetSection("RecognitionCongfig:ApiKey").Value;
            RecognitionCongfig.KeyName = _configService.GetSection("RecognitionCongfig:KeyName").Value;

            string url = RecognitionCongfig.FaceRecognitionApiUrl + "/recognition/recognize?" + "limit=" + RecognitionCongfig.Limit + "&det_prob_threshold=" + RecognitionCongfig.DetProbThreshold + "&face_plugins=age%2Cgender%27";
            var jsonPayload = JsonSerializer.Serialize(model);
            var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");
            http.DefaultRequestHeaders.Add(RecognitionCongfig.KeyName, RecognitionCongfig.ApiKey);

            try
            {
                HttpResponseMessage response = await http.PostAsync(url, content);
                return response;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }

        /// <summary>
        /// Deserialize response data
        /// </summary>
        /// <param name="response">Object</param>
        /// <returns>Return deserialize response</returns>
        public async Task<T?> DeserializeResponse<T>(HttpResponseMessage response)
        {
            string responseData = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<T>(responseData, new JsonSerializerOptions { PropertyNameCaseInsensitive = true});
        }
    }
}
