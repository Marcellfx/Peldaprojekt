using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Tanulokezelo_MVC_API.Models;

namespace Tanulokezelo_MVC_API.Controllers
{
    [Route("api/studentapi")]
    [ApiController]
    public class StudentApiController : ControllerBase
    {
        private static List<Student> tanulok = new List<Student> 
        {
            new Student{Id=1,OMazonosito=71610355,Nev="Teszt Elek",EletKor=20,Atlag=4.5},
            new Student{Id=2, OMazonosito=53762894, Nev="Teszt Mária", EletKor=19, Atlag=4.12},
            new Student{Id=3, OMazonosito=94657321, Nev="Teszt Péter", EletKor=21, Atlag=3.75},
            new Student{Id=4, OMazonosito=85462317, Nev="Teszt Katalin", EletKor=20, Atlag=4.56},
            new Student{Id=5, OMazonosito=62387915, Nev="Teszt Gábor", EletKor=24, Atlag=2.89},
            new Student{Id=6, OMazonosito=47863129, Nev="Teszt Anna", EletKor=23, Atlag=3.91},
            new Student{Id=7, OMazonosito=78163492, Nev="Teszt József", EletKor=26, Atlag=4.24},
            new Student{Id=8, OMazonosito=62938410, Nev="Teszt László", EletKor=22, Atlag=3.67},
            new Student{Id=9, OMazonosito=10458639, Nev="Teszt Béla", EletKor=27, Atlag=2.98},
            new Student{Id=10, OMazonosito=31856742, Nev="Teszt Zsófia", EletKor=21, Atlag=4.13},
            new Student{Id=11, OMazonosito=75438921, Nev="Teszt Tamás", EletKor=19, Atlag=3.59},
            new Student{Id=12, OMazonosito=97248356, Nev="Teszt Eszter", EletKor=23, Atlag=4.45},
            new Student{Id=13, OMazonosito=56472819, Nev="Teszt Imre", EletKor=25, Atlag=3.22},
            new Student{Id=14, OMazonosito=31896574, Nev="Teszt Ádám", EletKor=22, Atlag=3.81},
            new Student{Id=15, OMazonosito=63914850, Nev="Teszt Gergely", EletKor=28, Atlag=4.10},
            new Student{Id=16, OMazonosito=78564230, Nev="Teszt Orsolya", EletKor=24, Atlag=2.77},
            new Student{Id=17, OMazonosito=21547689, Nev="Teszt Márk", EletKor=26, Atlag=4.02},
            new Student{Id=18, OMazonosito= 87456102, Nev="Teszt Lili", EletKor=20, Atlag=3.67},
            new Student{Id=19, OMazonosito= 49267438, Nev="Teszt Viktória", EletKor=22, Atlag=4.35},
            new Student{Id=20, OMazonosito= 64239175, Nev="Teszt Zita", EletKor=21, Atlag=3.54},
            new Student{Id=21, OMazonosito=83572468, Nev="Teszt Zoltán", EletKor=22, Atlag=3.45}
        };  
        private static int nextId = 22;
        //GET - egész lista
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(TanuloListaConverter(tanulok));
            //return Ok(tanulok);
        }
        //GET- Id alapján visszadani egy tanulót
        [HttpGet("{om}")]
        public IActionResult GetByOm(int om)
        {
            var tanulo = tanulok.FirstOrDefault(x => x.OMazonosito == om);
            return tanulo == null ? NotFound() : Ok(new StudentDTO
            {
                OMazonosito = tanulo.OMazonosito,
                Nev = tanulo.Nev,
                EletKor = tanulo.EletKor,
                Atlag = tanulo.Atlag
            });
        }

        //szűrés
        [HttpGet("avg/{avg}")]
        public IActionResult AvgSort(double avg)
        {
            var keresettek = tanulok.FindAll(x => x.Atlag >= avg).ToList();
            return keresettek == null ? NotFound() : Ok(keresettek);
        }

        //POST - tanuló hozzáad
        [HttpPost("create")]
        public IActionResult AddStudent([FromBody] StudentDTO s)
        {
            //Id beállítása a nextID statikus változóval
            //Taj szam generálása (OM azonosító / életkor)
            if (s == null) return BadRequest();
            if (tanulok.Find(x => x.OMazonosito == s.OMazonosito) == null) return BadRequest();
            Student tanulo = new Student
            {
                Id= nextId++,
                OMazonosito=s.OMazonosito,
                Nev=s.Nev,
                Atlag=s.Atlag,
                EletKor=s.EletKor,
                TAJszam=s.OMazonosito/s.EletKor
            };           
            tanulok.Add(tanulo);
            return Ok(tanulo);
        }
        //PUT
        [HttpPut("update/{om}")]
        public IActionResult UpdateStudent(int om, [FromBody] StudentDTO modosított)
        {
            if (modosított == null) return BadRequest();
            var tanulo = tanulok.FirstOrDefault(x => x.OMazonosito == om);
            if (tanulo == null) return NotFound();

            tanulo.OMazonosito = modosított.OMazonosito;
            tanulo.EletKor = modosított.EletKor;
            tanulo.Atlag = modosított.Atlag;
            tanulo.Nev = modosított.Nev;
            tanulo.TAJszam = modosított.OMazonosito / modosított.EletKor;

            return Ok(tanulo);
        }

        //DELETE
        [HttpDelete("delete/{om}")]
        public IActionResult DeleteStudent(int om)
        {
            var tanulo = tanulok.FirstOrDefault(x =>  (x.OMazonosito == om));
            return tanulo == null ? NotFound() : Ok(tanulok.Remove(tanulo));
        }


        public List<StudentDTO> TanuloListaConverter(List<Student> lista) 
        {
            List<StudentDTO> tanuloDTOs= new List<StudentDTO>();
            foreach (var tanulo in lista)
            {
                StudentDTO tanuloDTO = new StudentDTO 
                {
                    OMazonosito = tanulo.OMazonosito,
                    Nev=tanulo.Nev,
                    EletKor=tanulo.EletKor,
                    Atlag=tanulo.Atlag
                };
                tanuloDTOs.Add(tanuloDTO);
            }
            return tanuloDTOs;
        }
    }
}
