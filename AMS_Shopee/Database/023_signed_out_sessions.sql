-- 023_signed_out_sessions.sql
-- Signing out now really ends the session, on e-PINS, e-SRS and e-LEDGER.
--
-- Before, signing out only deleted the sign-in cookie in that one browser. A copy of the cookie
-- (another browser, a copied browser profile) kept working until it expired: 8 hours, or 7 days
-- with "Keep me signed in". Now every sign-in gets its own session id, and signing out puts that id
-- here. Each site checks this table with the account check it already does every 5 minutes, so a
-- copied cookie stops working within 5 minutes of signing out.
--
--   signed_out_sessions   one row per sign-out, kept until the cookie would have expired anyway
--                         (8 days). The sites delete the old rows themselves.
--
-- The sites keep working if this hasn't been run yet (signing out just works the old way), so it can
-- be run before or after publishing. Safe to run again. On MonsterASP run it inside db64557 (no USE line).

CREATE TABLE IF NOT EXISTS signed_out_sessions (
    session_id CHAR(32) NOT NULL,
    expires_at DATETIME NOT NULL,   -- UTC
    PRIMARY KEY (session_id),
    KEY ix_signed_out_sessions_expires (expires_at)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

INSERT IGNORE INTO schema_migrations (version) VALUES ('023_signed_out_sessions');
