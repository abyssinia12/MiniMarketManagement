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
//    public class InventoryTransactionsController : Controller
//    {
//        private readonly DBContext _context;

//        public InventoryTransactionsController(DBContext context)
//        {
//            _context = context;
//        }

//        // GET: InventoryTransactions
//        public async Task<IActionResult> Index()
//        {
//            var dBContext = _context.InventoryTransactions.Include(i => i.Batch).Include(i => i.Location).Include(i => i.User);
//            return View(await dBContext.ToListAsync());
//        }

//        // GET: InventoryTransactions/Details/5
//        public async Task<IActionResult> Details(int? id)
//        {
//            if (id == null)
//            {
//                return NotFound();
//            }

//            var inventoryTransaction = await _context.InventoryTransactions
//                .Include(i => i.Batch)
//                .Include(i => i.Location)
//                .Include(i => i.User)
//                .FirstOrDefaultAsync(m => m.Id == id);
//            if (inventoryTransaction == null)
//            {
//                return NotFound();
//            }

//            return View(inventoryTransaction);
//        }

//        // GET: InventoryTransactions/Create
//        public IActionResult Create()
//        {
//            ViewData["BatchId"] = new SelectList(_context.ProductBatches, "Id", "Id");
//            ViewData["LocationId"] = new SelectList(_context.StorageLocations, "Id", "Id");
//            ViewData["UserId"] = new SelectList(_context.Users, "Id", "Id");
//            return View();
//        }

//        // POST: InventoryTransactions/Create
//        // To protect from overposting attacks, enable the specific properties you want to bind to.
//        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Create([Bind("Id,BatchId,LocationId,UserId,TransactionType,QuantityIn,QuantityOut,ReferenceType,ReferenceId,TransactionDate,IsActive,IsDelete")] InventoryTransaction inventoryTransaction)
//        {
//            if (ModelState.IsValid)
//            {
//                _context.Add(inventoryTransaction);
//                await _context.SaveChangesAsync();
//                return RedirectToAction(nameof(Index));
//            }
//            ViewData["BatchId"] = new SelectList(_context.ProductBatches, "Id", "Id", inventoryTransaction.BatchId);
//            ViewData["LocationId"] = new SelectList(_context.StorageLocations, "Id", "Id", inventoryTransaction.LocationId);
//            ViewData["UserId"] = new SelectList(_context.Users, "Id", "Id", inventoryTransaction.UserId);
//            return View(inventoryTransaction);
//        }

//        // GET: InventoryTransactions/Edit/5
//        public async Task<IActionResult> Edit(int? id)
//        {
//            if (id == null)
//            {
//                return NotFound();
//            }

//            var inventoryTransaction = await _context.InventoryTransactions.FindAsync(id);
//            if (inventoryTransaction == null)
//            {
//                return NotFound();
//            }
//            ViewData["BatchId"] = new SelectList(_context.ProductBatches, "Id", "Id", inventoryTransaction.BatchId);
//            ViewData["LocationId"] = new SelectList(_context.StorageLocations, "Id", "Id", inventoryTransaction.LocationId);
//            ViewData["UserId"] = new SelectList(_context.Users, "Id", "Id", inventoryTransaction.UserId);
//            return View(inventoryTransaction);
//        }

//        // POST: InventoryTransactions/Edit/5
//        // To protect from overposting attacks, enable the specific properties you want to bind to.
//        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Edit(int id, [Bind("Id,BatchId,LocationId,UserId,TransactionType,QuantityIn,QuantityOut,ReferenceType,ReferenceId,TransactionDate,IsActive,IsDelete")] InventoryTransaction inventoryTransaction)
//        {
//            if (id != inventoryTransaction.Id)
//            {
//                return NotFound();
//            }

//            if (ModelState.IsValid)
//            {
//                try
//                {
//                    _context.Update(inventoryTransaction);
//                    await _context.SaveChangesAsync();
//                }
//                catch (DbUpdateConcurrencyException)
//                {
//                    if (!InventoryTransactionExists(inventoryTransaction.Id))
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
//            ViewData["BatchId"] = new SelectList(_context.ProductBatches, "Id", "Id", inventoryTransaction.BatchId);
//            ViewData["LocationId"] = new SelectList(_context.StorageLocations, "Id", "Id", inventoryTransaction.LocationId);
//            ViewData["UserId"] = new SelectList(_context.Users, "Id", "Id", inventoryTransaction.UserId);
//            return View(inventoryTransaction);
//        }

//        // GET: InventoryTransactions/Delete/5
//        public async Task<IActionResult> Delete(int? id)
//        {
//            if (id == null)
//            {
//                return NotFound();
//            }

//            var inventoryTransaction = await _context.InventoryTransactions
//                .Include(i => i.Batch)
//                .Include(i => i.Location)
//                .Include(i => i.User)
//                .FirstOrDefaultAsync(m => m.Id == id);
//            if (inventoryTransaction == null)
//            {
//                return NotFound();
//            }

//            return View(inventoryTransaction);
//        }

//        // POST: InventoryTransactions/Delete/5
//        [HttpPost, ActionName("Delete")]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> DeleteConfirmed(int id)
//        {
//            var inventoryTransaction = await _context.InventoryTransactions.FindAsync(id);
//            if (inventoryTransaction != null)
//            {
//                _context.InventoryTransactions.Remove(inventoryTransaction);
//            }

//            await _context.SaveChangesAsync();
//            return RedirectToAction(nameof(Index));
//        }

//        private bool InventoryTransactionExists(int id)
//        {
//            return _context.InventoryTransactions.Any(e => e.Id == id);
//        }
//    }
//}



using System;
using System.Linq;
using System.Threading.Tasks;
using System.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MiniMarket.Models;

namespace MiniMarket.Controllers
{
    public class InventoryTransactionsController : Controller
    {
        private readonly DBContext _context;

        public InventoryTransactionsController(DBContext context)
        {
            _context = context;
        }

        // GET: InventoryTransactions
        public async Task<IActionResult> Index()
        {
            var transactions = await _context.InventoryTransactions
                .Include(t => t.Batch)
                    .ThenInclude(b => b.Product)
                .Include(t => t.Batch)
                    .ThenInclude(b => b.Purchase)
                .Include(t => t.FromLocation)
                .Include(t => t.ToLocation)
                .Include(t => t.User)
                .Where(t => !t.IsDelete)
                .OrderByDescending(t => t.TransactionDate)
                .ToListAsync();

            return View(transactions);
        }

        // GET: InventoryTransactions/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var transaction = await _context.InventoryTransactions
                .Include(t => t.Batch)
                    .ThenInclude(b => b.Product)
                .Include(t => t.Batch)
                    .ThenInclude(b => b.Purchase)
                .Include(t => t.FromLocation)
                .Include(t => t.ToLocation)
                .Include(t => t.User)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (transaction == null)
                return NotFound();

            return View(transaction);
        }

        // GET: InventoryTransactions/Create
        public IActionResult Create()
        {
            LoadDropdowns();

            return View();
        }

        // POST: InventoryTransactions/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("BatchId,FromLocationId,ToLocationId,UserId,QuantityOut")]
            InventoryTransaction inventoryTransaction)
        {
            ModelState.Remove(nameof(InventoryTransaction.Batch));
            ModelState.Remove(nameof(InventoryTransaction.FromLocation));
            ModelState.Remove(nameof(InventoryTransaction.ToLocation));
            ModelState.Remove(nameof(InventoryTransaction.User));

            // Validate quantity
            if (inventoryTransaction.QuantityOut <= 0)
            {
                ModelState.AddModelError(
                    "QuantityOut",
                    "Transfer quantity must be greater than zero.");
            }

            // Validate source and destination
            if (inventoryTransaction.FromLocationId ==
                inventoryTransaction.ToLocationId)
            {
                ModelState.AddModelError(
                    "ToLocationId",
                    "Source and destination locations cannot be the same.");
            }

            // Check batch
            var batch = await _context.ProductBatches
                .FirstOrDefaultAsync(b =>
                    b.Id == inventoryTransaction.BatchId &&
                    b.IsActive &&
                    !b.IsDelete);

            if (batch == null)
            {
                ModelState.AddModelError(
                    "BatchId",
                    "Selected batch was not found.");
            }

            // Check source location
            var fromLocation = await _context.StorageLocations
                .FirstOrDefaultAsync(l =>
                    l.Id == inventoryTransaction.FromLocationId &&
                    l.IsActive &&
                    !l.IsDelete);

            if (fromLocation == null)
            {
                ModelState.AddModelError(
                    "FromLocationId",
                    "Please select a valid source location.");
            }

            // Check destination location
            var toLocation = await _context.StorageLocations
                .FirstOrDefaultAsync(l =>
                    l.Id == inventoryTransaction.ToLocationId &&
                    l.IsActive &&
                    !l.IsDelete);

            if (toLocation == null)
            {
                ModelState.AddModelError(
                    "ToLocationId",
                    "Please select a valid destination location.");
            }

            // Check user
            var userExists = await _context.Users
                .AnyAsync(u =>
                    u.Id == inventoryTransaction.UserId &&
                    u.IsActive &&
                    !u.IsDelete);

            if (!userExists)
            {
                ModelState.AddModelError(
                    "UserId",
                    "Please select a valid user.");
            }

            if (ModelState.IsValid)
            {
                // Start database transaction
                await using var dbTransaction =
                    await _context.Database.BeginTransactionAsync(
                        IsolationLevel.Serializable);

                try
                {
                    // Find stock in source location
                    var sourceStock = await _context.InventoryStocks
                        .FirstOrDefaultAsync(s =>
                            s.BatchId == inventoryTransaction.BatchId &&
                            s.LocationId == inventoryTransaction.FromLocationId &&
                            s.IsActive &&
                            !s.IsDelete);

                    if (sourceStock == null)
                    {
                        ModelState.AddModelError(
                            "FromLocationId",
                            "This batch does not exist in the source location.");

                        await dbTransaction.RollbackAsync();

                        LoadDropdowns(
                            inventoryTransaction.BatchId,
                            inventoryTransaction.FromLocationId,
                            inventoryTransaction.ToLocationId,
                            inventoryTransaction.UserId);

                        return View(inventoryTransaction);
                    }

                    // Check available quantity
                    if (sourceStock.Quantity <
                        inventoryTransaction.QuantityOut)
                    {
                        ModelState.AddModelError(
                            "QuantityOut",
                            $"Insufficient stock. Available quantity: {sourceStock.Quantity}.");

                        await dbTransaction.RollbackAsync();

                        LoadDropdowns(
                            inventoryTransaction.BatchId,
                            inventoryTransaction.FromLocationId,
                            inventoryTransaction.ToLocationId,
                            inventoryTransaction.UserId);

                        return View(inventoryTransaction);
                    }

                    // Find destination stock
                    var destinationStock = await _context.InventoryStocks
                        .FirstOrDefaultAsync(s =>
                            s.BatchId == inventoryTransaction.BatchId &&
                            s.LocationId == inventoryTransaction.ToLocationId);

                    // Deduct from source
                    sourceStock.Quantity -= inventoryTransaction.QuantityOut;
                    sourceStock.Updatedat = DateTime.Now;

                    // Add to destination
                    if (destinationStock != null)
                    {
                        destinationStock.Quantity +=
                            inventoryTransaction.QuantityOut;

                        destinationStock.IsActive = true;
                        destinationStock.IsDelete = false;
                        destinationStock.Updatedat = DateTime.Now;
                    }
                    else
                    {
                        destinationStock = new InventoryStock
                        {
                            BatchId = inventoryTransaction.BatchId,
                            LocationId = inventoryTransaction.ToLocationId,
                            Quantity = inventoryTransaction.QuantityOut,
                            Updatedat = DateTime.Now,
                            IsActive = true,
                            IsDelete = false
                        };

                        _context.InventoryStocks.Add(destinationStock);
                    }

                    // Register transaction history
                    inventoryTransaction.TransactionType = "Transfer";

                    inventoryTransaction.QuantityIn =
                        inventoryTransaction.QuantityOut;

                    inventoryTransaction.ReferenceType = "StockTransfer";

                    inventoryTransaction.TransactionDate = DateTime.Now;

                    inventoryTransaction.IsActive = true;
                    inventoryTransaction.IsDelete = false;

                    _context.InventoryTransactions.Add(inventoryTransaction);

                    // Save stock and transaction together
                    await _context.SaveChangesAsync();

                    await dbTransaction.CommitAsync();

                    TempData["SuccessMessage"] =
                        "Stock transferred successfully.";

                    return RedirectToAction(nameof(Index));
                }
                catch
                {
                    await dbTransaction.RollbackAsync();
                    throw;
                }
            }

            LoadDropdowns(
                inventoryTransaction.BatchId,
                inventoryTransaction.FromLocationId,
                inventoryTransaction.ToLocationId,
                inventoryTransaction.UserId);

            return View(inventoryTransaction);
        }

        // Load dropdowns
        private void LoadDropdowns(
            int? selectedBatchId = null,
            int? selectedFromLocationId = null,
            int? selectedToLocationId = null,
            int? selectedUserId = null)
        {
            var batches = _context.ProductBatches
                .Include(b => b.Product)
                .Where(b => b.IsActive && !b.IsDelete)
                .ToList()
                .Select(b => new SelectListItem
                {
                    Value = b.Id.ToString(),
                    Text = $"{b.BatchNumber} - {b.Product.Name}"
                });

            ViewData["BatchId"] = new SelectList(
                batches,
                "Value",
                "Text",
                selectedBatchId);

            ViewData["FromLocationId"] = new SelectList(
                _context.StorageLocations
                    .Where(l => l.IsActive && !l.IsDelete)
                    .ToList(),
                "Id",
                "Name",
                selectedFromLocationId);

            ViewData["ToLocationId"] = new SelectList(
                _context.StorageLocations
                    .Where(l => l.IsActive && !l.IsDelete)
                    .ToList(),
                "Id",
                "Name",
                selectedToLocationId);

            ViewData["UserId"] = new SelectList(
                _context.Users
                    .Where(u => u.IsActive && !u.IsDelete)
                    .ToList(),
                "Id",
                "Username",
                selectedUserId);
        }
    }
}
