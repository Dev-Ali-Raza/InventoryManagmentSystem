# CLAUDE.md — "Ali Traders" (Factory client, raw → finished manufacturing)

WinForms C# (.NET Framework **4.8**) desktop inventory/billing app. Originally **Faisal Javed Traders (FJT)**, an oil/soda shop app; namespace is still `OilShop`. This branch is repurposed for **Ali Traders**, a client who runs a **factory + shop**: they purchase raw material, convert it into finished goods, and sell the finished goods.

## Repo & branches
- The **git repo is the inner folder** `InventoryManagmentSystem/` (the outer `InventoryManagement/` is NOT a repo). All source is under `OilShop/`.
- `Factory` = the active branch for this client, cut from `master`. **Leave `master`, `Metal` (scrap-metal client) and `Ahmer_Cloth` (cloth client) untouched.**

## Database
- Local SQL Server default instance. App DB = **`Factory`** (restored from a wiped copy of `Fjt`, so it has the full FJT schema with no data). Connect: `sqlcmd -S . -E -C -d Factory`.
- **Setting up a new machine / the client's PC:** restore or create the DB, then run `OilShop/FactorySetup.sql` (`sqlcmd -S . -E -C -d Factory -i FactorySetup.sql`). It creates `tblConversion` + indexes, seeds the RAW/FINISHED types, clears NULL qty/cost, and rebuilds stock from history. It is safe to re-run.
- Connection string is in `OilShop/DBconnection.cs`.
- Login table `tbllogin`: `admin`/`admin`, `ali`/`ali`.
- `tblProduct.ptype` is the RAW/FINISHED classifier and drives the whole conversion module. The Product screen forces it to a `DropDownList` containing exactly `RAW` and `FINISHED`. New products are inserted with `qty/cprice/sprice/amount = 0` (never NULL — NULL crashed `double.Parse` in the conversion screen).
- **`tblConversion`** (added on this branch) — one conversion voucher = several rows:
  `id, ConvNo, Date, side, pcode, pname, qty, price, total, despr`
  `side` is `RAW` (material consumed), `FIN` (goods produced) or `EXP` (cash charge such as milling/labour/cartage — `qty = 0`, cost only, never touches stock).
  Indexes: `IX_tblConversion_ConvNo`, `IX_tblConversion_pcode_Date`; matching `(pcode, Date)` indexes exist on `tblPurchase` and `tblSale`.

## Branding — "Ali Traders"
The name lives in exactly three code spots plus the reports; there is no central constant:
- `frmDisplay.Designer.cs` — `label1.Text` (main dashboard title) **and** `textBox1.Text` (second heading, which used to read "GM TRADERS" from an even older client).
- `frmBillBook.Designer.cs` — `label14.Text`.
- All ten `OilShop/*.rdlc` reports — a `<Value>Ali Traders</Value>` textbox in each header (previously `F.J Traders`).

Not renamed, deliberately: the **assembly / exe is still `FaisalJavedTraders.exe`** (referenced by the `.sln` and the csproj `AssemblyName`) — internal only, never shown to the user. `frmDisplay` also has a **banner `pictureBox1` image** behind the title; if a future client's name is drawn into that bitmap it cannot be changed from code, it needs a replacement image in the form's resources.

## Build & run
- MSBuild: `"C:\Program Files\Microsoft Visual Studio\2022\Professional\MSBuild\Current\Bin\MSBuild.exe" FaisalJavedTraders.sln /p:Configuration=Debug`
- Output: `OilShop\bin\Debug\FaisalJavedTraders.exe`.
- ReportViewer refs point at `..\packages\Microsoft.ReportViewer.Runtime.{Common,WinForms}.12.0.2402.15` (the GAC copies are absent on this machine).

## Reports (RDLC)
- Source `.rdlc` files live in `OilShop/`, but the app loads them **at runtime** from `Application.StartupPath\Reports\` i.e. `OilShop\bin\Debug\Reports\` (see `BillPrintInvoice.cs` / `frmReportViewer.cs`).
- ⚠️ Originally **nothing copied them there**, so editing a source report changed nothing in the running app — you were editing a file the app never reads, and the two copies had silently drifted. A **`CopyRdlcReports`** target (`AfterTargets="Build"`) was added on this branch to deploy them. So now: **edit the source `.rdlc` → rebuild → it deploys.** `bin/` is gitignored, so only the source copies are committed.
- Sale invoice = `Report1.rdlc`; purchase invoice = `SaleInvoice.rdlc`; list reports use `DailySale.rdlc` / `DailyPurchase.rdlc`; plus `ledgerReport`, `CashBookReport`, `Stock`, `ProfitRatio`, `Report2`, `SodaReport`.
- `rd:SchemaPath` entries inside the RDLCs still point at an old "GM TRADERS" project folder — that is design-time metadata, harmless, leave it.

## Costing — read this before touching any price logic
`OilShop/Costing.cs` owns cost price. **Never nudge `tblProduct.cprice` from a voucher handler** — that is exactly what was broken before (see below). Instead call `Costing.Recalc(pcode)` after the voucher is committed, or `Costing.RecalcAll()` to repair everything.

- `Recalc` replays the product's whole history: receipts are purchases and conversion `FIN` lines, issues are sales and conversion `RAW` lines, ordered by `Date` (receipts first on ties).
- Key property that makes this cheap: **issuing stock never moves a weighted average** (`(V − q·V/Q)/(Q − q) = V/Q`), so only receipts recompute it — issues just track running on-hand quantity.
- Formula per receipt: `avg = (max(onhand,0)·avg + lineValue) / (max(onhand,0) + lineQty)`.
- Because it is derived rather than accumulated, deleting/re-entering/editing any voucher always lands on the same correct number, and deleting the only purchase correctly returns the cost to **0**.
- Call sites: purchase save (both the grid path and the direct-entry path), purchase line delete, whole purchase invoice delete, conversion save/delete (via the `touched` dictionary, **after commit**, on its own connection so it cannot deadlock against the open transaction), and the tail of `frmReports.Stocking()`.

**Why this exists:** the original purchase code ran `select cprice from tblProduct` **with no WHERE clause**, branched on whatever product came back first, then did `cprice = cprice + price` (so buying the same item twice doubled the cost) or `(cprice + price)/2` (an unweighted average). Delete did `cprice = cprice - f` with an arbitrary `f`, which never reset to 0, so a delete-then-re-enter cycle compounded the error. All of that is gone — do not reintroduce it.

⚠️ **The sale path still has the identical bug on `sprice`** (`sprice = sprice + price` / `/2`, same no-WHERE check, in `frmBillBook` around the sale save and direct-entry save). Left as-is deliberately pending client sign-off; fix it the same way (`Costing`-style recompute) when approved.

## Stock
`frmReports.Stocking()` recalculates every product in one set-based UPDATE:
`qty = purchased − sold − conversion RAW + conversion FIN` (`EXP` rows are excluded because `side` is filtered), then calls `Costing.RecalcAll()`.
**It previously computed `purchased − sold` only**, so running any stock report silently wiped every conversion's effect on stock — the classic "my conversion didn't change the stock" symptom. Any new stock maths must include `tblConversion`.

## Conversion screen (`frmConversion`)
Dashboard → **CONVERSION**. Hosted in `Form1.panel2` like every other screen (`Hide(); TopLevel = false; panel2.Controls.Add(f); BringToFront(); Show();`).

- Two grids: **RAW / COST IN** (left) and **FINISHED / OUT** (right). Many raw → many finished in one voucher.
- Each side has QTY, PRICE and an editable **AMOUNT** box, mirroring `frmBillBook`'s editable `ptotal`: amount auto-fills as qty × price but can be overwritten with a net figure. **A line with no quantity is saved as `side='EXP'`** — that is how milling/wastage/labour charges get into the cost without creating stock.
- Footer shows RAW TOTAL, FINISHED TOTAL and **BALANCED / DIFFERENCE**; save warns (but allows) when the two sides differ by more than 0.5.
- **EDIT** loads a `ConvNo` back into both grids; saving reverses the old voucher's stock, deletes its rows, then writes the new ones under the same `ConvNo`. Double-clicking a history row edits it. **DELETE** reverses stock and removes the voucher.
- Keyboard (users are Tally-trained): **Enter** walks ITEM → QTY → PRICE → AMOUNT, and Enter on AMOUNT adds the line and returns focus to ITEM. **F2** save, **F3** new, **Delete** removes the selected grid line. Combos use `AutoCompleteMode.SuggestAppend`.
- The close icon in the dark-red top bar is a `PictureBox` whose image lives in `frmConversion.resx` (copied from `frmReports.resx`); there is also an EXIT button, matching the rest of the app.

### Costing rules the client agreed
- **Quantity wastage needs no line.** 500 kg raw → 400 kg finished already raises cost per unit (pool ÷ 400). Booking a rupee line for the same loss double-counts it.
- `EXP` lines are for **cash actually paid** (milling, labour, cartage). Example: 500 kg @ 200 = 100,000 + 20,000 milling → 400 kg finished at 300/kg, and the voucher balances.
- Finished cost is whatever the user assigns per line (blank price on a finished line absorbs the unassigned remainder), then `Costing.Recalc` derives `cprice` from history after commit.

## Profit reports (`frmReports`)
A conversion is treated as a **sale of the raw at cost** and a **purchase of the finished at cost** — the client's own model, and the only way the existing per-product report means anything for a factory (otherwise raw shows a permanent fake loss and finished shows fake profit at full sale value with zero cost).

- `profit()` and `profitproductwise()` both call `buildprofit(pname, d1, d2)` which runs one set-based, parameterized `PROFITSQL`:
  `purchase = purchases + conversion FIN`, `sale = sales + conversion RAW`, `profit = sale − purchase`.
- `EXP` lines are **excluded** — they are already inside the finished `FIN` total, so counting them again would overstate cost.
- `profitMonthly()` (company total for a date range) deliberately **excludes** internal conversions — you do not sell to yourself — but **includes** `EXP` charges as real cost.
- Negative rows on raw materials are **stock still held**, not losses; there is no closing-stock adjustment in this report design. Explain that to the client rather than "fixing" it.
- These three routines were also the last users of string-concatenated product names and dates here, so the apostrophe-crash and locale-dependent date bugs are gone from them. Keep new report SQL parameterized.

## Client customizations already in place
- Dashboard: **BILL BOOK split into PURCHASE + SALE** (half-width, side by side) and a new full-width **CONVERSION** button. **SODA BOOK hidden** (`Visible = false`, control and handler kept). Ctrl+B = Purchase, Ctrl+S = Sale.
- `frmBillBook` gained `frmBillBook(Form1 ff, string mode)` — `"purchase"` or `"sale"` — which checks the right radio and hides the other. `frmBillBook_Load` must pick `getbillnopurchase()`/`getbillnosale()` from `purchase.Checked`; the original unconditional `getbillnosale()` overwrote the bill number in purchase mode.
- `frmCashBook` and `frmLedger`: their single BILL BOOK redirect is now two buttons, PURCHASE and SALE, both opening the mode-locked form.
- `frmReports`: the 7 soda-related controls are hidden (`Visible = false`). Everything else, including the profit buttons, is untouched.
- `frmProduct`: `ptype` is a locked RAW/FINISHED dropdown with validation; row click re-selects via `FindStringExact`.

## Gotchas
- **Stop the running app before building** (`Get-Process FaisalJavedTraders | Stop-Process -Force`) — otherwise MSBuild fails with MSB3027 "file locked" copying the exe to `bin\Debug`.
- **Never resize a form to hide things.** Hiding UI means `Visible = false` on the control only.
- Adding a WinForms control = edits in 4 spots of `*.Designer.cs` (instantiate, configure, `Controls.Add`, field declaration) — plus the `.csproj` for a whole new form (and an `EmbeddedResource` entry if it has a `.resx`).
- Do **not** screen-capture the desktop on this machine — it grabs unrelated/other-session windows. Verify by building, launching, and checking the process; verify data by querying `Factory` with `sqlcmd`.
- Grid cells are re-parsed with `double.Parse`, so format them plainly (`"0.##"`, `"0.00"`) — never with thousands separators.
- The app opens on a **login dialog**; closing it exits the process with code 0. When verifying a launch, a clean exit shortly after start usually means the login window was dismissed, not a crash.
- `frmProduct`'s S/D buttons still write to `tblProductType`, but the type combo is hardcoded to RAW/FINISHED, so any type added there will not appear.
