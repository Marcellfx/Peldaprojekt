using System.Diagnostics;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Tanulokezelo_MVC_API.Models;

namespace Tanulokezelo_MVC_API.Controllers
{
    public class HomeController : Controller
    {
        private readonly HttpClient httpClient;
        //Http kliens API híváshoz
        public HomeController(IHttpClientFactory factory)
        {
            httpClient = factory.CreateClient();
            httpClient.BaseAddress = new Uri("https://localhost:7286");
            // Az alkalmazás portja / URL-je
        }
        public async Task<IActionResult> Index()
        {
            //API hívás: GET /api/studentapi
            var valasz = await httpClient.GetAsync("api/studentapi");
            //API -> JSON fájl érkezik

            var json = await valasz.Content.ReadAsStringAsync();
            var lista = JsonSerializer.Deserialize<List<StudentDTO>>(json,new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
            return View(lista);
        }

        public async Task<IActionResult> Sort()
        {
            var valasz = await httpClient.GetAsync("api/studentapi");
            //API -> JSON fájl érkezik

            var json = await valasz.Content.ReadAsStringAsync();
            var lista = JsonSerializer.Deserialize<List<StudentDTO>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
            StudentDTO2 studentDTO2 = new StudentDTO2() { Students = lista };
            return View(studentDTO2);
        }

        [HttpPost]
        public async Task<IActionResult> Sort(StudentDTO2 avg)
        {
            //API hívás: GET /api/studentapi
            var valasz = await httpClient.GetAsync($"api/studentapi/avg/{avg.Feltetel}");
            //API -> JSON fájl érkezik

            var json = await valasz.Content.ReadAsStringAsync();
            var lista = JsonSerializer.Deserialize<List<StudentDTO>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
            StudentDTO2 studentDTO2 = new StudentDTO2() { Students = lista };
            return View(studentDTO2);
        }

        public async Task<IActionResult> Details(int om)
        {
            var valasz = await httpClient.GetAsync($"api/studentapi/{om}");
            var json = await valasz.Content.ReadAsStringAsync();
            var tanulo = JsonSerializer.Deserialize<StudentDTO>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            return !valasz.IsSuccessStatusCode ? NotFound() : View(tanulo);
        }

        // Ûrlap megnyitása
        public IActionResult Create()
        {
            return View();
        }

        //Tanuló felvétele
        [HttpPost]
        public async Task<IActionResult> Create(StudentDTO tanulo)
        {
            //C# objektum -> JSON
            var json = JsonSerializer.Serialize(tanulo);
            var data = new StringContent(json,Encoding.UTF8,"application/json");

            //API hívás: POST /api/studentapi/create
            await httpClient.PostAsync("/api/studentapi/create", data);

            return RedirectToAction("Index");
        }
        //Törlés
        public async Task<IActionResult> Delete(int om)
        {
            //API hívás
            await httpClient.DeleteAsync($"/api/studentapi/delete/{om}");
            return RedirectToAction("Index");
        }
        //Módosítás
        public async Task<IActionResult> Update(int om)
        {
            //API hívás
            var valasz = await httpClient.GetAsync($"/api/studentapi/{om}");
            var json = await valasz.Content.ReadAsStringAsync();
            return !valasz.IsSuccessStatusCode ? NotFound() : View(JsonSerializer.Deserialize<StudentDTO>(json, new JsonSerializerOptions() { PropertyNameCaseInsensitive = true }));
        }
        [HttpPost]
        public async Task<IActionResult> Update(StudentDTO tanulo)
        {
            // C# objektum -> JSON
            var json = JsonSerializer.Serialize(tanulo);
            var data = new StringContent(json, Encoding.UTF8, "application/json");

            //API hívás: Put /api/studentapi/update
            await httpClient.PutAsync($"/api/studentapi/update/{tanulo.OMazonosito}", data);
            return RedirectToAction("Index");
        }
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
