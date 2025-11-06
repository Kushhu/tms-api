// <copyright file="FaceRecognitionService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2025 All Rights Reserved
// </copyright>
// <author>Ruchit</author>
// <date>20-02-2025</date>
// <summary>Class for FaceRecognitionService</summary>

using KW.FaceAuth.Models;
using KW.FaceAuth.Models.Constants;
using KW.FaceAuth.Strategies;
using System.Text;
using System.Text.Json;

namespace KW.FaceAuth.Services
{
    /// <summary>
    /// Class for the FaceRecognitionService
    /// </summary>
    public class FaceRecognitionService : CompareFace, IFaceRecognitionService
    {
        /// <summary>
        /// Constructor of the FaceRecognitionService
        /// </summary>
        /// <param name="kwFaceAuthConfiguration"></param>
        public FaceRecognitionService(IKWFaceAuthConfiguration kwFaceAuthConfiguration) : base(kwFaceAuthConfiguration)
        {
            SetAuthenticationToken();
        }

        /// <summary>
        /// Recognize face
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        /// <exception cref="HttpRequestException"></exception>
        public async Task<RecognitionResult> Recognize(FaceRecognitionRequest model)
        {
            string url = string.Format(Url.RecognitionApiUrl, _kwFaceAuthConfiguration.FaceRecognitionApiUrl, _kwFaceAuthConfiguration.Limit, _kwFaceAuthConfiguration.DetProbThreshold);
            string jsonPayload = JsonSerializer.Serialize(model);
            StringContent content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

            HttpResponseMessage response = await PostAsync(url, content);
            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException(Message.FaceRecognitionFail);
            }

            RecognitionResult? result = await DeserializeResponse<RecognitionResult>(response);
            if (result == null || result?.Result == null || result.Result.Count <= 0)
            {
                throw new HttpRequestException(Message.NoRecognitionFound);
            }

            SubjectData? subject = result.Result[0].Subjects?.FirstOrDefault();
            if (subject == null || subject.Similarity < _kwFaceAuthConfiguration.SimilarityThreshold)
            {
                throw new HttpRequestException(Message.InsufficientSimilarity);
            }

            return result;
        }
    }
}
