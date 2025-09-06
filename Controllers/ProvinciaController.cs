using System.Text.Json;
using CacheDistribuida.Datos;
using CacheDistribuida.Entidades;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Distributed;

namespace CacheDistribuida.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ProvinciaController : ControllerBase
    {
        private readonly IProvinciaRepo _repo;
        private readonly IDistributedCache _cache;
        public ProvinciaController(IProvinciaRepo provinciaRepo, IDistributedCache cache)
        {
            _repo = provinciaRepo;
            _cache = cache;

        }
        [HttpGet]
        public async Task<List<Provincia>> ObtenerTodas()
        {
            const string provinciasKey = "provincias";
            string? cachedData = await _cache.GetStringAsync(provinciasKey);

            List<Provincia> result;

            if (!string.IsNullOrEmpty(cachedData))

            return JsonSerializer.Deserialize<List<Provincia>>(cachedData);
            result = _repo.ObtenerTodas();
            await _cache.SetStringAsync(provinciasKey, JsonSerializer.Serialize(result));

            return result;

        }
    }
}
