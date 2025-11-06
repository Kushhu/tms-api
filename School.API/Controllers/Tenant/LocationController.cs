// <copyright file="LocationController.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>05-07-2024</date>
// <summary>Location controller</summary>

using Microsoft.AspNetCore.Mvc;
using School.API.Filters;
using School.Data.Entities;
using School.Data.Responses;
using School.Tenant.Service.Services.Interface;

namespace School.API.Controllers.Tenant
{
    /// <summary>
    /// Implementation of the location Service
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class LocationController : Controller
    {
        #region 'Initialization'
        /// <summary>
        /// State Tenant Service Instance 
        /// </summary>
        protected readonly ILocationService _locationService;
        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the location controller 
        /// </summary>
        /// <param name="locationService"></param>
        public LocationController(ILocationService locationService)
        {
            _locationService = locationService;
        }
        #endregion

        #region 'Functions'
        /// <summary>
        /// Get Country List 
        /// </summary>
        [HttpGet("countries")]
        public async Task<Response<List<Country>>> GetCountries()
        {
            return await _locationService.GetCountries();
        }

        /// <summary>
        /// Get states list using country code
        /// </summary>
        /// <param name="countryCode"></param>
        [HttpGet("countries/{countryCode}/states")]
        [ValidateModelState]
        public async Task<Response<List<State>>> GetStatesByCode(string countryCode)
        {
            return await _locationService.GetStatesByCode(countryCode);
        }

        /// <summary>
        /// Get district list using state code and country code
        /// </summary>
        /// <param name="countryCode"></param>
        /// <param name="stateCode"></param>
        [HttpGet("countries/{countryCode}/states/{stateCode}/districts")]
        [ValidateModelState]
        public async Task<Response<List<District>>> GetDistricts(string countryCode, string stateCode)
        {
            return await _locationService.GetDistricts(countryCode, stateCode);
        }

        /// <summary>
        /// Get cities list using district code, state code and country code
        /// </summary>
        /// <param name="countryCode"></param>
        /// <param name="stateCode"></param>
        /// <param name="districtCode"></param>
        [HttpGet("countries/{countryCode}/states/{stateCode}/districts/{districtCode}/cities")]
        [ValidateModelState]
        public async Task<Response<List<City>>> GetCities(string countryCode, string stateCode, string districtCode)
        {
            return await _locationService.GetCities(countryCode, stateCode, districtCode);
        }

        /// <summary>
        /// Get village list using city code, district code, state code and country code
        /// </summary>
        /// <param name="countryCode"></param>
        /// <param name="stateCode"></param>
        /// <param name="districtCode"></param>
        /// <param name="cityCode"></param>
        [HttpGet("countries/{countryCode}/states/{stateCode}/districts/{districtCode}/cities/{cityCode}/villages")]
        [ValidateModelState]
        public async Task<Response<List<Village>>> GetVillages(string countryCode, string stateCode, string districtCode, string cityCode)
        {
            return await _locationService.GetVillages(countryCode, stateCode, districtCode, cityCode);
        }

        #endregion
    }
}
