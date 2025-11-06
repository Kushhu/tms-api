// <copyright file="DirectoryService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>02-07-2024</date>
// <summary>All common function for directory</summary>

using Microsoft.AspNetCore.Http;
using School.Core.Helper;
using School.Data.Constants;

namespace School.Tenant.Service.Services.Implementation
{
    public class DirectoryService
    {
        /// <summary>
        /// Check directory is available or not.
        /// </summary>
        /// <param name="path"></param>
        /// <returns>If directory exist then true else false</returns>
        public bool DirectoryExists(string path)
        {
            return Directory.Exists(path);
        }

        /// <summary>
        /// Create directory if not available.
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public void CreateDirectory(string path)
        {
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
        }

        /// <summary>
        /// Delete directory.
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public void DeleteDirectory(string path)
        {
            if (!Directory.Exists(path))
            {
                return;
            }
            Directory.Delete(path, true);
        }

        /// <summary>
        /// Delete one file from directory.
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public void DeleteFile(string path)
        {
            if (!File.Exists(path))
            {
                return;
            }
            File.Delete(path);
        }

        /// <summary>
        /// Delete existing files from directory.
        /// </summary>
        /// <param name="path"></param>
        /// <param name="prefix"></param>
        /// <returns></returns>
        public void DeleteOldFiles(string path, string prefix)
        {
            if (!Directory.Exists(path))
            {
                return;
            }

            DirectoryInfo di = new DirectoryInfo(path);
            foreach (FileInfo file in di.GetFiles())
            {
                if (file.Name.StartsWith(prefix))
                {
                    file.Delete();
                }
            }
        }

        /// <summary>
        /// this common function is use for upload image to pericular folder.
        /// It use to upload image file.
        /// </summary>
        /// <param name="logo"></param>
        /// <param name="id"></param>
        /// <param name="folderName"></param>
        /// <param name="prefix"></param>
        /// <returns></returns>
        public async Task<string> UploadFile(IFormFile image, Guid id, string folderName, string prefix)
        {
            string uploadPath = Path.Combine(FileHelper.GetWwwRoorPath(), folderName, id.ToString());
            CreateDirectory(uploadPath);
            string uniqueFileName = FileHelper.GetUniqueFileName(prefix, image);
            string filePath = Path.Combine(uploadPath, uniqueFileName);
            string tempFilePath = Path.Combine(uploadPath, Guid.NewGuid().ToString() + Path.GetExtension(image.FileName));

            try
            {
                using (Stream fileStream = new FileStream(tempFilePath, FileMode.Create))
                {
                    await image.CopyToAsync(fileStream);
                }
                File.Move(tempFilePath, filePath);
                return Path.Combine(folderName, id.ToString(), uniqueFileName);
            }
            catch (Exception ex)
            {
                //Remove temporory file
                DeleteDirectory(tempFilePath);
                throw new Exception(Message.FileUploadFailed, ex);
            }
        }

        /// <summary>
        /// Convert image into base64 format
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        public async Task<string> ConvertIFormFileToBase64(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return string.Empty;
            }

            using (var memoryStream = new MemoryStream())
            {
                await file.CopyToAsync(memoryStream);
                byte[] fileBytes = memoryStream.ToArray();
                return Convert.ToBase64String(fileBytes);
            }
        }
    }
}
