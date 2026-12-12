-- 022_finance_ledger.sql
-- This is for the new Finance site (AMS Finance Ledger & Summary). Finance makes the Supplies Ledger Card
-- of each item and the yearly Office Supplies / Other Supplies and Materials summaries from e-PINS data.
-- The ledger uses the moving average cost, and e-PINS now uses the same cost for the catalog price and
-- the RSMI, so all three always match.
--
--   users.role                 gets 'Finance'. The Super Admin makes Finance accounts in e-PINS > Accounts.
--                              Finance accounts can only sign in to the Finance site, not to e-PINS.
--   supply_items.finance_group Office = Office Supplies, Other = Other Supplies and Materials.
--                              Finance can change it on the Items page of the Finance site. I fill in a first
--                              guess: alcohol, cleaning, fragrance (air freshener) and pesticide items are Other.
--   finance_opening_balances   The beginning balance (quantity and amount) Finance enters once per item,
--                              as of a date (like Jan 1, 2027). Every later year is calculated from it.
--   finance_data_protection_keys  The Finance site's sign-in keys.
--
-- Run this BEFORE publishing the updated e-PINS and the Finance site, because both read these columns.
-- Safe to run again. On MonsterASP run it inside db64557 (no USE line).

ALTER TABLE users MODIFY role ENUM('SuperAdmin','Admin','Office','Finance') NOT NULL DEFAULT 'Office';

SET @has_col := (SELECT COUNT(*) FROM information_schema.COLUMNS
                  WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'supply_items' AND COLUMN_NAME = 'finance_group');
SET @ddl := IF(@has_col = 0, 'ALTER TABLE supply_items ADD COLUMN finance_group ENUM(''Office'',''Other'') NOT NULL DEFAULT ''Office'' AFTER category_id', 'SELECT 1');
PREPARE stmt FROM @ddl; EXECUTE stmt; DEALLOCATE PREPARE stmt;

-- The first guess runs only when the column is new, so a second run doesn't undo Finance's choices
SET @guess := IF(@has_col = 0,
    'UPDATE supply_items s JOIN item_categories c ON c.category_id = s.category_id SET s.finance_group = ''Other''
      WHERE c.category_name IN (''Alcohol or Acetone Based Antiseptics'', ''Cleaning Equipment and Supplies'',
                                ''Perfumes or Colognes or Fragrances'', ''Pesticides or Pest Repellents'')',
    'SELECT 1');
PREPARE stmt FROM @guess; EXECUTE stmt; DEALLOCATE PREPARE stmt;

CREATE TABLE IF NOT EXISTS finance_opening_balances (
    item_id   INT UNSIGNED  NOT NULL,
    as_of     DATE          NOT NULL COMMENT 'balance at the start of this day',
    quantity  INT           NOT NULL,
    amount    DECIMAL(14,2) NOT NULL,
    set_by    INT UNSIGNED  NULL,
    set_at    DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (item_id),
    CONSTRAINT fk_fob_item FOREIGN KEY (item_id) REFERENCES supply_items (item_id) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- The Finance site's own sign-in keys (cookies and form tokens). Kept apart from e-PINS's
-- data_protection_keys, so the two sites never read each other's keys.
CREATE TABLE IF NOT EXISTS finance_data_protection_keys (
    id            INT UNSIGNED NOT NULL AUTO_INCREMENT,
    friendly_name VARCHAR(255) NULL,
    xml_data      TEXT         NOT NULL,
    created_at    DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

INSERT IGNORE INTO schema_migrations (version) VALUES ('022_finance_ledger');
