using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace CURDOPERATIONSLEARNINGS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ValuesController : ControllerBase
    {

        // @PathVariable kind of 
        // GET api/<ValuesController>/5


        //[HttpGet("{id:int}")] // act as a validator ( so int values are only allowed )
        //public async Task<string> Get(int id)
        //{
        //    return "value";
        //}

        //[HttpGet("{id}")] // name wise map && it's data type
        //public async Task<string> Get(int id)
        //{
        //    return "value";
        //}

        //[HttpGet("{id}")] // by default act as a query
        //public async Task<int> Get([FromRoute] int id)
        //{
        //    return id;
        //    //return "value";
        //}

        // INvalid for Route ( it wont take the path )

        //[HttpGet] // by default act as a query

        //public async Task<int> Get([FromRoute] int id)
        //{
        //    return id;
        //    //return "value";
        //}

        //[HttpGet] // by default act as a query
        //public async Task<string> Get(int id)
        //{
        //    return "just like @RequestParam in java";
        //}

        //[HttpGet] //used at filterings , it may or may not consists ( unified search )
        //public async Task<string> GetQp([FromQuery] int? id, [FromQuery] int? age)
        //{
        //   if(id != null && age != null)
        //    {
        //        return "just like @RequestParam in java";
        //    }
        //    else if(id is null)
        //    {
        //        return "Id id null ";
        //    }
        //    else if(age is null)
        //    {
        //        return "Age is null";
        //    }
        //    return "";

        //}

        //[HttpGet]
        //public async Task<string> getHeader([FromHeader] int id)
        //{
        //    return $"header with id - {id}";
        //}

        // POST api/<ValuesController>
        //[HttpPost]
        //public async Task<string>  Post([FromBody] string value)
        //{
        //    return value;
        //}

        //[HttpPost]
        //public async Task<string> Post([FromForm] FormFile image)
        //{
        //    return "";
        //}

        // PUT api/<ValuesController>/5
        [HttpPut("{id}")]
        public async Task Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<ValuesController>/5
        [HttpDelete("{id}")]
        
        public async Task Delete(int id)
        {
        }
    }
}
