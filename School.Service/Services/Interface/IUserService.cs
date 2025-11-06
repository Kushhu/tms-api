// <copyright file="IUserService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Ruchit</author>
// <date>30-06-2024</date>
// <summary>Interface for user controller</summary>

using School.Data.Entities;
using School.Data.Filters;
using School.Data.Responses;
using School.Data.Results;

namespace School.Tenant.Service
{
    public interface IUserService : IVmService<User, User, UserFilter, Result<User>>
    {
        /// <summary>
        /// Get Active user by UserName
        /// </summary>
        /// <param name="userName"></param>
        /// <returns>User Record</returns>
        Task<User> GetUserByUserName(string userName);

        /// <summary>
        /// Get Active user details by uid
        /// </summary>
        /// <param name="userUid"></param>
        /// <returns>User Record</returns>
        Task<UserDetail> GetUserDetailByUserUid(Guid userUid);

        /// <summary>
        /// Create default user for the entity
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        Task CreateDefaultUser(User user);

        /// <summary>
        /// Get user details
        /// </summary>
        /// <returns></returns>
        Task<Response> GetUserDetail();

        /// <summary>
        /// Reset password of the user
        /// </summary>
        /// <param name="user"></param>
        /// <param name="newPassword"></param>
        /// <returns></returns>
        Task<User> ResetPassword(User user, string newPassword);

        /// <summary>
        /// Generate temporary password for the user
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        Task<string> GenerateTemporaryPassword(User user);

        Task<Response<Result<User>>> GetUserByType(UserFilter filter);
        Task<Result<User>> UpdateByKwAsync(User model, Guid id);
        Task<Guid> GetInfoId();
    }
}