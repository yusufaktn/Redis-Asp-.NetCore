using InMemoryApp.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace InMemoryApp.Web.Controllers
{
    public class ProductController : Controller
    {
        private IMemoryCache _memoryCache;
        public ProductController(IMemoryCache memoryCache)
        {
            _memoryCache = memoryCache;
        }

        public IActionResult Index()
        {
           MemoryCacheEntryOptions options = new MemoryCacheEntryOptions();
            options.AbsoluteExpiration = DateTime.Now.AddSeconds(40);
            options.SlidingExpiration = TimeSpan.FromSeconds(10);
            options.Priority = CacheItemPriority.High; // Cache önceliği yüksek olarak ayarlandı. Farklı öncelik seviyeleri de kullanılabilir. Mesela Low, Normal, NeverRemove
            options.RegisterPostEvictionCallback((key, value, reason, state) =>
            {
                Console.WriteLine($"Cache'den silinen öğe: {key} -> {value}, Sebep: {reason}");
            });

            _memoryCache.Set<string>("Zaman", DateTime.Now.ToString(),options);
            Console.WriteLine("Cache'e zaman eklendi." +options);



            Product product = new Product()
            {
                Id = 1,
                Name = "Kalem",
                Price = 20
            };

            _memoryCache.Set<Product>("Urun:1", product);


            return View();
        }

        public IActionResult Show()
        {

            _memoryCache.GetOrCreate("Zaman", entry =>
            {

                return "Süre doldu Cache yok oldu.";

            });
             _memoryCache.TryGetValue<Product>("Urun:1", out Product product);
            ViewBag.Urun = product;
            ViewBag.Zaman = _memoryCache.Get<string>("Zaman");

            return View();
        }
    }
}
