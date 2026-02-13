using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace RandonQuoteApi1.Models
{
    [Route("api/[controller]")]
    [ApiController]
    public class QuoteDtos : ControllerBase
    {
        // GET: api/<QuoteDtos>
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET api/<QuoteDtos>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<QuoteDtos>
        [HttpPost]
        public void Post([FromBody] string value)
        {
        }

        // PUT api/<QuoteDtos>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<QuoteDtos>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
