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
- **Invoice layout (Report1 / SaleInvoice):** authored by hand to the client's B&W mockup — no colour, black-bordered `headerBox`/`wazanBox` (empty bordered Textboxes drawn on top of the fields), item Tablix with black gridlines and `<VerticalAlign>Middle</VerticalAlign>` cells (~0.26in rows so it's not "stretched"), rule `<Line>`s under the header and above the footer, dev-credit footer sits **in the Body directly under the wazan box** (not a PageFooter). **The two files are kept identical** except `SALE INVOICE`/`type` vs `PURCHASE INVOICE`/`typee` — edit `Report1.rdlc` then regenerate `SaleInvoice.rdlc` from it with those string swaps (+ a different `rd:ReportID`).
- **Page = full A4** (`<Page><PageHeight>11in</PageHeight><PageWidth>8.5in</PageWidth>`) with all content in the **top ~half** (Body Height ~4.75in) so the preview is a normal A4 and a **half-A4 sheet prints the whole invoice**. `BillPrintInvoice.cs` direct-print `deviceInfo` PageHeight must also be `11in`. Do NOT shrink the page. The wazan box is absolute-positioned (`Top≈3.24in`) so it only fits **1–2 item rows** before the growing table would overlap it — fine per the client.

## ⚠️ Verify UI/reports WITHOUT screenshots
Do **NOT** screen-capture the desktop on this machine — it grabs unrelated/other-session windows. Instead compile a throwaway console app into `bin\Debug` with `C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe` (reference `FaisalJavedTraders.exe` / the local ReportViewer DLLs) and:
- **Report layout:** `LocalReport.Render("PDF")` to a file, then Read the PDF. Build the `DataTable` with **typed** columns (double/DateTime) matching the report's DataSet fields, or `Sum()`/`Format()` render `#Error`.
- **WinForms layout:** `new frmBillBook(null)` (ctor doesn't deref the `Form1` arg), `Show()` it **off-screen** at `(-4000,-4000)` with `ShowInTaskbar=false`, `Application.DoEvents()` + brief sleep, then `DrawToBitmap` → PNG → Read. (Plain `CreateControl()` without `Show()` renders blank.)

## Client customizations already in place
- **Weight-based invoicing:** "Builty No" (reuses `despr`), inline **WAZAN DETAIL** section on the right of `frmBillBook` (Bakaya = Band − Bill Wazan Wasul, read-only auto-calc). Wazan persists **only** via the "SAVE WAZAN DETAIL" button or Update Invoice (no auto-save on field leave). New-invoice line inserts also carry the wazan values.
- **Wazan balance rule:** `btnWazanSave_Click` blocks saving (warning MessageBox, `return`) unless `Matti + Bardana == Bakaya` (`double.TryParse`, epsilon 0.001).
- Display screen has separate **SALE** / **PURCHASE** buttons (open `frmBillBook`; Purchase sets `purchase.Checked=true` after `Show()`). Bill Book top-left title shows SALE/PURCHASE per mode.
- Product form: `pcode` auto-generates (read-only), Type field hidden. Grid/report quantity columns say **"Weight"**. Reports/Ledger **DATE FROM defaults to tomorrow (+1)**.
- Soda Book + Stock/Profit/Soda report buttons hidden. Branding is **"Huzaifa Old Scrap Dealer"** (note: `frmDisplay` `textBox1` still says "GM TRADERS").

## Gotchas
- **Stop the running app before building** (`Get-Process FaisalJavedTraders | Stop-Process -Force`) — otherwise MSBuild fails with MSB3027 "file locked" copying the exe to `bin\Debug`.
- A RadioButton's `CheckedChanged` fires for BOTH the newly-checked and newly-unchecked control — use `sale.Checked ? ... : ...` in both handlers, not unconditional assignment.
- Adding a WinForms control = edits in 4 spots of `*.Designer.cs` (instantiate, configure, `Controls.Add`, field declaration) — plus the `.csproj` for a whole new form.
- Reports were authored to RDL 2008 schema (`.../reporting/2008/01/reportdefinition`). Free-standing textboxes reference data via aggregates with explicit scope, e.g. `=First(Fields!x.Value, "DataSet1")`.
- **Numeric RDLC fields right-align by default** (General alignment). A number that "looks pushed to the right" needs an explicit `<TextAlign>Center</TextAlign>` (or Left) on the paragraph — e.g. the invoice Bill No value.
- **Blank trailing PDF page**: happens when Body height + margins is too close to the page height. Give ~1in slack, and verify by counting `/Type /Page` matches in the rendered PDF == 1.
- When editing an RDLC via PowerShell/script, the harness may report it "modified since read" for the Edit tool — do RDLC edits via a script (`[System.IO.File]::WriteAllText`, UTF8 no BOM) or re-Read before Edit.
