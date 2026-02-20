using System;
using System.Linq;
using System.Threading.Tasks;
using BTCPayServer.Client;
using BTCPayServer.Services.Invoices;
using BTCPayServer.Services.Stores;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace BTCPayServer.Plugins.AllInvoices.Controllers;

[ApiController]
[Authorize(Policy = Policies.CanModifyServerSettings,
           AuthenticationSchemes = "Greenfield.APIKeys,Greenfield.Basic")]
[EnableCors("BTCPAY_ALL")]
public class AllInvoicesApiController : ControllerBase
{
    private readonly StoreRepository _storeRepository;
    private readonly InvoiceRepository _invoiceRepository;

    public AllInvoicesApiController(
        StoreRepository storeRepository,
        InvoiceRepository invoiceRepository)
    {
        _storeRepository = storeRepository;
        _invoiceRepository = invoiceRepository;
    }

    [HttpGet("~/api/v1/all-invoices")]
    public async Task<IActionResult> GetAllInvoices(
        [FromQuery] DateTimeOffset? startDate = null,
        [FromQuery] DateTimeOffset? endDate = null,
        [FromQuery] string? status = null,
        [FromQuery] int? skip = null,
        [FromQuery] int? take = null)
    {
        var stores = await _storeRepository.GetStores();
        var storeMap = stores.ToDictionary(s => s.Id, s => s.StoreName);
        var storeIds = stores.Select(s => s.Id).ToArray();

        var query = new InvoiceQuery
        {
            StoreId = storeIds,
            StartDate = startDate,
            EndDate = endDate,
            Skip = skip,
            Take = take,
            IncludeArchived = true
        };

        if (!string.IsNullOrEmpty(status))
        {
            query.Status = new[] { status };
        }

        var invoices = await _invoiceRepository.GetInvoices(query);

        var result = invoices.Select(inv => new
        {
            invoiceId = inv.Id,
            storeName = storeMap.TryGetValue(inv.StoreId, out var name) ? name : inv.StoreId,
            storeId = inv.StoreId,
            amount = inv.Price,
            currency = inv.Currency,
            status = inv.Status.ToString(),
            createdDate = inv.InvoiceTime.ToString("yyyyMMdd"),
            type = inv.Type.ToString()
        });

        return Ok(result);
    }
}
