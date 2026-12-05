using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SushiAPI.Models;
using System.Runtime.InteropServices.Marshalling;
using System.Security.Claims;
using System.Transactions;

namespace SushiAPI.Controllers
{
    [Route("api/controller")]
    [ApiController]
    public class TransactionController(SakuraSushiContext _context) : Controller
    {
        [HttpPost]
        [Authorize(Roles = "Waiter,Cashier")]
        public IActionResult genTransaction(string tableNumber)
        {
            var userid = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var parseId = Guid.TryParse(userid, out var resultId);
            var cekTable = _context.Tables.FirstOrDefault(f=>f.TableNumber == tableNumber);
            if (cekTable == null) return NotFound("table not found");

            var cekAny = _context.Transactions.Any(x=>x.ClosedAt == null && x.TableId ==cekTable.Id);

            if (cekAny) return BadRequest(new {message = "gagal"});

            var genGuid = Guid.NewGuid().ToString().Substring(2, 4).ToUpper();
            var newTransaction = new Models.Transaction
            {
                Id = Guid.NewGuid(),
                TableId = cekTable.Id,
                //CashierId = resultId,
                UniqueCode = genGuid,
                OpenedAt = DateTime.UtcNow,
                TotalAmount = 0,



            };
            _context.Transactions.Add(newTransaction);
            _context.SaveChanges();
            return Ok(genGuid);

        }
        [HttpGet("{uniqueCode}/Cart")]
        public IActionResult GetCart(string uniqueCode)
        {
            var isUnicodeValid = _context.Transactions.FirstOrDefault(x => x.UniqueCode == uniqueCode);

            if (isUnicodeValid == null) return NotFound("Transaction not found");

            var data = _context.CartItems.Where(x => x.TransactionId == isUnicodeValid.Id)
                .Select(x => new
                {
                    Quantity = x.Quantity,
                    totalPrice = x.TotalPrice,
                    addedAt = x.AddedAt,
                    item = new
                    {
                        id = x.Item.Id,
                        name = x.Item.Name,
                        description = x.Item.Description,
                        price = x.Price,
                        avaliable = x.Item.Available,
                    }
                })
                .ToList();

            return Ok(data);
        }

        [HttpPost("{uniqueCode}/Cart")]
        public IActionResult PostCart(string uniqueCode, cartDto addClassDTO)
        {
            var isUnicodeValid = _context.Transactions.FirstOrDefault(x => x.UniqueCode == uniqueCode);
            var getTransId = isUnicodeValid.Id;
            var parsingItemID = Guid.TryParse(addClassDTO.itemId, out var resultParsing);
            var isItemValid = _context.Items.FirstOrDefault(x => x.Id == resultParsing);

            if (isItemValid == null) return NotFound("Item not found");

            if (addClassDTO.Quantity < 1) return UnprocessableEntity("Quantity must at least 1");

            if (isUnicodeValid == null) return NotFound("Transaction not found");

            

            var totalPrice = isItemValid.Price * addClassDTO.Quantity;

            var newCartItem = new CartItem
            {
                Id = Guid.NewGuid(),
                TransactionId = getTransId,
                ItemId = resultParsing,
                Quantity = addClassDTO.Quantity,
                Price = isItemValid.Price,
                TotalPrice = totalPrice,
                AddedAt = DateTime.UtcNow
            };

            _context.Add(newCartItem);
            _context.SaveChanges();

           
            return Ok(new
            {
                Quantity = addClassDTO.Quantity,
                totalPrice = totalPrice,
                addedAt = DateTime.UtcNow,
                item = new
                {
                    id = isItemValid.Id,
                    name = isItemValid.Name,
                    description = isItemValid.Description,
                    price = isItemValid.Price,
                    avaliable = isItemValid.Available,
                }
            });
        }
        [HttpDelete("{uniqueCode}/Cart/{itemId}")]
        public IActionResult DeleteCart(string uniqueCode, string itemId)
        {
            var unicode = _context.Transactions.FirstOrDefault(x => x.UniqueCode == uniqueCode)?.Id;
            var parsing = Guid.Parse(itemId);
            var data = _context.CartItems.FirstOrDefault(x => x.TransactionId == unicode && x.ItemId == parsing);

            _context.CartItems.Remove(data);
            _context.SaveChanges();
            return Ok("wokeh masuk bosku");
        }


    }
    }
    public class cartDto
    {
    

        public string itemId {  get; set; }

        public  int Quantity {  get; set; }
    }


