// <copyright file="KWFaceAuthConfiguration.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2025 All Rights Reserved
// </copyright>
// <author>Ruchit</author>
// <date>20-02-2025</date>
// <summary>Implementation of KWFaceAuthConfiguration interface</summary>

namespace KW.FaceAuth.Models
{
    public class KWFaceAuthConfiguration : IKWFaceAuthConfiguration
    {
        public string? FaceRecognitionApiUrl { get; set; }
        public decimal DetProbThreshold { get; set; }
        public int Limit { get; set; }
        public string? ApiKey { get; set; }
        public string? KeyName { get; set; }
        public double SimilarityThreshold { get; set; }
        public string? subject { get; set; }
    }
}
