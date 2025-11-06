// <copyright file="ClassShiftVm.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>05-02-2025</date>
// <summary>Represents a record of face recognition result.</summary>

namespace School.Data.Results
{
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

    public class Result
    {
        public Age Age { get; set; }
        public GenderData Gender { get; set; }
        public Box Box { get; set; }
        public List<SubjectData> Subjects { get; set; }  
    }

    public class RecognitionResult
    {
        public List<Result> Result { get; set; }
    }

}
