// <copyright file="IBoardService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>06-08-2024</date>
// <summary>Interface for board controller</summary>

using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;

namespace School.Tenant.Service.Services.Interface
{
    public interface IBoardService : IVmService<Board, Board, Filter, Result<Board>>
    {
    }
}
