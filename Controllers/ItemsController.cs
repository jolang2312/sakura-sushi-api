using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SushiAPI.Models;

namespace SushiAPI.Controllers
{
    [Route("api/controller")]
    [ApiController]
    public class ItemsController(SakuraSushiContext _context): Controller
    {
        [HttpGet]
        public IActionResult getItem(string ? search)
        {
            var getItems = _context.Categories.OrderBy(cat=>cat.Name)

                .Select(cat => new
                {
                    cat.Name,
                    cat.Description,
                    Items = cat
                .Items
                .Where(item => item.Name.Contains(search ?? ""
                ) || item.Description.Contains(search ?? ""))
                .Select(i => new
                {
                    i.Id,
                    i.Name,
                    i.Description,
                    i.Price,
                    i.Available
                }).ToList()
            }). Where(xx => xx.Items.Count >= 1).ToList();
            return Ok(getItems);
        }
    }
}
