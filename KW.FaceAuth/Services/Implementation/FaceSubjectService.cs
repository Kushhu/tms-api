// <copyright file="FaceSubjectService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2025 All Rights Reserved
// </copyright>
// <author>Ruchit</author>
// <date>20-02-2025</date>
// <summary>Class for FaceSubjectService</summary>

using KW.FaceAuth.Models;
using KW.FaceAuth.Models.Constants;
using KW.FaceAuth.Models.Requests;
using KW.FaceAuth.Models.Results;
using KW.FaceAuth.Services.Interface;
using KW.FaceAuth.Strategies;
using System.Text;
using System.Text.Json;

namespace KW.FaceAuth.Services.Implementation
{
    /// <summary>
    /// Class for the FaceSubjectService
    /// </summary>
    public class FaceSubjectService : CompareFace, IFaceSubjectService
    {
        /// <summary>
        /// Constructor of the FaceSubjectService
        /// </summary>
        /// <param name="kwFaceAuthConfiguration"></param>
        public FaceSubjectService(IKWFaceAuthConfiguration kwFaceAuthConfiguration) : base(kwFaceAuthConfiguration)
        {
            SetAuthenticationToken();
        }

        /// <summary>
        /// Add Subject Example for face recognition
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        /// <exception cref="HttpRequestException"></exception>
        public async Task<SubjectAddResult> AddSubject(SubjectAddRequest model)
        {
            string url = string.Format(Url.FaceSubjectApiUrl, _kwFaceAuthConfiguration.FaceRecognitionApiUrl, _kwFaceAuthConfiguration.subject, _kwFaceAuthConfiguration.DetProbThreshold);
            string jsonPayload = JsonSerializer.Serialize(model);
            StringContent content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

            HttpResponseMessage response = await PostAsync(url, content);

            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException(Message.FaceRecognitionFail);
            }

            SubjectAddResult? result = await DeserializeResponse<SubjectAddResult>(response);
            if (result == null || string.IsNullOrEmpty(result?.subject) || string.IsNullOrEmpty(result?.image_id))
            {
                throw new HttpRequestException(Message.SubjectUploadFailed);
            }

            return result;
        }
    }
}
