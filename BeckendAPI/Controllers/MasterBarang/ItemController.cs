/* =========================================================================
 * MODULE   : ItemController.cs
 * DESKRIPSI: Controller Manajemen Katalog Barang Master, Multi-Satuan & Barcode (snake_case).
 * ========================================================================= */
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using BeckendAPI.Data;
using BeckendAPI.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shared.Common;
using Shared.DTOs.MasterBarang;

namespace BeckendAPI.Controllers.MasterBarang
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ItemController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ItemController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/item
        // Mengambil daftar katalog barang terpaginasi dengan filter pencarian
        [HttpGet]
        public async Task<IActionResult> GetItems([FromQuery] string search, [FromQuery] long? categoryId, [FromQuery] int page = 1, [FromQuery] int pageSize = 100)
        {
            try
            {
                var query = _context.Items
                    .Where(i => i.IsActive)
                    .Include(i => i.Category)
                    .Include(i => i.SubCategory)
                    .Include(i => i.ItemUnits)
                        .ThenInclude(u => u.Unit)
                    .Include(i => i.ItemUnits)
                        .ThenInclude(u => u.Barcodes)
                    .AsQueryable();

                if (!string.IsNullOrWhiteSpace(search))
                {
                    var s = search.Trim().ToLower();
                    query = query.Where(i => i.Code.ToLower().Contains(s) ||
                                             i.Name.ToLower().Contains(s) ||
                                             (i.AliasName1 != null && i.AliasName1.ToLower().Contains(s)) ||
                                             i.ItemUnits.Any(u => u.Barcodes.Any(b => b.Barcode.ToLower().Contains(s))));
                }

                if (categoryId.HasValue && categoryId.Value > 0)
                {
                    query = query.Where(i => i.CategoryId == categoryId.Value);
                }

                var totalCount = await query.CountAsync();
                var itemsRaw = await query
                    .OrderByDescending(i => i.Id)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                var unitsDict = await _context.Units.ToDictionaryAsync(u => u.Id, u => u.Name);

                var items = itemsRaw.Select(i =>
                {
                    var baseUnit = i.ItemUnits.FirstOrDefault(u => u.IsBaseUnit) ?? i.ItemUnits.FirstOrDefault();
                    string baseUnitName = null;
                    if (baseUnit != null)
                    {
                        if (baseUnit.Unit != null && !string.IsNullOrWhiteSpace(baseUnit.Unit.Name)) baseUnitName = baseUnit.Unit.Name;
                        else if (unitsDict.TryGetValue(baseUnit.UnitId, out var uName)) baseUnitName = uName;
                    }

                    return new ItemDto
                    {
                        Id = i.Id,
                        Code = i.Code,
                        Name = i.Name,
                        AliasName1 = i.AliasName1,
                        AliasName2 = i.AliasName2,
                        CategoryId = i.CategoryId,
                        CategoryName = i.Category != null ? i.Category.Name : null,
                        SubCategoryId = i.SubCategoryId,
                        SubCategoryName = i.SubCategory != null ? i.SubCategory.Name : null,
                        BaseUnitId = baseUnit != null ? baseUnit.UnitId : (long?)null,
                        BaseUnitName = baseUnitName,
                        MinStock = baseUnit != null ? baseUnit.MinStock : (decimal?)null,
                        MaxStock = baseUnit != null ? baseUnit.MaxStock : (decimal?)null,
                        RackLocation = i.RackLocation,
                        Size = i.Size,
                        Color = i.Color,
                        Status = i.Status.ToString().ToUpper(),
                        IsActive = i.IsActive,
                        CreatedAt = i.CreatedAt,
                        UpdatedAt = i.UpdatedAt,
                        ItemUnits = i.ItemUnits.Select(u => new ItemUnitDto
                        {
                            Id = u.Id,
                            ItemId = u.ItemId,
                            UnitId = u.UnitId,
                            UnitName = u.Unit != null ? u.Unit.Name : (unitsDict.TryGetValue(u.UnitId, out var un) ? un : "PCS"),
                            ConversionValue = u.ConversionValue,
                            IsBaseUnit = u.IsBaseUnit,
                            MinStock = u.MinStock,
                            MaxStock = u.MaxStock,
                            Barcodes = u.Barcodes.Select(b => new ItemUnitBarcodeDto
                            {
                                Id = b.Id,
                                ItemUnitId = b.ItemUnitId,
                                Barcode = b.Barcode,
                                IsMain = b.IsMain
                            }).ToList()
                        }).ToList()
                    };
                }).ToList();

                var result = new PagedResult<ItemDto>
                {
                    Items = items,
                    TotalCount = totalCount,
                    PageNumber = page,
                    PageSize = pageSize
                };

                return Ok(ApiResponse<PagedResult<ItemDto>>.Ok(result));
            }
            catch (Exception ex)
            {
                var msg = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                return BadRequest(ApiResponse<object>.Fail("Gagal mengambil data barang: " + msg));
            }
        }

        // GET: api/item/{id}
        // Mengambil detail barang katalog spesifik berdasarkan ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetItemById(long id)
        {
            try
            {
                var item = await _context.Items
                    .Include(i => i.Category)
                    .Include(i => i.SubCategory)
                    .Include(i => i.ItemUnits)
                        .ThenInclude(u => u.Unit)
                    .Include(i => i.ItemUnits)
                        .ThenInclude(u => u.Barcodes)
                    .FirstOrDefaultAsync(i => i.Id == id && i.IsActive);

                if (item == null)
                {
                    return NotFound(ApiResponse<object>.Fail("Barang tidak ditemukan."));
                }

                var unitsDict = await _context.Units.ToDictionaryAsync(u => u.Id, u => u.Name);

                var baseUnit = item.ItemUnits.FirstOrDefault(u => u.IsBaseUnit) ?? item.ItemUnits.FirstOrDefault();
                string baseUnitName = null;
                if (baseUnit != null)
                {
                    if (baseUnit.Unit != null && !string.IsNullOrWhiteSpace(baseUnit.Unit.Name)) baseUnitName = baseUnit.Unit.Name;
                    else if (unitsDict.TryGetValue(baseUnit.UnitId, out var uName)) baseUnitName = uName;
                }

                var dto = new ItemDto
                {
                    Id = item.Id,
                    Code = item.Code,
                    Name = item.Name,
                    AliasName1 = item.AliasName1,
                    AliasName2 = item.AliasName2,
                    CategoryId = item.CategoryId,
                    CategoryName = item.Category?.Name,
                    SubCategoryId = item.SubCategoryId,
                    SubCategoryName = item.SubCategory?.Name,
                    BaseUnitId = baseUnit != null ? baseUnit.UnitId : (long?)null,
                    BaseUnitName = baseUnitName,
                    MinStock = baseUnit != null ? baseUnit.MinStock : (decimal?)null,
                    MaxStock = baseUnit != null ? baseUnit.MaxStock : (decimal?)null,
                    RackLocation = item.RackLocation,
                    Size = item.Size,
                    Color = item.Color,
                    Status = item.Status.ToString().ToUpper(),
                    IsActive = item.IsActive,
                    CreatedAt = item.CreatedAt,
                    UpdatedAt = item.UpdatedAt,
                    ItemUnits = item.ItemUnits.Select(u => new ItemUnitDto
                    {
                        Id = u.Id,
                        ItemId = u.ItemId,
                        UnitId = u.UnitId,
                        UnitName = u.Unit?.Name ?? (unitsDict.TryGetValue(u.UnitId, out var un) ? un : "PCS"),
                        ConversionValue = u.ConversionValue,
                        IsBaseUnit = u.IsBaseUnit,
                        MinStock = u.MinStock,
                        MaxStock = u.MaxStock,
                        Barcodes = u.Barcodes.Select(b => new ItemUnitBarcodeDto
                        {
                            Id = b.Id,
                            ItemUnitId = b.ItemUnitId,
                            Barcode = b.Barcode,
                            IsMain = b.IsMain
                        }).ToList()
                    }).ToList()
                };

                return Ok(ApiResponse<ItemDto>.Ok(dto));
            }
            catch (Exception ex)
            {
                var msg = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                return BadRequest(ApiResponse<object>.Fail("Gagal mengambil detail barang: " + msg));
            }
        }

        // POST: api/item
        // Menambahkan barang katalog produk baru
        [HttpPost]
        public async Task<IActionResult> CreateItem([FromBody] CreateItemDto dto)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dto?.Name))
                {
                    return BadRequest(ApiResponse<object>.Fail("Nama barang wajib diisi."));
                }

                var code = dto.Code;
                if (string.IsNullOrWhiteSpace(code))
                {
                    var count = await _context.Items.CountAsync() + 1;
                    code = $"BRG-{count:D5}";
                }

                var existingCode = await _context.Items.AnyAsync(i => i.Code.ToLower() == code.Trim().ToLower());
                if (existingCode)
                {
                    return BadRequest(ApiResponse<object>.Fail($"Kode barang '{code}' sudah digunakan."));
                }

                var item = new Item
                {
                    Code = code.Trim(),
                    Name = dto.Name.Trim(),
                    AliasName1 = dto.AliasName1,
                    AliasName2 = dto.AliasName2,
                    CategoryId = dto.CategoryId > 0 ? dto.CategoryId : (long?)null,
                    SubCategoryId = dto.SubCategoryId > 0 ? dto.SubCategoryId : (long?)null,
                    RackLocation = dto.RackLocation,
                    Size = dto.Size,
                    Color = dto.Color,
                    IsActive = true,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                };

                _context.Items.Add(item);
                await _context.SaveChangesAsync();

                var unitList = dto.Units ?? dto.ItemUnits ?? new List<CreateItemUnitDto>();

                if (unitList.Count == 0 && dto.BaseUnitId.HasValue && dto.BaseUnitId.Value > 0)
                {
                    unitList.Add(new CreateItemUnitDto
                    {
                        UnitId = dto.BaseUnitId.Value,
                        ConversionValue = 1.0m,
                        IsBaseUnit = true,
                        MinStock = dto.MinStock ?? 0,
                        MaxStock = dto.MaxStock ?? 0
                    });
                }

                foreach (var u in unitList)
                {
                    if (u.UnitId <= 0) continue;

                    var convVal = u.ConversionValue > 0 ? u.ConversionValue : (u.ConversionFactor > 0 ? u.ConversionFactor : 1.0m);
                    var isBase = u.IsBaseUnit || unitList.Count == 1;

                    var itemUnit = new ItemUnit
                    {
                        ItemId = item.Id,
                        UnitId = u.UnitId,
                        ConversionValue = convVal,
                        IsBaseUnit = isBase,
                        MinStock = (int)(u.MinStock > 0 ? u.MinStock : (isBase ? (dto.MinStock ?? 0) : 0)),
                        MaxStock = (int)(u.MaxStock > 0 ? u.MaxStock : (isBase ? (dto.MaxStock ?? 0) : 0)),
                        CreatedAt = DateTime.Now,
                        UpdatedAt = DateTime.Now
                    };

                    _context.ItemUnits.Add(itemUnit);
                    await _context.SaveChangesAsync();

                    var barcodeList = new List<string>();
                    if (!string.IsNullOrWhiteSpace(u.Barcode)) barcodeList.Add(u.Barcode.Trim());
                    if (u.RawBarcodes != null)
                    {
                        foreach (var rawB in u.RawBarcodes)
                        {
                            if (rawB == null) continue;
                            if (rawB is JsonElement je)
                            {
                                if (je.ValueKind == JsonValueKind.Object && (je.TryGetProperty("barcode", out var bcProp) || je.TryGetProperty("Barcode", out bcProp)))
                                {
                                    var s = bcProp.GetString();
                                    if (!string.IsNullOrWhiteSpace(s)) barcodeList.Add(s.Trim());
                                }
                                else if (je.ValueKind == JsonValueKind.String)
                                {
                                    var s = je.GetString();
                                    if (!string.IsNullOrWhiteSpace(s)) barcodeList.Add(s.Trim());
                                }
                            }
                            else if (rawB is string strB && !string.IsNullOrWhiteSpace(strB))
                            {
                                barcodeList.Add(strB.Trim());
                            }
                        }
                    }

                    bool isFirst = true;
                    foreach (var b in barcodeList.Distinct())
                    {
                        _context.ItemUnitBarcodes.Add(new ItemUnitBarcode
                        {
                            ItemUnitId = itemUnit.Id,
                            Barcode = b,
                            IsMain = isFirst
                        });
                        isFirst = false;
                    }

                    if (u.Prices != null && u.Prices.Count > 0)
                    {
                        foreach (var p in u.Prices)
                        {
                            if (p.PriceLevelId <= 0) continue;
                            _context.ItemPrices.Add(new ItemPrice
                            {
                                ItemUnitId = itemUnit.Id,
                                PriceLevelId = p.PriceLevelId,
                                MinQty = p.MinQty > 0 ? p.MinQty : 1.0m,
                                PurchasePrice = p.PurchasePrice,
                                SellingPrice = p.SellingPrice,
                                IsActive = true,
                                UpdatedAt = DateTime.Now
                            });
                        }
                    }

                    await _context.SaveChangesAsync();
                }

                var createdBaseUnit = await _context.ItemUnits.Include(u => u.Unit).FirstOrDefaultAsync(u => u.ItemId == item.Id && u.IsBaseUnit);

                var responseDto = new ItemDto
                {
                    Id = item.Id,
                    Code = item.Code,
                    Name = item.Name,
                    CategoryId = item.CategoryId,
                    BaseUnitId = createdBaseUnit?.UnitId,
                    BaseUnitName = createdBaseUnit?.Unit?.Name,
                    MinStock = createdBaseUnit?.MinStock,
                    MaxStock = createdBaseUnit?.MaxStock,
                    IsActive = item.IsActive
                };

                return Ok(ApiResponse<ItemDto>.Ok(responseDto, "Barang berhasil ditambahkan."));
            }
            catch (Exception ex)
            {
                var msg = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                return BadRequest(ApiResponse<object>.Fail("Gagal menyimpan barang: " + msg));
            }
        }

        // PUT: api/item/{id}
        // Memperbarui data barang katalog produk
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateItem(long id, [FromBody] UpdateItemDto dto)
        {
            try
            {
                var item = await _context.Items.FindAsync(id);
                if (item == null) return NotFound(ApiResponse<object>.Fail("Barang tidak ditemukan."));

                if (!string.IsNullOrWhiteSpace(dto.Code)) item.Code = dto.Code.Trim();
                if (!string.IsNullOrWhiteSpace(dto.Name)) item.Name = dto.Name.Trim();
                if (dto.AliasName1 != null) item.AliasName1 = dto.AliasName1;
                if (dto.AliasName2 != null) item.AliasName2 = dto.AliasName2;
                if (dto.CategoryId.HasValue) item.CategoryId = dto.CategoryId > 0 ? dto.CategoryId : (long?)null;
                if (dto.SubCategoryId.HasValue) item.SubCategoryId = dto.SubCategoryId > 0 ? dto.SubCategoryId : (long?)null;
                if (dto.RackLocation != null) item.RackLocation = dto.RackLocation;
                if (dto.Size != null) item.Size = dto.Size;
                if (dto.Color != null) item.Color = dto.Color;
                item.UpdatedAt = DateTime.Now;

                await _context.SaveChangesAsync();

                var unitList = dto.Units ?? dto.ItemUnits ?? new List<CreateItemUnitDto>();

                if (unitList.Count == 0 && dto.BaseUnitId.HasValue && dto.BaseUnitId.Value > 0)
                {
                    unitList.Add(new CreateItemUnitDto
                    {
                        UnitId = dto.BaseUnitId.Value,
                        ConversionValue = 1.0m,
                        IsBaseUnit = true,
                        MinStock = dto.MinStock ?? 0,
                        MaxStock = dto.MaxStock ?? 0
                    });
                }

                if (unitList.Count > 0)
                {
                    var existingUnits = await _context.ItemUnits
                        .Where(u => u.ItemId == item.Id)
                        .ToListAsync();

                    foreach (var oldUnit in existingUnits)
                    {
                        var oldBarcodes = await _context.ItemUnitBarcodes.Where(b => b.ItemUnitId == oldUnit.Id).ToListAsync();
                        var oldPrices = await _context.ItemPrices.Where(p => p.ItemUnitId == oldUnit.Id).ToListAsync();

                        _context.ItemUnitBarcodes.RemoveRange(oldBarcodes);
                        _context.ItemPrices.RemoveRange(oldPrices);
                    }
                    _context.ItemUnits.RemoveRange(existingUnits);
                    await _context.SaveChangesAsync();

                    foreach (var u in unitList)
                    {
                        if (u.UnitId <= 0) continue;

                        var convVal = u.ConversionValue > 0 ? u.ConversionValue : (u.ConversionFactor > 0 ? u.ConversionFactor : 1.0m);
                        var isBase = u.IsBaseUnit || unitList.Count == 1;

                        var itemUnit = new ItemUnit
                        {
                            ItemId = item.Id,
                            UnitId = u.UnitId,
                            ConversionValue = convVal,
                            IsBaseUnit = isBase,
                            MinStock = (int)(u.MinStock > 0 ? u.MinStock : (isBase ? (dto.MinStock ?? 0) : 0)),
                            MaxStock = (int)(u.MaxStock > 0 ? u.MaxStock : (isBase ? (dto.MaxStock ?? 0) : 0)),
                            CreatedAt = DateTime.Now,
                            UpdatedAt = DateTime.Now
                        };

                        _context.ItemUnits.Add(itemUnit);
                        await _context.SaveChangesAsync();

                        var barcodeList = new List<string>();
                        if (!string.IsNullOrWhiteSpace(u.Barcode)) barcodeList.Add(u.Barcode.Trim());
                        if (u.RawBarcodes != null)
                        {
                            foreach (var rawB in u.RawBarcodes)
                            {
                                if (rawB == null) continue;
                                if (rawB is JsonElement je)
                                {
                                    if (je.ValueKind == JsonValueKind.Object && (je.TryGetProperty("barcode", out var bcProp) || je.TryGetProperty("Barcode", out bcProp)))
                                    {
                                        var s = bcProp.GetString();
                                        if (!string.IsNullOrWhiteSpace(s)) barcodeList.Add(s.Trim());
                                    }
                                    else if (je.ValueKind == JsonValueKind.String)
                                    {
                                        var s = je.GetString();
                                        if (!string.IsNullOrWhiteSpace(s)) barcodeList.Add(s.Trim());
                                    }
                                }
                                else if (rawB is string strB && !string.IsNullOrWhiteSpace(strB))
                                {
                                    barcodeList.Add(strB.Trim());
                                }
                            }
                        }

                        bool isFirst = true;
                        foreach (var b in barcodeList.Distinct())
                        {
                            _context.ItemUnitBarcodes.Add(new ItemUnitBarcode
                            {
                                ItemUnitId = itemUnit.Id,
                                Barcode = b,
                                IsMain = isFirst
                            });
                            isFirst = false;
                        }

                        if (u.Prices != null && u.Prices.Count > 0)
                        {
                            foreach (var p in u.Prices)
                            {
                                if (p.PriceLevelId <= 0) continue;
                                _context.ItemPrices.Add(new ItemPrice
                                {
                                    ItemUnitId = itemUnit.Id,
                                    PriceLevelId = p.PriceLevelId,
                                    MinQty = p.MinQty > 0 ? p.MinQty : 1.0m,
                                    PurchasePrice = p.PurchasePrice,
                                    SellingPrice = p.SellingPrice,
                                    IsActive = true,
                                    UpdatedAt = DateTime.Now
                                });
                            }
                        }

                        await _context.SaveChangesAsync();
                    }
                }

                var updatedBaseUnit = await _context.ItemUnits.Include(u => u.Unit).FirstOrDefaultAsync(u => u.ItemId == item.Id && u.IsBaseUnit);

                var responseDto = new ItemDto
                {
                    Id = item.Id,
                    Code = item.Code,
                    Name = item.Name,
                    CategoryId = item.CategoryId,
                    BaseUnitId = updatedBaseUnit?.UnitId,
                    BaseUnitName = updatedBaseUnit?.Unit?.Name,
                    MinStock = updatedBaseUnit?.MinStock,
                    MaxStock = updatedBaseUnit?.MaxStock,
                    IsActive = item.IsActive
                };

                return Ok(ApiResponse<ItemDto>.Ok(responseDto, "Barang berhasil diperbarui."));
            }
            catch (Exception ex)
            {
                var msg = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                return BadRequest(ApiResponse<object>.Fail("Gagal memperbarui barang: " + msg));
            }
        }

        // DELETE: api/item/{id}
        // Menghapus (soft-delete) barang katalog produk
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteItem(long id)
        {
            try
            {
                var item = await _context.Items.FindAsync(id);
                if (item == null) return NotFound(ApiResponse<object>.Fail("Barang tidak ditemukan."));

                item.IsActive = false;
                item.UpdatedAt = DateTime.Now;
                await _context.SaveChangesAsync();

                return Ok(ApiResponse<string>.Ok("Barang berhasil dihapus.", "Sukses"));
            }
            catch (Exception ex)
            {
                var msg = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                return BadRequest(ApiResponse<object>.Fail("Gagal menghapus barang: " + msg));
            }
        }
    }
}
