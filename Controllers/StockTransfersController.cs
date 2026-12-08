
using System;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MiniMarket.Models;
using MiniMarket.ViewModels;

namespace MiniMarket.Controllers
{
    public class StockTransfersController : Controller
    {
        private readonly DBContext _context;

        public StockTransfersController(DBContext context)
        {
            _context = context;
        }

        // =========================================
        // INDEX
        // =========================================

        public async Task<IActionResult> Index()
        {
            var transfers = await _context.StockTransfers
                .Include(t => t.FromLocation)
                .Include(t => t.ToLocation)
                .Include(t => t.User)
                .Include(t => t.StockTransferItems)
                    .ThenInclude(i => i.Batch)
                        .ThenInclude(b => b.Product)
                .Where(t => t.IsDelete != true)
                .OrderByDescending(t => t.Date)
                .ToListAsync();

            return View(transfers);
        }

        // =========================================
        // DETAILS
        // =========================================

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var transfer = await _context.StockTransfers
                .Include(t => t.FromLocation)
                .Include(t => t.ToLocation)
                .Include(t => t.User)
                .Include(t => t.StockTransferItems)
                    .ThenInclude(i => i.Batch)
                        .ThenInclude(b => b.Product)
                .FirstOrDefaultAsync(t =>
                    t.Id == id && t.IsDelete != true);

            if (transfer == null)
                return NotFound();

            return View(transfer);
        }

        // =========================================
        // CREATE GET
        // =========================================

        public async Task<IActionResult> Create()
        {
            var model = new StockTransferViewModel();

            await LoadDropdowns(model);

            return View(model);
        }

        // =========================================
        // CREATE POST
        // =========================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            StockTransferViewModel model)
        {
            if (model.Items == null || !model.Items.Any())
            {
                ModelState.AddModelError(
                    "Items",
                    "Please add at least one product.");
            }

            // Validate source and destination
            if (model.FromLocationId.HasValue &&
                model.ToLocationId.HasValue &&
                model.FromLocationId == model.ToLocationId)
            {
                ModelState.AddModelError(
                    "ToLocationId",
                    "Source and destination locations cannot be the same.");
            }

            // Prevent duplicate batch entries
            if (model.Items != null)
            {
                var duplicateBatch = model.Items
                    .Where(i => i.BatchId.HasValue)
                    .GroupBy(i => i.BatchId)
                    .Any(g => g.Count() > 1);

                if (duplicateBatch)
                {
                    ModelState.AddModelError(
                        "Items",
                        "The same batch cannot be added more than once. " +
                        "Combine its quantity into one row.");
                }

                foreach (var item in model.Items)
                {
                    if (item.BatchId == null)
                    {
                        ModelState.AddModelError(
                            "Items",
                            "Please select a batch for every product.");
                    }

                    if (item.Quantity <= 0)
                    {
                        ModelState.AddModelError(
                            "Items",
                            "Every transfer quantity must be greater than zero.");
                    }
                }
            }

            // Validate locations
            var fromLocation = await _context.StorageLocations
                .FirstOrDefaultAsync(l =>
                    l.Id == model.FromLocationId &&
                    l.IsActive && !l.IsDelete);

            var toLocation = await _context.StorageLocations
                .FirstOrDefaultAsync(l =>
                    l.Id == model.ToLocationId &&
                    l.IsActive && !l.IsDelete);

            if (fromLocation == null)
            {
                ModelState.AddModelError(
                    "FromLocationId",
                    "Please select a valid source location.");
            }

            if (toLocation == null)
            {
                ModelState.AddModelError(
                    "ToLocationId",
                    "Please select a valid destination location.");
            }

            // Validate user
            var userExists = await _context.Users.AnyAsync(u =>
                u.Id == model.UserId &&
                u.IsActive && !u.IsDelete);

            if (!userExists)
            {
                ModelState.AddModelError(
                    "UserId",
                    "Please select a valid user.");
            }

            // Validate batches
            if (model.Items != null)
            {
                foreach (var item in model.Items)
                {
                    if (!item.BatchId.HasValue)
                        continue;

                    var batchExists = await _context.ProductBatches
                        .AnyAsync(b =>
                            b.Id == item.BatchId &&
                            b.IsActive && !b.IsDelete);

                    if (!batchExists)
                    {
                        ModelState.AddModelError(
                            "Items",
                            $"Batch ID {item.BatchId} is invalid.");
                    }
                }
            }

            if (!ModelState.IsValid)
            {
                if (model.Items == null || !model.Items.Any())
                {
                    model.Items = new System.Collections.Generic.List<StockTransferItemViewModel>
                    {
                        new StockTransferItemViewModel()
                    };
                }

                await LoadDropdowns(model);
                return View(model);
            }

            // Start database transaction
            await using var dbTransaction =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            try
            {
                // Collect and validate source stock before changing anything
                var stockRecords = new System.Collections.Generic
                    .List<InventoryStock>();

                foreach (var item in model.Items)
                {
                    var sourceStock = await _context.InventoryStocks
                        .FirstOrDefaultAsync(s =>
                            s.BatchId == item.BatchId &&
                            s.LocationId == model.FromLocationId &&
                            s.IsActive && !s.IsDelete);

                    if (sourceStock == null)
                    {
                        ModelState.AddModelError(
                            "Items",
                            $"Batch ID {item.BatchId} does not exist " +
                            "in the source location.");

                        await dbTransaction.RollbackAsync();
                        await LoadDropdowns(model);
                        return View(model);
                    }

                    if (sourceStock.Quantity < item.Quantity)
                    {
                        ModelState.AddModelError(
                            "Items",
                            $"Insufficient stock for batch {item.BatchId}. " +
                            $"Available: {sourceStock.Quantity}, " +
                            $"Requested: {item.Quantity}.");

                        await dbTransaction.RollbackAsync();
                        await LoadDropdowns(model);
                        return View(model);
                    }

                    stockRecords.Add(sourceStock);
                }

                // Create transfer header
                var transfer = new StockTransfer
                {
                    FromLocationId = model.FromLocationId.Value,
                    ToLocationId = model.ToLocationId.Value,
                    UserId = model.UserId.Value,
                    Date = DateTime.Now,
                    IsActive = true,
                    IsDelete = false
                };

                _context.StockTransfers.Add(transfer);

                // Save header to generate transfer ID
                await _context.SaveChangesAsync();

                // Process every transfer item
                for (int i = 0; i < model.Items.Count; i++)
                {
                    var item = model.Items[i];

                    var sourceStock = stockRecords[i];

                    // Deduct source stock
                    sourceStock.Quantity -= item.Quantity;
                    sourceStock.Updatedat = DateTime.Now;

                    // Find destination stock
                    var destinationStock =
                        await _context.InventoryStocks
                        .FirstOrDefaultAsync(s =>
                            s.BatchId == item.BatchId &&
                            s.LocationId == model.ToLocationId);

                    // Add destination stock
                    if (destinationStock != null)
                    {
                        destinationStock.Quantity += item.Quantity;
                        destinationStock.IsActive = true;
                        destinationStock.IsDelete = false;
                        destinationStock.Updatedat = DateTime.Now;
                    }
                    else
                    {
                        destinationStock = new InventoryStock
                        {
                            BatchId = item.BatchId.Value,
                            LocationId = model.ToLocationId.Value,
                            Quantity = item.Quantity,
                            Updatedat = DateTime.Now,
                            IsActive = true,
                            IsDelete = false
                        };

                        _context.InventoryStocks.Add(destinationStock);
                    }

                    // Create transfer item
                    var transferItem = new StockTransferItem
                    {
                        TransferId = transfer.Id,
                        BatchId = item.BatchId.Value,
                        Quantity = item.Quantity,
                        IsActive = true,
                        IsDelete = false
                    };

                    _context.StockTransferItems.Add(transferItem);

                    // Register inventory transaction history
                    var inventoryTransaction = new InventoryTransaction
                    {
                        BatchId = item.BatchId.Value,
                        FromLocationId = model.FromLocationId.Value,
                        ToLocationId = model.ToLocationId.Value,
                        UserId = model.UserId.Value,

                        TransactionType = "Transfer",
                        QuantityOut = item.Quantity,
                        QuantityIn = item.Quantity,

                        ReferenceType = "StockTransfer",
                        ReferenceId = transfer.Id,

                        TransactionDate = DateTime.Now,
                        IsActive = true,
                        IsDelete = false
                    };

                    _context.InventoryTransactions.Add(
                        inventoryTransaction);
                }

                // Save all stock changes and transaction history
                await _context.SaveChangesAsync();

                // Commit everything
                await dbTransaction.CommitAsync();

                TempData["SuccessMessage"] =
                    "Stock transfer completed successfully.";

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                await dbTransaction.RollbackAsync();
                throw;
            }
        }

        // =========================================
        // AVAILABLE STOCK
        // =========================================

        [HttpGet]
        public async Task<IActionResult> GetAvailableStock(
            int batchId, int locationId)
        {
            var stock = await _context.InventoryStocks
                .Where(s =>
                    s.BatchId == batchId &&
                    s.LocationId == locationId &&
                    s.IsActive && !s.IsDelete)
                .Select(s => (decimal?)s.Quantity)
                .FirstOrDefaultAsync();

            return Json(new
            {
                available = stock ?? 0
            });
        }

        // =========================================
        // LOAD DROPDOWNS
        // =========================================

        private async Task LoadDropdowns(
            StockTransferViewModel model)
        {
            var locations = await _context.StorageLocations
                .Where(l => l.IsActive && !l.IsDelete)
                .ToListAsync();

            var users = await _context.Users
                .Where(u => u.IsActive && !u.IsDelete)
                .ToListAsync();

            var batches = await _context.ProductBatches
                .Include(b => b.Product)
                .Where(b => b.IsActive && !b.IsDelete)
                .ToListAsync();

            ViewData["FromLocationId"] = new SelectList(
                locations,
                "Id",
                "Name",
                model.FromLocationId);

            ViewData["ToLocationId"] = new SelectList(
                locations,
                "Id",
                "Name",
                model.ToLocationId);

            ViewData["UserId"] = new SelectList(
                users,
                "Id",
                "Username",
                model.UserId);

            ViewData["BatchId"] = batches.Select(b =>
                new SelectListItem
                {
                    Value = b.Id.ToString(),
                    Text = $"{b.Product.Name} - {b.BatchNumber}"
                }).ToList();
        }
    }
}
