// <copyright file="SendService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>11-09-2024</date>
// <summary>Implementation of email send</summary>

using School.Send.Helper;
using School.Send.Services.Interface;
using System.Net;
using System.Net.Mail;
using School.Notification.Helper;
using System.Text;
using FirebaseAdmin.Messaging;
using School.Data.Constants;
using System.Text.Json;
using Microsoft.Extensions.Configuration;

namespace School.Send.Services.Implementation
{
    public class SendService : ISendService
    {
        #region 'Declaration'
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configService;
        #endregion
        public SendService(IConfiguration configuration) {
            _httpClient = new HttpClient();
            _configService = configuration;
        }

        public async Task<bool> SendMail(MailMessage mailMessage, MailConfig config)
        {
            mailMessage.IsBodyHtml = true;
            try
            {
                if (config.HostName == null || config.Port == null || config.User == null || config.Password == null)
                {
                    throw new InvalidOperationException(Data.Constants.Message.EmailConfig);
                }

                using (SmtpClient smtp = new SmtpClient(config.HostName, Convert.ToInt32(config.Port)))
                {
                    smtp.UseDefaultCredentials = false;
                    smtp.Credentials = new NetworkCredential(config.User, config.Password);
                    smtp.EnableSsl = true;
                    smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                    await smtp.SendMailAsync(mailMessage);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error sending email: {ex.Message}");
                return false;
            }
            return true;
        }

        public async Task<bool> SendSms(SmsRequestModel message, string apiUrl)
        {
            try
            {
                string content = JsonSerializer.Serialize(message);
                var jsonContent = new StringContent(content, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await _httpClient.PostAsync(apiUrl, jsonContent);

                string responseBody = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<bool> SendPushNotificationAsync(PushNotificationMessage pushNotification)
        {
            try
            {
                var message = new FirebaseAdmin.Messaging.MulticastMessage
                {
                    Tokens = pushNotification.DeviceToken,
                    Notification = new FirebaseAdmin.Messaging.Notification
                    {
                        Title = pushNotification.Title,
                        Body = pushNotification.Body
                    },
                };

                var data = await FirebaseMessaging.DefaultInstance.SendEachForMulticastAsync(message);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error sending push notification: {ex.Message}");
                return false;
            }
            return true;
        }

        public async Task<bool> SendNotificationToTopicAsync(PushNotificationMessage pushNotification, string topic)
        {
            try
            {
                var message = new FirebaseAdmin.Messaging.Message
                {
                    Topic = topic, 
                    Notification = new FirebaseAdmin.Messaging.Notification
                    {
                        Title = pushNotification.Title,
                        Body = pushNotification.Body
                    },
                };

                string response = await FirebaseMessaging.DefaultInstance.SendAsync(message);
            }
            catch (Exception ex)
            {
                return false;
            }
            return true;
        }

        public async Task SubscribeDevicesToTopicAsync(List<string> deviceTokens, string topic)
        {
            if (deviceTokens.Count > 0)
            {
                var response = await FirebaseMessaging.DefaultInstance.SubscribeToTopicAsync(deviceTokens, topic);
            }
        }

        public async Task UnsubscribeDevicesFromTopicAsync(List<string> deviceTokens, string topic)
        {
            if(deviceTokens.Count > 0)
            {
                var response = await FirebaseMessaging.DefaultInstance.UnsubscribeFromTopicAsync(deviceTokens, topic);
            }
        }

    }
}
