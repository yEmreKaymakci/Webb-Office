-- ============================================================
--  Webb Office — MySQL Database Initialization Script
--  Run this script once to set up the database and table.
-- ============================================================

-- 1. Create the database (if it doesn't exist)
CREATE DATABASE IF NOT EXISTS WebbOfficeDB
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_unicode_ci;

-- 2. Select the database
USE WebbOfficeDB;

-- 3. Create the SavedDocuments table
CREATE TABLE IF NOT EXISTS SavedDocuments (
    id       INT           NOT NULL AUTO_INCREMENT,
    datetime DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
    data     JSON          NOT NULL,
    PRIMARY KEY (id)
) ENGINE=InnoDB
  DEFAULT CHARSET=utf8mb4
  COLLATE=utf8mb4_unicode_ci;

-- ============================================================
--  Sample verification query
-- ============================================================
-- SELECT * FROM SavedDocuments ORDER BY datetime DESC LIMIT 10;
