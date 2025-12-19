using First_WebApi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace First_WebApi.Controllers
{
    [Route("api/[controller]")]//Classic Routing
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        //List<string> greetings = new List<string>() 
        //{
        //    "Hello", 
        //    "Welcome",
        //    "Good Morining",
        //    "Good Afternoon",
        //    "Good day" 
        //};

    static List<Emp> emplist = new List<Emp>() {

        new Emp{Empid=1,Empname="Akshat",City="Banglaore"},
        new Emp{Empid=2,Empname="Rishi",City="Mumbai" },
        new Emp{Empid=3,Empname="Aman",City="Pune"},
        new Emp{Empid=4,Empname="Anant",City="Chennai" },
        new Emp{Empid=5,Empname="Ria",City="Pune" },

        };

        [HttpPost]
        public IActionResult PostEmp(Emp empobj)
        { 
        emplist.Add(empobj);
            return Ok(empobj);  
        }



        [HttpPut]
        public IActionResult Put(Emp updatedEmp)
        {
           var find = emplist.Where(e => e.Empid == updatedEmp.Empid).SingleOrDefault();
            if (find!=null)
            {
                find.Empname= updatedEmp.Empname;   
                find.City= updatedEmp.City;
                return Ok();
            }
            return NotFound();
        }
        [HttpDelete]
        public IActionResult Delete(int id)
        {
            var find = emplist.Where(e => e.Empid == id).SingleOrDefault();
            if (find!=null)
            {
                emplist.Remove(find);
                return Ok();    
            }
            else
            {
                return NotFound();
            }


        }

        //api/Employees
        //[HttpGet]
        [HttpGet(Name = "GetAll")]
        public List<Emp> Get()
        {
            return emplist;
        }

        [HttpGet("bycity")]
        public List<Emp> GetByCity()
        {
            return emplist.Where(e => e.City == "Pune").ToList();
        
        }

        [HttpGet("FindByCity/{city}")]
        public List<Emp> GetEmpbyCity(string city)
        {
            return emplist.Where(e => e.City == city).ToList();

        }
 
        //[HttpGet("{id}")]
        [HttpGet("FindByID/{id}")]
        public Emp Get(int id)
        {
            var foundRecord = emplist.Where(i => i.Empid == id).SingleOrDefault();
            return foundRecord;
        
        }
    }
}
