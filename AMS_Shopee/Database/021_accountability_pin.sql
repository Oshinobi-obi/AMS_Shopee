-- 021_accountability_pin.sql
-- This adds a PIN to the check on My accountability in e-SRS. A birthday alone isn't private
-- enough, because officemates and Facebook friends know it.
--
--   AMS still sets only the birthday, in e-PINS > Employees.
--   The first time the person opens My accountability, they enter their birthday and then create
--   their own 6-digit PIN. After that, both the birthday and the PIN are asked every time.
--   I only save the PIN as a one-way hash, so nobody can read it back, not even AMS.
--   If they forget it, AMS clicks Reset PIN in e-PINS and the person creates a new one.
--   Wrong tries share the same counter as the birthday: 5 wrong tries lock it for 15 minutes.
--
-- Run this BEFORE publishing the updated e-SRS and e-PINS, because both read these columns.
-- Safe to run again. On MonsterASP run it inside db64557 (no USE line).

SET @has_col := (SELECT COUNT(*) FROM information_schema.COLUMNS
                  WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'personnel_birthdays' AND COLUMN_NAME = 'pin_hash');
SET @ddl := IF(@has_col = 0, 'ALTER TABLE personnel_birthdays ADD COLUMN pin_hash VARCHAR(200) NULL AFTER birthday_hash', 'SELECT 1');
PREPARE stmt FROM @ddl; EXECUTE stmt; DEALLOCATE PREPARE stmt;

SET @has_col := (SELECT COUNT(*) FROM information_schema.COLUMNS
                  WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'personnel_birthdays' AND COLUMN_NAME = 'pin_set_at');
SET @ddl := IF(@has_col = 0, 'ALTER TABLE personnel_birthdays ADD COLUMN pin_set_at DATETIME NULL COMMENT ''UTC'' AFTER pin_hash', 'SELECT 1');
PREPARE stmt FROM @ddl; EXECUTE stmt; DEALLOCATE PREPARE stmt;

INSERT IGNORE INTO schema_migrations (version) VALUES ('021_accountability_pin');
