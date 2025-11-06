// <copyright file="RecognitionResult.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2025 All Rights Reserved
// </copyright>
// <author>Ruchit</author>
// <date>20-02-2025</date>
// <summary>Class for the RecognitionResult</summary>

namespace KW.FaceAuth.Models
{
    public class RecognitionResult
    {
        public List<Result> Result { get; set; }
    }

    public class Result
    {
        public Age Age { get; set; }
        public GenderData Gender { get; set; }
        public Box Box { get; set; }
        public List<SubjectData> Subjects { get; set; }
    }

    public class Age
    {
        public double Probability { get; set; }
        public int High { get; set; }
        public int Low { get; set; }
    }

    public class GenderData
    {
        public double Probability { get; set; }
        public string Value { get; set; }
    }

    public class Box
    {
        public double Probability { get; set; }
        public int XMax { get; set; }
        public int YMax { get; set; }
        public int XMin { get; set; }
        public int YMin { get; set; }
    }

    public class SubjectData
    {
        public string Subject { get; set; }
        public double Similarity { get; set; }
    }
}
