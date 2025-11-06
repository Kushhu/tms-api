// <copyright file="LocationService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>05-07-2024</date>
// <summary>Implementation of location interface</summary>

using Microsoft.EntityFrameworkCore;
using School.Data.Constants;
using School.Data.Entities;
using School.Data.Responses;
using School.DB.Context;
using School.Tenant.Service.Services.Interface;

namespace School.Tenant.Service.Services.Implementation
{
    /// <summary>
    /// Implementation of the location interface
    /// </summary>
    public class LocationService : ILocationService
    {
        #region 'Initialization'
        /// <summary>
        /// Tenant contaxt Instance 
        /// </summary>
        private readonly TenantContext _context;
        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the location service 
        /// </summary>
        /// <param name="context"></param>
        public LocationService(TenantContext context)
        {
            _context = context;
        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get country list
        /// </summary>
        /// <returns>List of country</returns>
        public async Task<Response<List<Country>>> GetCountries()
        {
            List<Country> countries = await _context.Country
                                        .Where(e => !e.IsDeleted)
                                        .ToListAsync();

            return new Response<List<Country>>(Status.Succeeded, System.Net.HttpStatusCode.OK, countries);
        }

        /// <summary>
        /// Get state list based on country code
        /// </summary>
        /// <param name="countryCode">countryCode<State></param>
        /// <returns>List of states list</returns>
        public async Task<Response<List<State>>> GetStatesByCode(string countryCode)
        {
            if (string.IsNullOrEmpty(countryCode))
            {
                return new Response<List<State>>(Status.Failed, System.Net.HttpStatusCode.BadRequest, Message.CountryCodeIsNull);
            }

            List<State> states = await _context.State
                                        .Where(e => e.CountryCode == countryCode && !e.IsDeleted)
                                        .ToListAsync();

            return new Response<List<State>>(Status.Succeeded, System.Net.HttpStatusCode.OK, states);
        }

        /// <summary>
        /// Get distric list based on country code & state code
        /// </summary>
        /// <param name="countryCode">countryCode<District></param>
        /// <param name="stateCode">stateCode<District></param>
        /// <returns>List of district list</returns>
        public async Task<Response<List<District>>> GetDistricts(string countryCode, string stateCode)
        {
            if (string.IsNullOrEmpty(countryCode) || string.IsNullOrEmpty(stateCode))
            {
                return new Response<List<District>>(Status.Failed, System.Net.HttpStatusCode.BadRequest, string.IsNullOrEmpty(countryCode) ? Message.CountryCodeIsNull : Message.StateCodeIsNull);
            }

            List<District> districts = await _context.District
                                        .Where(e => e.CountryCode == countryCode && e.StateCode == stateCode && !e.IsDeleted)
                                        .ToListAsync();

            return new Response<List<District>>(Status.Succeeded, System.Net.HttpStatusCode.OK, districts);
        }

        /// <summary>
        /// Get city list based on country code, state code, district code
        /// </summary>
        /// <param name="countryCode">countryCode<City></param>
        /// <param name="stateCode">stateCode<City></param>
        /// <param name="districtCode">districtCode<City></param>
        /// <returns>List of city list</returns>
        public async Task<Response<List<City>>> GetCities(string countryCode, string stateCode, string districtCode)
        {
            if (string.IsNullOrEmpty(countryCode) || string.IsNullOrEmpty(stateCode))
            {
                string errorMessage = string.Empty;
                switch (true)
                {
                    case bool _ when string.IsNullOrEmpty(countryCode):
                        errorMessage = Message.CountryCodeIsNull;
                        break;
                    case bool _ when string.IsNullOrEmpty(stateCode):
                        errorMessage = Message.StateCodeIsNull;
                        break;
                    case bool _ when string.IsNullOrEmpty(districtCode):
                        errorMessage = Message.DistrictCodeIsNull;
                        break;
                }
                return new Response<List<City>>(Status.Failed, System.Net.HttpStatusCode.BadRequest, errorMessage);
            }
            if (string.IsNullOrEmpty(districtCode))
            {
                return new Response<List<City>>(Status.Failed, System.Net.HttpStatusCode.BadRequest, Message.DistrictCodeIsNull);
            }

            List<City> cities = await _context.City
                                        .Where(e => e.CountryCode == countryCode && e.StateCode == stateCode && e.DistrictCode == districtCode && !e.IsDeleted)
                                        .ToListAsync();

            return new Response<List<City>>(Status.Succeeded, System.Net.HttpStatusCode.OK, cities);
        }

        /// <summary>
        /// Get village list based on country code, state code, district code & city code
        /// </summary>
        /// <param name="countryCode">countryCode<Village></param>
        /// <param name="stateCode">stateCode<Village></param>
        /// <param name="districtCode">districtCode<Village></param>
        /// <param name="cityCode">cityCode<Village></param>
        /// <returns>List of village list</returns>
        public async Task<Response<List<Village>>> GetVillages(string countryCode, string stateCode, string districtCode, string cityCode)
        {
            if (string.IsNullOrEmpty(countryCode) || string.IsNullOrEmpty(stateCode) || string.IsNullOrEmpty(districtCode) || string.IsNullOrEmpty(cityCode))
            {
                string errorMessage = string.Empty;
                switch (true)
                {
                    case bool _ when string.IsNullOrEmpty(countryCode):
                        errorMessage = Message.CountryCodeIsNull;
                        break;
                    case bool _ when string.IsNullOrEmpty(stateCode):
                        errorMessage = Message.StateCodeIsNull;
                        break;
                    case bool _ when string.IsNullOrEmpty(districtCode):
                        errorMessage = Message.DistrictCodeIsNull;
                        break;
                    case bool _ when string.IsNullOrEmpty(cityCode):
                        errorMessage = Message.CityCodeIsNull;
                        break;
                }
                return new Response<List<Village>>(Status.Failed, System.Net.HttpStatusCode.BadRequest, errorMessage);
            }

            List<Village> villages = await _context.Village
                                        .Where(e => e.CountryCode == countryCode && e.StateCode == stateCode && e.DistrictCode == districtCode &&
                                        e.CityCode == cityCode && !e.IsDeleted)
                                        .ToListAsync();

            return new Response<List<Village>>(Status.Succeeded, System.Net.HttpStatusCode.OK, villages);
        }
        #endregion
    }
}
