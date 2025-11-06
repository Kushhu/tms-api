// <copyright file="FileHelper.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>28-06-2024</date>
// <summary>This is for all common file functin</summary>

using Microsoft.AspNetCore.Http;
using School.Data.Constants;

namespace School.Core.Helper
{
    public static class FileHelper
    {
        /// <summary>
        /// Get Unique file name.
        /// </summary>
        /// <param name="preDefine"></param>
        /// <param name="profile"></param>
        /// <returns>Uniqe Name</returns>
        public static string GetUniqueFileName(string preDefine, IFormFile profile)
        {
            return preDefine + DateTime.Now.ToString("ddMMyyyyHHmmssff") + "." + profile.ContentType.Split(@"/")[1];
        }

        /// <summary>
        /// Get Wwwroot directory path.
        /// </summary>
        /// <returns>wwwroot path</returns>
        public static string GetWwwRoorPath()
        {
            return Path.Combine(Directory.GetCurrentDirectory(), Files.WwwRoot);
        }

        /// <summary>
        /// Validates if the uploaded file is an image.
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        public static bool IsImage(IFormFile file)
        {
            string[] validImageTypes = { "image/jpeg", "image/png", "image/gif", "image/bmp", "image/svg+xml", "image/webp" };
            return validImageTypes.Contains(file.ContentType.ToLower());
        }

        /// <summary>
        /// Validates if the uploaded file is an image or pdf.
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        public static bool IsPdfOrImage(IFormFile file)
        {
            string[] validPdfTypes = { "image/jpeg", "image/png", "image/gif", "image/bmp", "image/svg+xml", "image/webp", "application/pdf" };
            return validPdfTypes.Contains(file.ContentType.ToLower());
        }
    }
}
