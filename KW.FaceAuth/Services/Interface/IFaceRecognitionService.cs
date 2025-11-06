// <copyright file="IFaceRecognitionService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2025 All Rights Reserved
// </copyright>
// <author>Ruchit</author>
// <date>20-02-2025</date>
// <summary>Interface for face recognition service</summary>

using KW.FaceAuth.Models;

namespace KW.FaceAuth.Services
{
    /// <summary>
    /// Interface of the face recognition service
    /// </summary>
    public interface IFaceRecognitionService
    {
        /// <summary>
        /// Recognize face
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        /// <exception cref="HttpRequestException"></exception>
        Task<RecognitionResult> Recognize(FaceRecognitionRequest model);
    }
}
