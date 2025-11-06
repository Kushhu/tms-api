// <copyright file="RecognitionCongfig.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>12-02-2025</date>
// <summary>Represents a record of face recognition config.</summary>

namespace School.Data.Models
{
    public static class RecognitionCongfig
    {
        public static string? FaceRecognitionApiUrl { get; set; }
        public static decimal DetProbThreshold { get; set; }
        public static int Limit { get; set; }
        public static string? ApiKey { get; set; }
        public static string? KeyName { get; set; }
        public static double SimilarityThreshold { get; set; }

    }
}
