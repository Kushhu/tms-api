// <copyright file="SendService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>11-09-2024</date>
// <summary>Interface of email send</summary>

using School.Notification.Helper;
using School.Send.Helper;
using System.Net.Mail;

namespace School.Send.Services.Interface
{
    public interface ISendService
    {
        Task<bool> SendMail(MailMessage mailMessage, MailConfig config);
        Task<bool> SendSms(SmsRequestModel message, string apiUrl);
        Task<bool> SendPushNotificationAsync(PushNotificationMessage pushNotification);
        Task<bool> SendNotificationToTopicAsync(PushNotificationMessage pushNotification, string topic);
        Task SubscribeDevicesToTopicAsync(List<string> deviceTokens, string topic);
        Task UnsubscribeDevicesFromTopicAsync(List<string> deviceTokens, string topic);
    }
}
