// Web Api
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace ZestAssessment
{
    [ApiController]
    [Route("api/[controller]")]
    
    public class ProductController : ControllerBase
    {
        // Just a simple list to act as our temporary database
        private static List<string> myItems = new List<string> { "Laptop", "Mouse" };

        // GET: api/product
        [HttpGet]
        public List<string> Get()
        {
            // Just returns the whole list of items
            return myItems;
        }

        // POST: api/product
        [HttpPost]
        public string Post([FromBody] string newItem)
        {
            // Check if the input is actually there
            if (!string.IsNullOrEmpty(newItem))
            {
                myItems.Add(newItem);
                return "Item added successfully!";
            }
            
            return "Error: Item name was empty.";
        }
    }
}