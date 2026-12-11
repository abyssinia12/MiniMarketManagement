using System;
using System.Collections.Generic;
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
    public class SalesController : Controller
    {
        private readonly DBContext _context;

        public SalesController(DBContext context)
        {
            _context = context;
        }

        // GET: Sales
        public async Task<IActionResult> Index()
        {
            var sales = await _context.Sales
                .Include(s => s.Product)
                .Include(s => s.User)
                .Include(s => s.Location)
                .Include(s => s.SaleItemAllocations)
                .Where(s => s.IsDelete != true)
                .OrderByDescending(s => s.SaleDate)
                .ToListAsync();

            return View(sales);
        }

        // GET: Sales/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sale = await _context.Sales
                .Include(s => s.Product)
                .Include(s => s.User)
                .Include(s => s.Location)
                .Include(s => s.SaleItemAllocations)
                    .ThenInclude(a => a.Batch)
                .Include(s => s.SaleItemAllocations)
                    .ThenInclude(a => a.Location)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (sale == null)
            {
                return NotFound();
            }

            return View(sale);
        }

        // GET: Sales/Create
        public IActionResult Create()
        {
            LoadDropdowns();
            return View(new SaleCreateViewModel());
        }

        // POST: Sales/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SaleCreateViewModel model)
        {
            await ValidateSaleReferencesAsync(model.UserId, model.ProductId, model.LocationId, requireLocation: true);

            if (!ModelState.IsValid)
            {
                LoadDropdowns(model.LocationId, model.UserId, model.ProductId);
                return View(model);
            }

            await using var dbTransaction =
                await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);

            try
            {
                var subtotal = model.Quantity * model.UnitPrice;

                var sale = new Sale
                {
                    SaleId = "SALE-" + DateTime.Now.ToString("yyyyMMddHHmmssfff"),
                    UserId = model.UserId,
                    LocationId = model.LocationId,
                    ProductId = model.ProductId,
                    Quantity = model.Quantity,
                    UnitPrice = model.UnitPrice,
                    Subtotal = subtotal,
                    TotalAmount = subtotal,
                    PaymentMethod = model.PaymentMethod,
                    PaymentStatus = string.IsNullOrWhiteSpace(model.PaymentStatus) ? "Unpaid" : model.PaymentStatus,
                    SaleStatus = string.IsNullOrWhiteSpace(model.SaleStatus) ? "Completed" : model.SaleStatus,
                    SaleDate = DateTime.Now,
                    IsActive = true,
                    IsDelete = false
                };

                var (hasStock, available) = await CheckAvailableStockAsync(
                    model.LocationId, model.ProductId, model.Quantity);

                if (!hasStock)
                {
                    await dbTransaction.RollbackAsync();
                    ModelState.AddModelError(
                        string.Empty,
                        $"Insufficient stock at selected location. Available: {available:0.00}, Requested: {model.Quantity:0.00}.");
                    LoadDropdowns(model.LocationId, model.UserId, model.ProductId);
                    return View(model);
                }

                _context.Sales.Add(sale);
                await _context.SaveChangesAsync();

                await AllocateAndDeductStockAsync(sale.Id, model.LocationId, model.ProductId, model.Quantity);

                await _context.SaveChangesAsync();
                await dbTransaction.CommitAsync();

                TempData["SuccessMessage"] = $"Sale '{sale.SaleId}' created and stock updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                await dbTransaction.RollbackAsync();
                throw;
            }
        }

        // GET: Sales/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sale = await _context.Sales.FindAsync(id);
            if (sale == null)
            {
                return NotFound();
            }

            LoadDropdowns(sale.LocationId, sale.UserId, sale.ProductId);
            return View(sale);
        }

        // POST: Sales/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("Id,SaleId,UserId,LocationId,ProductId,Quantity,UnitPrice,Subtotal,TotalAmount,PaymentMethod,PaymentStatus,SaleStatus,SaleDate,IsActive,IsDelete")] Sale sale)
        {
            if (id != sale.Id)
            {
                return NotFound();
            }

            ModelState.Remove(nameof(Sale.SaleId));
            ModelState.Remove(nameof(Sale.Product));
            ModelState.Remove(nameof(Sale.User));
            ModelState.Remove(nameof(Sale.Location));

            if (sale.Quantity <= 0)
            {
                ModelState.AddModelError(nameof(Sale.Quantity), "Quantity must be greater than zero.");
            }

            if (sale.UnitPrice <= 0)
            {
                ModelState.AddModelError(nameof(Sale.UnitPrice), "Unit price must be greater than zero.");
            }

            await ValidateSaleReferencesAsync(sale.UserId, sale.ProductId, sale.LocationId, requireLocation: false);

            if (!ModelState.IsValid)
            {
                LoadDropdowns(sale.LocationId, sale.UserId, sale.ProductId);
                return View(sale);
            }

            await using var dbTransaction =
                await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);

            try
            {
                var existingSale = await _context.Sales
                    .Include(s => s.SaleItemAllocations)
                    .FirstOrDefaultAsync(s => s.Id == id);

                if (existingSale == null)
                {
                    await dbTransaction.RollbackAsync();
                    return NotFound();
                }

                bool allocationInputChanged =
                    existingSale.ProductId != sale.ProductId ||
                    existingSale.LocationId != sale.LocationId ||
                    existingSale.Quantity != sale.Quantity;

                bool needsAllocation =
                    existingSale.SaleItemAllocations.Any()
                        ? allocationInputChanged
                        : sale.LocationId.HasValue;

                if (needsAllocation)
                {
                    await RestoreSaleAllocationsAsync(existingSale);

                    if (sale.LocationId.HasValue)
                    {
                        var (hasStock, available) = await CheckAvailableStockAsync(
                            sale.LocationId.Value, sale.ProductId, sale.Quantity);

                        if (!hasStock)
                        {
                            await dbTransaction.RollbackAsync();
                            ModelState.AddModelError(
                                nameof(Sale.Quantity),
                                $"Insufficient stock at selected location. Available: {available:0.00}, Requested: {sale.Quantity:0.00}.");
                            LoadDropdowns(sale.LocationId, sale.UserId, sale.ProductId);
                            return View(sale);
                        }

                        await AllocateAndDeductStockAsync(
                            existingSale.Id, sale.LocationId.Value, sale.ProductId, sale.Quantity);
                    }
                }

                var subtotal = sale.Quantity * sale.UnitPrice;
                existingSale.UserId = sale.UserId;
                existingSale.LocationId = sale.LocationId;
                existingSale.ProductId = sale.ProductId;
                existingSale.Quantity = sale.Quantity;
                existingSale.UnitPrice = sale.UnitPrice;
                existingSale.Subtotal = subtotal;
                existingSale.TotalAmount = subtotal;
                existingSale.PaymentMethod = sale.PaymentMethod;
                existingSale.PaymentStatus = string.IsNullOrWhiteSpace(sale.PaymentStatus) ? "Unpaid" : sale.PaymentStatus;
                existingSale.SaleStatus = sale.SaleStatus;
                existingSale.SaleDate = sale.SaleDate ?? existingSale.SaleDate ?? DateTime.Now;
                existingSale.IsActive = sale.IsActive ?? true;
                existingSale.IsDelete = sale.IsDelete ?? false;

                await _context.SaveChangesAsync();
                await dbTransaction.CommitAsync();

                TempData["SuccessMessage"] = $"Sale '{existingSale.SaleId}' updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                await dbTransaction.RollbackAsync();
                throw;
            }
        }

        // GET: Sales/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sale = await _context.Sales
                .Include(s => s.Product)
                .Include(s => s.User)
                .Include(s => s.Location)
                .Include(s => s.SaleItemAllocations)
                    .ThenInclude(a => a.Batch)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (sale == null)
            {
                return NotFound();
            }

            return View(sale);
        }

        // POST: Sales/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await using var dbTransaction =
                await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);

            try
            {
                var sale = await _context.Sales
                    .Include(s => s.SaleItemAllocations)
                    .FirstOrDefaultAsync(s => s.Id == id);

                if (sale != null)
                {
                    await RestoreSaleAllocationsAsync(sale);
                    _context.Sales.Remove(sale);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = $"Sale '{sale.SaleId}' deleted and allocated stock restored.";
                }

                await dbTransaction.CommitAsync();
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                await dbTransaction.RollbackAsync();
                throw;
            }
        }

        // GET: Sales/GetAvailableStock
        [HttpGet]
        public async Task<IActionResult> GetAvailableStock(int productId, int locationId)
        {
            var available = await _context.InventoryStocks
                .Where(s =>
                    s.LocationId == locationId &&
                    s.Batch.ProductId == productId &&
                    s.IsActive && !s.IsDelete &&
                    s.Batch.IsActive && !s.Batch.IsDelete)
                .SumAsync(s => (decimal?)s.Quantity) ?? 0m;

            return Json(new { available });
        }

        private async Task ValidateSaleReferencesAsync(int userId, int productId, int? locationId, bool requireLocation)
        {
            var userExists = await _context.Users.AnyAsync(u =>
                u.Id == userId && u.IsActive && !u.IsDelete);
            if (!userExists)
            {
                ModelState.AddModelError(nameof(SaleCreateViewModel.UserId), "Please select a valid user.");
            }

            var productExists = await _context.Products.AnyAsync(p =>
                p.Id == productId && p.IsActive && !p.IsDelete);
            if (!productExists)
            {
                ModelState.AddModelError(nameof(SaleCreateViewModel.ProductId), "Please select a valid product.");
            }

            if (requireLocation || locationId.HasValue)
            {
                var locationExists = locationId.HasValue && await _context.StorageLocations.AnyAsync(l =>
                    l.Id == locationId.Value && l.IsActive && !l.IsDelete);
                if (!locationExists)
                {
                    ModelState.AddModelError(nameof(SaleCreateViewModel.LocationId), "Please select a valid storage location.");
                }
            }
        }

        private async Task<(bool HasStock, decimal Available)> CheckAvailableStockAsync(
            int locationId, int productId, decimal requestedQuantity)
        {
            var available = await _context.InventoryStocks
                .Where(s =>
                    s.LocationId == locationId &&
                    s.Batch.ProductId == productId &&
                    s.IsActive && !s.IsDelete &&
                    s.Batch.IsActive && !s.Batch.IsDelete &&
                    s.Quantity > 0)
                .SumAsync(s => (decimal?)s.Quantity) ?? 0m;

            return (available >= requestedQuantity, available);
        }

        private async Task AllocateAndDeductStockAsync(
            int saleId, int locationId, int productId, decimal requestedQuantity)
        {
            var stockBatches = await _context.InventoryStocks
                .Include(s => s.Batch)
                .Where(s =>
                    s.LocationId == locationId &&
                    s.Batch.ProductId == productId &&
                    s.IsActive && !s.IsDelete &&
                    s.Batch.IsActive && !s.Batch.IsDelete &&
                    s.Quantity > 0)
                .OrderBy(s => s.Batch.ExpireDate ?? DateOnly.MaxValue)
                .ThenBy(s => s.BatchId)
                .ToListAsync();

            var remaining = requestedQuantity;

            foreach (var stock in stockBatches)
            {
                if (remaining <= 0)
                    break;

                var take = Math.Min(remaining, stock.Quantity);
                stock.Quantity -= take;
                stock.Updatedat = DateTime.Now;

                _context.SaleItemAllocations.Add(new SaleItemAllocation
                {
                    SaleId = saleId,
                    BatchId = stock.BatchId,
                    LocationId = stock.LocationId,
                    Quantity = take,
                    IsActive = true,
                    IsDelete = false
                });

                remaining -= take;
            }
        }

        private async Task RestoreSaleAllocationsAsync(Sale sale)
        {
            if (!sale.SaleItemAllocations.Any())
                return;

            foreach (var allocation in sale.SaleItemAllocations)
            {
                var stock = await _context.InventoryStocks
                    .FirstOrDefaultAsync(s =>
                        s.BatchId == allocation.BatchId &&
                        s.LocationId == allocation.LocationId);

                if (stock != null)
                {
                    stock.Quantity += allocation.Quantity;
                    stock.IsActive = true;
                    stock.IsDelete = false;
                    stock.Updatedat = DateTime.Now;
                }
            }

            _context.SaleItemAllocations.RemoveRange(sale.SaleItemAllocations);
        }

        private void LoadDropdowns(int? locationId = null, int? userId = null, int? productId = null)
        {
            ViewData["ProductId"] = new SelectList(
                _context.Products.Where(p => p.IsActive && !p.IsDelete),
                "Id", "Name", productId);

            ViewData["UserId"] = new SelectList(
                _context.Users.Where(u => u.IsActive && !u.IsDelete),
                "Id", "Username", userId);

            ViewData["LocationId"] = new SelectList(
                _context.StorageLocations.Where(l => l.IsActive && !l.IsDelete),
                "Id", "Name", locationId);
        }
    }
}

