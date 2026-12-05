//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Mvc.Rendering;
//using Microsoft.EntityFrameworkCore;
//using MiniMarket.Models;

//namespace MiniMarket.Controllers
//{
//    public class InventoryStocksController : Controller
//    {
//        private readonly DBContext _context;

//        public InventoryStocksController(DBContext context)
//        {
//            _context = context;
//        }

//        // GET: InventoryStocks
//        public async Task<IActionResult> Index()
//        {
//            var dBContext = _context.InventoryStocks.Include(i => i.Batch).Include(i => i.Location);
//            return View(await dBContext.ToListAsync());
//        }

//        // GET: InventoryStocks/Details/5
//        public async Task<IActionResult> Details(int? id)
//        {
//            if (id == null)
//            {
//                return NotFound();
//            }

//            var inventoryStock = await _context.InventoryStocks
//                .Include(i => i.Batch)
//                .Include(i => i.Location)
//                .FirstOrDefaultAsync(m => m.BatchId == id);
//            if (inventoryStock == null)
//            {
//                return NotFound();
//            }

//            return View(inventoryStock);
//        }

//        // GET: InventoryStocks/Create
//        public IActionResult Create()
//        {
//            ViewData["ProductId"] = new SelectList(_context.Products, "Id", "Name");
//            ViewData["BatchId"] = new SelectList(_context.ProductBatches, "Id", "Name");
//            ViewData["LocationId"] = new SelectList(_context.StorageLocations, "Id", "Name");
//            return View();
//        }

//        // POST: InventoryStocks/Create
//        // To protect from overposting attacks, enable the specific properties you want to bind to.
//        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Create([Bind("ProductId,BatchId,LocationId,Quantity,Updatedat,IsActive,IsDelete")] InventoryStock inventoryStock)
//        {
//            if (ModelState.IsValid)
//            {
//                _context.Add(inventoryStock);
//                await _context.SaveChangesAsync();
//                return RedirectToAction(nameof(Index));
//            }
//            ViewData["ProductId"] = new SelectList(_context.Products, "Id", "Name", inventoryStock.ProductId);
//            ViewData["BatchId"] = new SelectList(_context.ProductBatches, "Id", "Name", inventoryStock.BatchId);
//            ViewData["LocationId"] = new SelectList(_context.StorageLocations, "Id", "Name", inventoryStock.LocationId);
//            return View(inventoryStock);
//        }

//        // GET: InventoryStocks/Edit/5
//        public async Task<IActionResult> Edit(int? id)
//        {
//            if (id == null)
//            {
//                return NotFound();
//            }

//            var inventoryStock = await _context.InventoryStocks.FindAsync(id);
//            if (inventoryStock == null)
//            {
//                return NotFound();
//            }
//            ViewData["ProductId"] = new SelectList(_context.Products, "Id", "Name", inventoryStock.ProductId);
//            ViewData["BatchId"] = new SelectList(_context.ProductBatches, "Id", "Name", inventoryStock.BatchId);
//            ViewData["LocationId"] = new SelectList(_context.StorageLocations, "Id", "Name", inventoryStock.LocationId);
//            return View(inventoryStock);
//        }

//        // POST: InventoryStocks/Edit/5
//        // To protect from overposting attacks, enable the specific properties you want to bind to.
//        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Edit(int id, [Bind("ProductId,BatchId,LocationId,Quantity,Updatedat,IsActive,IsDelete")] InventoryStock inventoryStock)
//        {
//            if (id != inventoryStock.BatchId)
//            {
//                return NotFound();
//            }

//            if (ModelState.IsValid)
//            {
//                try
//                {
//                    _context.Update(inventoryStock);
//                    await _context.SaveChangesAsync();
//                }
//                catch (DbUpdateConcurrencyException)
//                {
//                    if (!InventoryStockExists(inventoryStock.BatchId))
//                    {
//                        return NotFound();
//                    }
//                    else
//                    {
//                        throw;
//                    }
//                }
//                return RedirectToAction(nameof(Index));
//            }
//            ViewData["ProductId"] = new SelectList(_context.Products, "Id", "Name", inventoryStock.ProductId);
//            ViewData["BatchId"] = new SelectList(_context.ProductBatches, "Id", "Name", inventoryStock.BatchId);
//            ViewData["LocationId"] = new SelectList(_context.StorageLocations, "Id", "Name", inventoryStock.LocationId);
//            return View(inventoryStock);
//        }

//        // GET: InventoryStocks/Delete/5
//        public async Task<IActionResult> Delete(int? id)
//        {
//            if (id == null)
//            {
//                return NotFound();
//            }

//            var inventoryStock = await _context.InventoryStocks
//                .Include(i => i.Batch)
//                .Include(i => i.Location)
//                .FirstOrDefaultAsync(m => m.BatchId == id);
//            if (inventoryStock == null)
//            {
//                return NotFound();
//            }

//            return View(inventoryStock);
//        }

//        // POST: InventoryStocks/Delete/5
//        [HttpPost, ActionName("Delete")]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> DeleteConfirmed(int id)
//        {
//            var inventoryStock = await _context.InventoryStocks.FindAsync(id);
//            if (inventoryStock != null)
//            {
//                _context.InventoryStocks.Remove(inventoryStock);
//            }

//            await _context.SaveChangesAsync();
//            return RedirectToAction(nameof(Index));
//        }

//        private bool InventoryStockExists(int id)
//        {
//            return _context.InventoryStocks.Any(e => e.BatchId == id);
//        }
//    }
//}




using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MiniMarket.Models;

namespace MiniMarket.Controllers
{
    public class InventoryStocksController : Controller
    {
        private readonly DBContext _context;

        public InventoryStocksController(DBContext context)
        {
            _context = context;
        }

        // GET: InventoryStocks
        public async Task<IActionResult> Index()
        {
            var stocks = await _context.InventoryStocks
                .Include(s => s.Batch)
                    .ThenInclude(b => b.Product)
                .Include(s => s.Batch)
                    .ThenInclude(b => b.Purchase)
                .Include(s => s.Location)
                .Where(s => !s.IsDelete)
                .ToListAsync();

            return View(stocks);
        }

        // GET: InventoryStocks/Details
        public async Task<IActionResult> Details(int? batchId, int? locationId)
        {
            if (batchId == null || locationId == null)
                return NotFound();

            var stock = await _context.InventoryStocks
                .Include(s => s.Batch)
                    .ThenInclude(b => b.Product)
                .Include(s => s.Batch)
                    .ThenInclude(b => b.Purchase)
                .Include(s => s.Location)
                .FirstOrDefaultAsync(s =>
                    s.BatchId == batchId &&
                    s.LocationId == locationId);

            if (stock == null)
                return NotFound();

            return View(stock);
        }

        // GET: InventoryStocks/Create
        public IActionResult Create()
        {
            LoadDropdowns();

            return View();
        }

        // POST: InventoryStocks/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("BatchId,LocationId,Quantity")] InventoryStock inventoryStock)
        {
            ModelState.Remove(nameof(InventoryStock.Batch));
            ModelState.Remove(nameof(InventoryStock.Location));

            // Validate quantity
            if (inventoryStock.Quantity <= 0)
            {
                ModelState.AddModelError(
                    "Quantity",
                    "Quantity must be greater than zero.");
            }

            // Find selected batch
            var batch = await _context.ProductBatches
                .FirstOrDefaultAsync(b =>
                    b.Id == inventoryStock.BatchId &&
                    b.IsActive &&
                    !b.IsDelete);

            if (batch == null)
            {
                ModelState.AddModelError(
                    "BatchId",
                    "Please select a valid batch.");
            }

            // Validate storage location
            var location = await _context.StorageLocations
                .FirstOrDefaultAsync(l =>
                    l.Id == inventoryStock.LocationId &&
                    l.IsActive &&
                    !l.IsDelete);

            if (location == null)
            {
                ModelState.AddModelError(
                    "LocationId",
                    "Please select a valid storage location.");
            }

            if (batch != null)
            {
                // Check whether stock already exists
                var existingStock = await _context.InventoryStocks
                    .FirstOrDefaultAsync(s =>
                        s.BatchId == inventoryStock.BatchId &&
                        s.LocationId == inventoryStock.LocationId);

                if (existingStock != null && !existingStock.IsDelete)
                {
                    ModelState.AddModelError(
                        "LocationId",
                        "This batch is already registered in this location. Please edit the existing stock.");
                }

                // Calculate quantity already distributed
                var allocatedQuantity = await _context.InventoryStocks
                    .Where(s =>
                        s.BatchId == inventoryStock.BatchId &&
                        !s.IsDelete)
                    .SumAsync(s => (decimal?)s.Quantity) ?? 0;

                // Remaining quantity in batch
                var remainingQuantity =
                    batch.QuantityReceived - allocatedQuantity;

                if (inventoryStock.Quantity > remainingQuantity)
                {
                    ModelState.AddModelError(
                        "Quantity",
                        $"Only {remainingQuantity} units are available in this batch.");
                }
            }

            if (ModelState.IsValid)
            {
                inventoryStock.Updatedat = DateTime.Now;
                inventoryStock.IsActive = true;
                inventoryStock.IsDelete = false;

                _context.InventoryStocks.Add(inventoryStock);

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            LoadDropdowns(inventoryStock.BatchId, inventoryStock.LocationId);

            return View(inventoryStock);
        }

        // GET: InventoryStocks/Edit
        public async Task<IActionResult> Edit(int? batchId, int? locationId)
        {
            if (batchId == null || locationId == null)
                return NotFound();

            var stock = await _context.InventoryStocks
                .Include(s => s.Batch)
                    .ThenInclude(b => b.Product)
                .Include(s => s.Batch)
                    .ThenInclude(b => b.Purchase)
                .Include(s => s.Location)
                .FirstOrDefaultAsync(s =>
                    s.BatchId == batchId &&
                    s.LocationId == locationId);

            if (stock == null)
                return NotFound();

            return View(stock);
        }

        // POST: InventoryStocks/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int batchId,
            int locationId,
            decimal Quantity)
        {
            var stock = await _context.InventoryStocks
                .FirstOrDefaultAsync(s =>
                    s.BatchId == batchId &&
                    s.LocationId == locationId);

            if (stock == null)
                return NotFound();

            if (Quantity <= 0)
            {
                ModelState.AddModelError(
                    "Quantity",
                    "Quantity must be greater than zero.");
            }

            // Get received quantity
            var batch = await _context.ProductBatches
                .FindAsync(batchId);

            if (batch == null)
                return NotFound();

            // Calculate stock in other locations
            var otherLocationQuantity = await _context.InventoryStocks
                .Where(s =>
                    s.BatchId == batchId &&
                    s.LocationId != locationId &&
                    !s.IsDelete)
                .SumAsync(s => (decimal?)s.Quantity) ?? 0;

            var availableQuantity =
                batch.QuantityReceived - otherLocationQuantity;

            if (Quantity > availableQuantity)
            {
                ModelState.AddModelError(
                    "Quantity",
                    $"Maximum available quantity is {availableQuantity}.");
            }

            if (ModelState.IsValid)
            {
                stock.Quantity = Quantity;
                stock.Updatedat = DateTime.Now;

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            stock.Batch = batch;

            stock.Batch = await _context.ProductBatches
                .Include(b => b.Product)
                .Include(b => b.Purchase)
                .FirstAsync(b => b.Id == batchId);

            stock.Location = await _context.StorageLocations
                .FirstAsync(l => l.Id == locationId);

            return View(stock);
        }

        // GET: InventoryStocks/Delete
        public async Task<IActionResult> Delete(int? batchId, int? locationId)
        {
            if (batchId == null || locationId == null)
                return NotFound();

            var stock = await _context.InventoryStocks
                .Include(s => s.Batch)
                    .ThenInclude(b => b.Product)
                .Include(s => s.Batch)
                    .ThenInclude(b => b.Purchase)
                .Include(s => s.Location)
                .FirstOrDefaultAsync(s =>
                    s.BatchId == batchId &&
                    s.LocationId == locationId);

            if (stock == null)
                return NotFound();

            return View(stock);
        }

        // POST: InventoryStocks/Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(
            int batchId,
            int locationId)
        {
            var stock = await _context.InventoryStocks
                .FirstOrDefaultAsync(s =>
                    s.BatchId == batchId &&
                    s.LocationId == locationId);

            if (stock != null)
            {
                // Soft delete
                stock.IsDelete = true;
                stock.IsActive = false;

                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        // Load dropdowns
        private void LoadDropdowns(
            int? selectedBatchId = null,
            int? selectedLocationId = null)
        {
            var batches = _context.ProductBatches
                .Include(b => b.Product)
                .Where(b => b.IsActive && !b.IsDelete)
                .ToList()
                .Select(b => new SelectListItem
                {
                    Value = b.Id.ToString(),
                    Text = $"{b.BatchNumber} - {b.Product.Name}"
                })
                .ToList();

            ViewData["BatchId"] = new SelectList(
                batches,
                "Value",
                "Text",
                selectedBatchId);

            ViewData["LocationId"] = new SelectList(
                _context.StorageLocations
                    .Where(l => l.IsActive && !l.IsDelete)
                    .ToList(),
                "Id",
                "Name",
                selectedLocationId);
        }
    }
}
