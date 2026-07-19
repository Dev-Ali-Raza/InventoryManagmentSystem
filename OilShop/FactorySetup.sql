/* ============================================================
   Factory client - database setup
   Run once against the app database:
       sqlcmd -S . -E -C -d Factory -i FactorySetup.sql
   Safe to re-run: every step checks before it changes anything.
   ============================================================ */

/* Conversion voucher lines.
   One voucher (ConvNo) = N rows:
     side = 'RAW'  material consumed  (decreases stock)
     side = 'FIN'  goods produced     (increases stock)
     side = 'EXP'  cash charge such as milling / labour / cartage
                   (qty = 0, cost only, never touches stock)          */
IF OBJECT_ID('tblConversion') IS NULL
BEGIN
    CREATE TABLE tblConversion (
        id      INT IDENTITY(1,1) PRIMARY KEY,
        ConvNo  NUMERIC(18,0) NOT NULL,
        Date    DATETIME      NOT NULL,
        side    VARCHAR(3)    NOT NULL,
        pcode   VARCHAR(50)   NOT NULL,
        pname   VARCHAR(50),
        qty     FLOAT         NOT NULL,
        price   FLOAT         NOT NULL,
        total   FLOAT         NOT NULL,
        despr   VARCHAR(80)
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_tblConversion_ConvNo')
    CREATE INDEX IX_tblConversion_ConvNo ON tblConversion(ConvNo);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_tblConversion_pcode_Date')
    CREATE INDEX IX_tblConversion_pcode_Date ON tblConversion(pcode, Date);
GO

/* Costing.Recalc walks each product's vouchers in date order. */
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_tblPurchase_pcode_Date')
    CREATE INDEX IX_tblPurchase_pcode_Date ON tblPurchase(pcode, Date);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_tblSale_pcode_Date')
    CREATE INDEX IX_tblSale_pcode_Date ON tblSale(pcode, Date);
GO

/* The Product screen only offers these two types. */
IF NOT EXISTS (SELECT 1 FROM tblProductType WHERE PType = 'RAW')
    INSERT INTO tblProductType (PType) VALUES ('RAW');
IF NOT EXISTS (SELECT 1 FROM tblProductType WHERE PType = 'FINISHED')
    INSERT INTO tblProductType (PType) VALUES ('FINISHED');
GO

/* Older products may carry NULL stock/cost, which the conversion screen
   cannot parse. New products are always inserted with zeros. */
UPDATE tblProduct SET qty    = 0 WHERE qty    IS NULL;
UPDATE tblProduct SET cprice = 0 WHERE cprice IS NULL;
UPDATE tblProduct SET sprice = 0 WHERE sprice IS NULL;
UPDATE tblProduct SET amount = 0 WHERE amount IS NULL;
GO

/* Rebuild stock from history:
   purchased - sold - raw consumed + finished produced.
   ('EXP' rows are excluded by the side filters - they carry no quantity.)
   The app does this same calculation whenever a stock report is run.      */
UPDATE p SET qty = ISNULL(pu.q,0) - ISNULL(sa.q,0) - ISNULL(cr.q,0) + ISNULL(cf.q,0)
FROM tblProduct p
LEFT JOIN (SELECT pcode, SUM(qty) q FROM tblPurchase GROUP BY pcode) pu ON pu.pcode = p.pcode
LEFT JOIN (SELECT pcode, SUM(qty) q FROM tblSale     GROUP BY pcode) sa ON sa.pcode = p.pcode
LEFT JOIN (SELECT pcode, SUM(qty) q FROM tblConversion WHERE side = 'RAW' GROUP BY pcode) cr ON cr.pcode = p.pcode
LEFT JOIN (SELECT pcode, SUM(qty) q FROM tblConversion WHERE side = 'FIN' GROUP BY pcode) cf ON cf.pcode = p.pcode;
GO

SELECT pcode, pname, ptype, qty, cprice FROM tblProduct ORDER BY ptype DESC, pname;
GO
