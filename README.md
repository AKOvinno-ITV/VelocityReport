# VelocityReport

VelocityReport is a two-project .NET 11 solution for searching, previewing, and exporting bank deposit vouchers.

The repository contains an ASP.NET Core Web API that provides voucher data and a Razor Pages web application that presents the data, renders an HTML preview, and generates PDF, Excel, Word, and print/PDF reports from an RDLC template.

## Features

- Search bank deposit vouchers by voucher number
- Load the default demo voucher when the web page opens
- Preview voucher header, accounting lines, resource details, totals, narration, and amount in words
- Export reports as PDF, Excel, or Word
- Open the report as a print preview in a browser tab
- Support multiple voucher line types and multi-page RDLC output
- Use a clean separation of Domain, Application, Infrastructure, API, and Web concerns
- Use in-memory demo data with no database setup required

## Technology Stack

| Area | Technology |
|---|---|
| API | ASP.NET Core Web API |
| Web UI | ASP.NET Core Razor Pages |
| UI components | Bootstrap 5, JavaScript |
| Reporting | ReportViewerCore.NETCore 15.1.33 |
| Report template | Microsoft RDLC (`RptBankDeposit.rdlc`) |
| Target framework | .NET 11 |
| Data source | In-memory repository |

## Solution Architecture

```text
VelocityReport/
|-- VelocityReportApi/
|   |-- VelocityReport.Api/             ASP.NET Core Web API and composition root
|   |-- VelocityReport.Application/     DTOs, services, interfaces, API response
|   |-- VelocityReport.Domain/          Core voucher entities
|   `-- VelocityReport.Infrastructure/  In-memory repository implementation
`-- VelocityReportWeb/                  Razor Pages UI and report generation
```

### Request flow

```text
Razor Pages UI
    -> ApiClientService
    -> Accounts API
    -> BankDepositService
    -> InMemoryBankDepositRepository
    -> BankDepositVoucher DTO
    -> HTML preview or RDLC report
```

The API project is the composition root. It registers:

- `IBankDepositRepository` as `InMemoryBankDepositRepository`
- `IBankDepositService` as `BankDepositService`

## Prerequisites

- .NET 11 SDK
- A terminal or Visual Studio/VS Code
- Windows, Linux, or macOS supported by the installed ASP.NET Core and ReportViewerCore environment

Verify the SDK with:

```powershell
dotnet --version
```

## Getting Started

### 1. Restore and build

From the repository root:

```powershell
dotnet restore VelocityReport.slnx
dotnet build VelocityReport.slnx
```

### 2. Start the API

```powershell
dotnet run --project .\VelocityReportApi\VelocityReport.Api\VelocityReport.Api.csproj
```

The API launch profile uses:

- Base URL: `http://localhost:5100`
- Default environment: Development
- Browser URL: `/Accounts/get-bank-deposit?comcod=001&voucherno=BC202612000001`

### 3. Start the web application

Open a second terminal:

```powershell
dotnet run --project .\VelocityReportWeb\VelocityReportWeb.csproj
```

The web launch profile uses:

- Base URL: `http://localhost:5200`
- Bank Deposit page: `http://localhost:5200/bank-deposit`

Both applications can also be started from the solution in Visual Studio using their launch profiles.

## Demo Data

The repository contains three sample vouchers for company code `001`.

| Voucher number | Voucher date | Description |
|---|---|---|
| `BC202612000001` | 01-Dec-2026 | Sample from the original voucher format |
| `BC202612000002` | 03-Dec-2026 | Multiple credit lines and paisa amount conversion |
| `BC202612000003` | 05-Dec-2026 | 40 lines to test report pagination |

The default search value is `BC202612000001`, configured in `VelocityReportWeb/appsettings.json`.

## API Reference

### Get bank deposit voucher

```http
GET /Accounts/get-bank-deposit?comcod={companyCode}&voucherno={voucherNumber}
```

Example:

```text
http://localhost:5100/Accounts/get-bank-deposit?comcod=001&voucherno=BC202612000001
```

Query parameters:

| Parameter | Required | Description |
|---|---:|---|
| `comcod` | No | Company code; defaults to an empty string |
| `voucherno` | No | Voucher number; defaults to an empty string |

Successful response:

```json
{
  "success": true,
  "message": "",
  "data": {
    "voucherNo": "BC202612000001",
    "voucherDate": "2026-12-01T00:00:00",
    "receivedFrom": "01F APRT. E-1",
    "chequeNo": "sfsfsfs",
    "chequeDate": "2026-10-05T00:00:00",
    "receivedBank": ",Agrani Bank,City Bank PLC",
    "depositBank": "Standard Bank Ltd CD A/C-4142",
    "project": "iTV Prime",
    "refNo": "",
    "narration": "Collection Confirmation",
    "preparedBy": "iTech Velocity",
    "totalDr": 10000,
    "totalCr": 10000,
    "amountInWords": "Ten Thousand Taka Only",
    "lines": [
      {
        "accCode": "180010010001",
        "accDescription": "AR - iTV Prime",
        "resCode": "500100110005",
        "resDescription": "01F APRT. E-1 {Rezaul Karim}",
        "unit": "SFT",
        "qty": null,
        "rate": null,
        "drAmount": 0,
        "crAmount": 10000
      }
    ]
  }
}
```

Failure responses use the same envelope with `success: false` and a message.

## Web Application

### Voucher search

1. Open `/bank-deposit`.
2. Enter or modify a voucher number.
3. Press **Search** or Enter.
4. Review the rendered voucher preview.

The page calls:

```text
/bank-deposit?handler=Voucher&voucherNo={voucherNumber}
```

The Razor Page handler forwards the request to the API with the configured company code.

### Report exports

The export dropdown provides:

| Action | Format | Behavior |
|---|---|---|
| Export Excel | `EXCELOPENXML` | Downloads an `.xlsx` file |
| Export PDF | `PDF` | Downloads a `.pdf` file |
| Export Word | `WORDOPENXML` | Downloads a `.docx` file |
| Print | `Preview` | Renders PDF inline for browser preview |

The export handler uses `RptBankDeposit.rdlc`, the `DataSet1` row dataset, and report parameters for company, voucher, amount, logo, and signature information.

## Configuration

### Web API

The API currently uses `appsettings.json` and `appsettings.Development.json` for standard ASP.NET Core logging settings. It does not require a database connection or external secret.

### Web application

Configuration is stored in `VelocityReportWeb/appsettings.json`.

```json
{
  "Api": {
    "BaseUrl": "http://localhost:5100/"
  },
  "Company": {
    "Name": "iTech RealEstate",
    "Address": "H#118, Road #09, Block-C, Niketon, Gulshan-1, Dhaka-1208",
    "Logo": "images/logo-light.png",
    "SystemSign": "© Clarra By: iTech Velocity"
  },
  "Demo": {
    "Comcod": "001",
    "UserId": "1",
    "UserName": "itech",
    "DefaultVoucherNo": "BC202612000001"
  }
}
```

Key settings:

| Setting | Purpose |
|---|---|
| `Api:BaseUrl` | Base URL of the VelocityReport API |
| `Company:*` | Company title, address, logo, and report signature |
| `Demo:Comcod` | Company code used for API and repository lookups |
| `Demo:UserName` | User value included in report print source |
| `Demo:DefaultVoucherNo` | Voucher loaded automatically on page startup |

To use a different API port or host, update `Api:BaseUrl` and restart the web application.

## Report Template

The report definition is located at:

```text
VelocityReportWeb/Reports/RptBankDeposit.rdlc
```

It is loaded and rendered by `ReportServices` with `ReportViewerCore.NETCore`.

Account lines and optional resource/detail lines are converted into `VoucherReportRow` objects:

- `RowType = "M"`: main account row
- `RowType = "D"`: resource/detail row
- Zero or null quantity, rate, debit, and credit values are displayed as blank
- Amount values are formatted using invariant-culture output such as `10,000.00`

The logo is enabled as an external report image and resolved from `VelocityReportWeb/wwwroot` using a `file://` URI.

## Project Structure

```text
VelocityReportApi/
  VelocityReport.Api/
    Controllers/AccountsController.cs
    Program.cs
  VelocityReport.Application/
    Common/ApiResponse.cs
    Common/NumberToWords.cs
    DTOs/BankDepositVoucherDto.cs
    Interfaces/IBankDepositRepository.cs
    Services/BankDepositService.cs
    Services/IBankDepositService.cs
  VelocityReport.Domain/
    Entities/BankDepositVoucher.cs
    Entities/VoucherLine.cs
  VelocityReport.Infrastructure/
    Repositories/InMemoryBankDepositRepository.cs

VelocityReportWeb/
  Pages/BankDeposit.cshtml
  Pages/BankDeposit.cshtml.cs
  Reports/RptBankDeposit.rdlc
  Services/ApiClientService.cs
  Services/ReportServices.cs
  Services/ReportHelper.cs
  Models/DtoBankDepositVoucher.cs
  Models/VoucherReportRow.cs
  wwwroot/js/bankdeposit.js
```

## Running Tests

No automated test project is currently included in the solution. At minimum, validate the application with:

```powershell
dotnet build VelocityReport.slnx
```

Then manually verify:

1. The API returns each of the three demo vouchers.
2. The web page renders the default voucher.
3. A missing or empty voucher number shows an appropriate message.
4. PDF, Excel, Word, and print preview exports generate successfully.
5. The 40-line voucher spans multiple report pages correctly.

## Extending the Project

### Replacing demo data

Replace `InMemoryBankDepositRepository` with a database-backed implementation and update:

1. `IBankDepositRepository`
2. The entity mapping or ORM configuration
3. `IBankDepositRepository` service registration in `VelocityReport.Api/Program.cs`

### Adding a new report

1. Add an `.rdlc` file under `VelocityReportWeb/Reports`.
2. Define matching datasets and parameters in the template.
3. Extend `BankDepositModel` or add a new Razor Page handler.
4. Pass data and parameters to `ReportServices.GenerateReport`.
5. Use `ReportHelper.GetFileResult` to set the response content type and download name.

### Adding API endpoints

Keep the existing architecture:

```text
Controller -> IBankDepositService -> IBankDepositRepository
```

Place transport DTOs in the Application project and persistent/domain objects in the Domain project.

## Current Limitations

- Demo vouchers are stored in memory and are reset whenever the API restarts.
- No database or migration layer is configured.
- No authentication or authorization is configured.
- No Swagger/OpenAPI setup is currently enabled.
- API error handling is limited to the `ApiResponse<T>` response envelope.
- Report rendering depends on the local RDLC template and installed ReportViewerCore package.

## Troubleshooting

### The web page cannot reach the API

Confirm:

- The API is running on `http://localhost:5100`
- `Api:BaseUrl` in `VelocityReportWeb/appsettings.json` matches the API URL
- No firewall or proxy rule is blocking localhost requests

### Voucher not found

Use one of the configured demo voucher numbers:

- `BC202612000001`
- `BC202612000002`
- `BC202612000003`

The company code must be `001` for these records.

### Report file is missing

Confirm that `VelocityReportWeb/Reports/RptBankDeposit.rdlc` exists and that the report filename passed to `GenerateReport` is `RptBankDeposit`.

### Logo is missing from PDF output

Confirm that the configured relative logo path exists under `VelocityReportWeb/wwwroot`.
The default path is:

```text
VelocityReportWeb/wwwroot/images/logo-light.png
```