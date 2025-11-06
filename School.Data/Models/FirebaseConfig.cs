// <copyright file="FirebaseConfig.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>14-02-2025</date>
// <summary>Represents a record of firebase config.</summary>

namespace School.Data.Models
{
    public class FirebaseConfig
    {
        public string? ApiKey { get; set; }
        public string? AuthDomain { get; set; }
        public string? ProjectId { get; set; }
        public string? StorageBucket { get; set; }
        public string? MessagingSenderId { get; set; }
        public string? AppId { get; set; }
        public string? MeasurementId { get; set; }
        public string? VapidKey {get; set;} 
    }
}
