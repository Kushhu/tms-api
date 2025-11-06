// <copyright file="IFaceRecognitionService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2025 All Rights Reserved
// </copyright>
// <author>Ruchit</author>
// <date>20-02-2025</date>
// <summary>Interface for face recognition service</summary>

using KW.FaceAuth.Models;
using KW.FaceAuth.Models.Requests;
using KW.FaceAuth.Models.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KW.FaceAuth.Services.Interface
{
    /// <summary>
    /// Interface of the subject service
    /// </summary>
    public interface IFaceSubjectService
    {
        /// <summary>
        /// Add subject
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        /// <exception cref="HttpRequestException"></exception>
        Task<SubjectAddResult> AddSubject(SubjectAddRequest model);
    }
}
