using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using paymentManager.Data;
using paymentManager.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;

namespace paymentManager.Controllers
{
    // --- DTOs for Comprehensive Dashboard Data ---

    public class ComprehensiveDashboardSummaryDto
    {
        public int TotalUsers { get; set; }
        public int TotalInvoices { get; set; }
        public int TotalSalesEntries { get; set; }
        public decimal TotalGreenLeafCollectedKg { get; set; }
        public int TotalClaimAdjustments { get; set; }
        public int TotalClaimEntries { get; set; }
        public int TotalReturnEntries { get; set; }
        public decimal TotalPackedTeaWeightKg { get; set; }
        public int TotalStockLedgerEntries { get; set; }
        public decimal TotalNormalTeaLeafWeightSupplier { get; set; }
        public decimal TotalGoldenTipTeaLeafWeightSupplier { get; set; }
    }

    public class DashboardCategoryCountDto
    {
        public string Category { get; set; } = string.Empty;
        public int Count { get; set; }
    }

    public class DashboardMonthlyTrendDto
    {
        public string MonthYear { get; set; } = string.Empty; // e.g., "Jul 2025"
        public decimal Value { get; set; } // Can be count or sum
    }

    // --- Comprehensive Dashboard Controller ---

    [ApiController]
    [Route("api/[controller]")] // Base route: /api/ComprehensiveDashboard
    // [Authorize] // Uncomment this line if you want to protect all dashboard endpoints
    public class ComprehensiveDashboardController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ComprehensiveDashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/ComprehensiveDashboard/summary
        /// <summary>
        /// Gets a comprehensive summary of various metrics across the application.
        /// </summary>
        [HttpGet("summary")]
        public async Task<ActionResult<ComprehensiveDashboardSummaryDto>> GetComprehensiveDashboardSummary()
        {
            try
            {
                var summary = new ComprehensiveDashboardSummaryDto
                {
                    TotalUsers = await _context.Users.CountAsync(), // Assuming AppUser is in _context.Users
                    TotalInvoices = await _context.Invoices.CountAsync(), // Assuming _context.Invoices
                    TotalSalesEntries = await _context.SalesEntries.CountAsync(), // Assuming _context.SalesEntries
                    // Removed TotalDispatches
                    TotalGreenLeafCollectedKg = await _context.GreenLeafCollections.SumAsync(gl => gl.InitialNormalTeaLeafWeight + gl.GoldenTipTeaLeafWeight), // Assuming TotalWeightKg property
                    // Removed TotalFarmerLoans
                    TotalClaimAdjustments = await _context.ClaimAdjustments.CountAsync(),
                    TotalClaimEntries = await _context.ClaimEntries.CountAsync(),
                    TotalReturnEntries = await _context.TeaReturns.CountAsync(), // Assuming _context.ReturnEntries is TeaReturns
                    TotalPackedTeaWeightKg = await _context.PackedTeas.SumAsync(pt => pt.InitialWeightKg), // Assuming WeightKg property
                    TotalStockLedgerEntries = await _context.StockLedgerEntries.CountAsync(), // Assuming _context.StockLedgerEntries
                    TotalNormalTeaLeafWeightSupplier = await _context.Suppliers_.SumAsync(s => s.InitialNormalTeaLeafWeight),
                    TotalGoldenTipTeaLeafWeightSupplier = await _context.Suppliers_.SumAsync(s => s.InitialGoldenTipTeaLeafWeight)
                };

                return Ok(summary);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetComprehensiveDashboardSummary: {ex.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, new { Message = "Error retrieving comprehensive dashboard summary.", Details = ex.Message });
            }
        }

        // GET: api/ComprehensiveDashboard/monthly-sales-trend
        /// <summary>
        /// Gets a monthly trend of sales amounts.
        /// </summary>
        [HttpGet("monthly-sales-trend")]
        public async Task<ActionResult<IEnumerable<DashboardMonthlyTrendDto>>> GetMonthlySalesTrend()
        {
            try
            {
                var monthlySales = await _context.SalesEntries
                                                 // Removed .Where(se => se.SaleDate.HasValue) assuming SaleDate is non-nullable DateTime
                                                 .GroupBy(se => new { se.SaleDate.Year, se.SaleDate.Month }) // Removed .Value assuming non-nullable
                                                 .Select(g => new DashboardMonthlyTrendDto
                                                 {
                                                     MonthYear = $"{new DateTime(g.Key.Year, g.Key.Month, 1):MMM yyyy}",
                                                     Value = g.Sum(se => se.TotalAmount) // Assuming TotalAmount property
                                                 })
                                                 .OrderBy(dto => dto.MonthYear)
                                                 .ToListAsync();
                return Ok(monthlySales);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetMonthlySalesTrend: {ex.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, new { Message = "Error retrieving monthly sales trend.", Details = ex.Message });
            }
        }

        // GET: api/ComprehensiveDashboard/monthly-green-leaf-collection-trend
        /// <summary>
        /// Gets a monthly trend of green leaf collection.
        /// </summary>
        [HttpGet("monthly-green-leaf-collection-trend")]
        public async Task<ActionResult<IEnumerable<DashboardMonthlyTrendDto>>> GetMonthlyGreenLeafCollectionTrend()
        {
            try
            {
                var monthlyCollection = await _context.GreenLeafCollections
                                                        // Removed .Where(gl => gl.CollectionDate.HasValue) assuming CollectionDate is non-nullable DateTime
                                                        .GroupBy(gl => new { gl.CollectionDate.Year, gl.CollectionDate.Month }) // Removed .Value assuming non-nullable
                                                        .Select(g => new DashboardMonthlyTrendDto
                                                        {
                                                            MonthYear = $"{new DateTime(g.Key.Year, g.Key.Month, 1):MMM yyyy}",
                                                            Value = g.Sum(gl => gl.InitialGoldenTipTeaLeafWeight + gl.InitialNormalTeaLeafWeight) // Assuming TotalWeightKg property
                                                        })
                                                        .OrderBy(dto => dto.MonthYear)
                                                        .ToListAsync();
                return Ok(monthlyCollection);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetMonthlyGreenLeafCollectionTrend: {ex.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, new { Message = "Error retrieving monthly green leaf collection trend.", Details = ex.Message });
            }
        }

        // GET: api/ComprehensiveDashboard/claim-adjustments-by-type
        /// <summary>
        /// Gets a breakdown of claim adjustments by adjustment type.
        /// </summary>
        [HttpGet("claim-adjustments-by-type")]
        public async Task<ActionResult<IEnumerable<DashboardCategoryCountDto>>> GetClaimAdjustmentsByType()
        {
            try
            {
                var claimsByType = await _context.ClaimAdjustments
                                                 .GroupBy(ca => ca.AdjustmentType)
                                                 .Select(g => new DashboardCategoryCountDto { Category = g.Key, Count = g.Count() })
                                                 .OrderBy(dto => dto.Category)
                                                 .ToListAsync();
                return Ok(claimsByType);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetClaimAdjustmentsByType: {ex.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, new { Message = "Error retrieving claim adjustments by type.", Details = ex.Message });
            }
        }

        // GET: api/ComprehensiveDashboard/claim-adjustments-by-resolution
        /// <summary>
        /// Gets a breakdown of claim adjustments by resolution type.
        /// </summary>
        [HttpGet("claim-adjustments-by-resolution")]
        public async Task<ActionResult<IEnumerable<DashboardCategoryCountDto>>> GetClaimAdjustmentsByResolution()
        {
            try
            {
                var resolutionsByType = await _context.ClaimAdjustments
                                                      .GroupBy(ca => ca.ResolutionType)
                                                      .Select(g => new DashboardCategoryCountDto { Category = g.Key ?? "Unresolved", Count = g.Count() })
                                                      .OrderBy(dto => dto.Category)
                                                      .ToListAsync();
                return Ok(resolutionsByType);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetClaimAdjustmentsByResolution: {ex.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, new { Message = "Error retrieving claim adjustments by resolution.", Details = ex.Message });
            }
        }

        // GET: api/ComprehensiveDashboard/packed-tea-by-grade
        /// <summary>
        /// Gets a breakdown of packed tea by grade.
        /// </summary>
        [HttpGet("packed-tea-by-grade")]
        public async Task<ActionResult<IEnumerable<DashboardCategoryCountDto>>> GetPackedTeaByGrade()
        {
            try
            {
                var packedTeaByGrade = await _context.PackedTeas
                                                     .GroupBy(pt => pt.Grade) // Changed from pt.TeaGrade to pt.Grade
                                                     .Select(g => new DashboardCategoryCountDto { Category = g.Key, Count = g.Count() })
                                                     .OrderBy(dto => dto.Category)
                                                     .ToListAsync();
                return Ok(packedTeaByGrade);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetPackedTeaByGrade: {ex.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, new { Message = "Error retrieving packed tea by grade.", Details = ex.Message });
            }
        }
    }

    // Extension method to map comprehensive dashboard endpoints in Program.cs
    public static class ComprehensiveDashboardEndpointExtensions
    {
        public static IEndpointRouteBuilder MapComprehensiveDashboardEndpoints(this IEndpointRouteBuilder app)
        {
            // Ensure controllers are mapped. This can be called after app.MapControllers() in Program.cs
            app.MapControllers();
            return app;
        }
    }
}
