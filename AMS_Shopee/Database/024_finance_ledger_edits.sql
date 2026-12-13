-- 024_finance_ledger_edits.sql
-- Finance can now change a ledger card on e-LEDGER: move its rows, correct a quantity, unit cost,
-- reference or month, and take a row out. This table keeps only those changes.
--
--   finance_ledger_edits   one row per item and year that Finance changed. The edits column is JSON:
--                          the order of the rows, and for each changed row only what Finance typed.
--                          Everything else on the card still comes from the e-PINS stock records,
--                          so new deliveries and issues keep appearing on a changed card.
--
-- No e-PINS or e-SRS table is changed, and those two sites don't read this one. The stock, the catalog
-- price and the RSMI stay as they are.
--
-- Run this BEFORE publishing the updated e-LEDGER. If it's published first, the site still works,
-- but the cards can't be changed until this is run.
-- Safe to run again. On MonsterASP run it inside db64557 (no USE line).

CREATE TABLE IF NOT EXISTS finance_ledger_edits (
    item_id    INT UNSIGNED      NOT NULL,
    card_year  SMALLINT UNSIGNED NOT NULL,
    edits      MEDIUMTEXT        NOT NULL COMMENT 'JSON, see LedgerEdits.cs in e-LEDGER',
    saved_by   INT UNSIGNED      NULL,
    saved_at   DATETIME(6)       NOT NULL COMMENT 'also tells when someone else saved the card in between',
    PRIMARY KEY (item_id, card_year),
    CONSTRAINT fk_fle_item FOREIGN KEY (item_id) REFERENCES supply_items (item_id) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

INSERT IGNORE INTO schema_migrations (version) VALUES ('024_finance_ledger_edits');
