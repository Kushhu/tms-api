// <copyright file="ILocationService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>05-07-2024</date>
// <summary>Interface for location controller</summary>

using School.Data.Entities;
using School.Data.Responses;

namespace School.Tenant.Service.Services.Interface
{
    public interface ILocationService 
    {
        Task<Response<List<Country>>> GetCountries();
        Task<Response<List<State>>> GetStatesByCode(string countryCode);
        Task<Response<List<District>>> GetDistricts(string countryCode, string stateCode);
        Task<Response<List<City>>> GetCities(string countryCode, string stateCode, string districtCode);
        Task<Response<List<Village>>> GetVillages(string countryCode, string stateCode, string districtCode, string cityCode);
    }
}
