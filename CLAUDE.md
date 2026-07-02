# CLAUDE.md — "Huzaifa Old Scrap Dealer" (Metal client)

WinForms C# (.NET Framework **4.8**) desktop inventory/billing app. Originally **Faisal Javed Traders (FJT)**, an oil/soda shop app; namespace is still `OilShop`. This branch is repurposed for the client **Huzaifa Old Scrap Dealer** — a **scrap-metal trading** business (weight-based invoicing).

## Repo & branches
- The **git repo is the inner folder** `InventoryManagmentSystem/` (the outer `InventoryManagement/` is NOT a repo). All source is under `OilShop/`.
- `Metal` = the active branch for this client. **Leave `master` and `Ahmer_Cloth` (a different cloth client) untouched.**
- `frmWazan.cs` / `frmWazan.Designer.cs` are **dead/unused** — the wazan modal was replaced by an inline section on `frmBillBook`. Ignore or delete.

## Database
- Local SQL Server default instance. App DB = **`metalsdb`** (restored from an old FJT backup). Connect: `sqlcmd -S . -E -C -d metalsdb`.
- Connection string is in `OilShop/DBconnection.cs`: `Data Source=.;Initial Catalog=metalsdb;Integrated Security=True;TrustServerCertificate=True`.
- ⚠️ **`metalsdb` compatibility_level is 100 (SQL 2008)** → `TRY_CONVERT` / `TRY_CAST` are **NOT available**. Use `CAST(... AS INT)` guarded by a `WHERE col NOT LIKE '%[^0-9]%'` filter instead.
- Login table `tbllogin`: `admin`/`admin` (Active), `ali`/`ali` (Blocked).
- `tblSale` & `tblPurchase` are line-item tables; both have 6 added `varchar` cols for the weight block: `bandwazan, billwazan, bakaya, matti, bardana, remarks`. The `despr` column on those tables holds the **Builty No**.

## Build & run
- MSBuild: `"C:\Program Files\Microsoft Visual Studio\2022\Professional\MSBuild\Current\Bin\MSBuild.exe" FaisalJavedTraders.sln /p:Configuration=Debug`
- Output: `OilShop\bin\Debug\FaisalJavedTraders.exe`.
- ReportViewer refs point at `..\packages\Microsoft.ReportViewer.Runtime.{Common,WinForms}.12.0.2402.15`.

## Reports (RDLC)
- Source `.rdlc` files live in `OilShop/`, but the app loads them at runtime from `OilShop\bin\Debug\Reports\`. An MSBuild target **`CopyRdlcReports`** (`AfterTargets="Build"`) copies them there. So: **edit source `.rdlc` → rebuild → it deploys.**
- Sale invoice = `Report1.rdlc` (param `type`); purchase invoice = `SaleInvoice.rdlc` (param `typee`). All sale-list reports use `DailySale.rdlc`; all purchase-list reports use `DailyPurchase.rdlc`.
- `BillPrintInvoice.cs` feeds reports via plain **untyped `DataTable`s** (avoids editing the typed `OilShopDataSet*.xsd`).

## ⚠️ Verify UI/reports WITHOUT screenshots
Do **NOT** screen-capture the desktop on this machine — it grabs unrelated/other-session windows. Instead compile a throwaway console app into `bin\Debug` with `C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe` (reference `FaisalJavedTraders.exe` / the local ReportViewer DLLs) and:
- **Report layout:** `LocalReport.Render("PDF")` to a file, then Read the PDF. Build the `DataTable` with **typed** columns (double/DateTime) matching the report's DataSet fields, or `Sum()`/`Format()` render `#Error`.
- **WinForms layout:** `new frmBillBook(null)` (ctor doesn't deref the `Form1` arg), `Show()` it **off-screen** at `(-4000,-4000)` with `ShowInTaskbar=false`, `Application.DoEvents()` + brief sleep, then `DrawToBitmap` → PNG → Read. (Plain `CreateControl()` without `Show()` renders blank.)

## Client customizations already in place
- **Weight-based invoicing:** "Builty No" (reuses `despr`), inline **WAZAN DETAIL** section on the right of `frmBillBook` (Bakaya = Band − Bill Wazan Wasul, read-only auto-calc). Wazan persists **only** via the "SAVE WAZAN DETAIL" button or Update Invoice (no auto-save on field leave). New-invoice line inserts also carry the wazan values.
- Display screen has separate **SALE** / **PURCHASE** buttons (open `frmBillBook`; Purchase sets `purchase.Checked=true` after `Show()`). Bill Book top-left title shows SALE/PURCHASE per mode.
- Product form: `pcode` auto-generates (read-only), Type field hidden. Grid/report quantity columns say **"Weight"**. Reports/Ledger **DATE FROM defaults to tomorrow (+1)**.
- Soda Book + Stock/Profit/Soda report buttons hidden. Branding is **"Huzaifa Old Scrap Dealer"** (note: `frmDisplay` `textBox1` still says "GM TRADERS").

## Gotchas
- A RadioButton's `CheckedChanged` fires for BOTH the newly-checked and newly-unchecked control — use `sale.Checked ? ... : ...` in both handlers, not unconditional assignment.
- Adding a WinForms control = edits in 4 spots of `*.Designer.cs` (instantiate, configure, `Controls.Add`, field declaration) — plus the `.csproj` for a whole new form.
- Reports were authored to RDL 2008 schema (`.../reporting/2008/01/reportdefinition`). Free-standing textboxes reference data via aggregates with explicit scope, e.g. `=First(Fields!x.Value, "DataSet1")`.
