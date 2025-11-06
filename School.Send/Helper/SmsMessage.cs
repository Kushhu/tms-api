// <copyright file="SMSMessage.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Yash</author>
// <date>12-02-2025</date>
// <summary>Implementation of SMS Messaage Classes</summary>

using System.Text.Json.Serialization;

namespace School.Notification.Helper
{
    public class SmsRequestModel
    {
        [JsonPropertyName("MESSAGE")]
        public SmsMessageDetails? Message { get; set; }
    }

    public class SmsMessageDetails
    {
        [JsonPropertyName("AUTHKEY")]
        public string? AuthKey { get; set; }

        [JsonPropertyName("ROUTE")]
        public string? Route { get; set; }

        [JsonPropertyName("TEMPLATEID")]
        public string? TemplateId { get; set; }

        [JsonPropertyName("SENDER")]
        public string? Sender { get; set; }

        [JsonPropertyName("SMS")]
        public List<SmsRecipient>? Sms { get; set; }
    }

    public class SmsRecipient
    {
        [JsonPropertyName("ADDRESS")]
        public string? Address { get; set; }

        [JsonPropertyName("TEXT")]
        public string? Text { get; set; }
    }
}
