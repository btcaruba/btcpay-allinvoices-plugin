# btcpay-allinvoices-plugin

BTCPay Server plugin that adds a `GET /api/v1/all-invoices` endpoint to query invoices across all stores on the instance.

## Why

BTCPay Server's Greenfield API only returns invoices per-store. There is no built-in endpoint for admins to list all invoices across every store on the server. This plugin adds that by using BTCPay's internal `StoreRepository` and `InvoiceRepository`.

## Endpoint

```
GET /api/v1/all-invoices
```

**Authentication:** Server admin only. Greenfield API key with `btcpay.server.canmodifyserversettings` permission.

**Auth header:** `Authorization: token <API_KEY>`

### Query parameters

| Param | Type | Required | Description |
|---|---|---|---|
| `startDate` | ISO 8601 datetime | No | Invoices created after this date |
| `endDate` | ISO 8601 datetime | No | Invoices created before this date |
| `status` | string | No | Filter by status: `New`, `Processing`, `Expired`, `Invalid`, `Settled` |
| `skip` | integer | No | Pagination offset (default: 0) |
| `take` | integer | No | Page size (default: all) |

### Response

```json
[
  {
    "invoiceId": "xxx",
    "storeName": "Store Name",
    "storeId": "xxx",
    "amount": 50.00,
    "currency": "USD",
    "status": "Settled",
    "createdDate": "20231114",
    "type": "Standard"
  }
]
```