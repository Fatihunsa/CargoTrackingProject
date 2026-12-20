using CargoTracking.Data;
using CargoTracking.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System.Reflection.Metadata.Ecma335;

namespace CargoTracking.Controllers
{
    public class LocationsController
    {
        [Route("api/[controller]")]
        [ApiController]
        public class LocationsController : ControllerBase
        {
            private readonly AppDataContext _context;
            private readonly IMemoryCache _cache;
            private const string CitiesCacheKey = "CitiesCacheKey";
            private const string BranchesCacheKey = "BranchesCacheKey";
            public LocationsController(AppDataContext context, IMemoryCache cache)
            {
                _context = context;
                _cache = cache;
            }
            public LocationsController(AppDataContext context, IMemoryCache cache)
            {
                _context = context;
                _cache = cache;
            }

            [HttpGet("cities")]
            public async Task<IActionResult> GetCities()
            {
                if (!_cache.TryGetValue(CitiesCacheKey, out List<City>? cities))
                {
                    cities = await _context.Cities.AsNoTracking().ToListAsync();
                    var cacheOptions = new MemoryCacheEntryOptions()
                        .SetSlidingExpiration(TimeSpan.FromMinutes(30));
                    _cache.Set(CitiesCacheKey, cities, cacheOptions);
                }
                return Ok(new { Kaynak = "VeriTabanı", Veri = cities });
            }
            
             return Ok(new { Kaynak = "MemoryCache", Veri = cities });
            

         }
        [HttpGet("branches")]
        public async Task<IActionResult> GetBranches([FromQuery] int? cityId)
        {
            if (!_cache.TryGetValue(BranchesCacheKey, out List<Branch> branches))
            {
                branches = await _context.Branches.Include(b=>b.city).AsNoTracking().ToListAsync;
                var cacheOptions = new MemoryCacheEntryOptions()
                    .SetAbsoluteExpiration(TimeSpan.FromMinutes(30));
                _cache.Set(BranchesCacheKey, branches, cacheOptions);
            }
            if(cityId.HasValue)
            
                branches = branches!.Where(b => b.CityId == cityId.Value).ToList();
            
            return Ok(branches);
        }
    }
}
   
