-- SQL script to fix the reservation and customer table schemas
-- This script adds missing columns expected by the application code

-- 1. Update reservation table
ALTER TABLE reservation 
    ADD COLUMN IF NOT EXISTS FullName VARCHAR(255) AFTER CustomerID,
    ADD COLUMN IF NOT EXISTS ContactNumber VARCHAR(50) AFTER FullName,
    ADD COLUMN IF NOT EXISTS ReservationType VARCHAR(50) DEFAULT 'Walk-in' AFTER ContactNumber,
    ADD COLUMN IF NOT EXISTS EventType VARCHAR(50) DEFAULT 'General' AFTER ReservationType,
    ADD COLUMN IF NOT EXISTS NumberOfGuests INT DEFAULT 1 AFTER ReservationTime,
    ADD COLUMN IF NOT EXISTS ProductSelection TEXT AFTER NumberOfGuests,
    ADD COLUMN IF NOT EXISTS DeliveryAddress TEXT AFTER ProductSelection,
    ADD COLUMN IF NOT EXISTS DeliveryOption VARCHAR(50) DEFAULT 'Pickup' AFTER DeliveryAddress;

-- Consolidate NumberOfCustomers into NumberOfGuests
-- We use a safe check to see if NumberOfCustomers exists before trying to use it
-- This prevents the "#1054 - Unknown column" error if the script is run multiple times
SET @column_exists = (SELECT COUNT(*) FROM information_schema.columns WHERE table_name = 'reservation' AND column_name = 'NumberOfCustomers' AND table_schema = DATABASE());

-- Safe Update
SET @update_sql = IF(@column_exists > 0, 'UPDATE reservation SET NumberOfGuests = NumberOfCustomers WHERE (NumberOfGuests = 1 OR NumberOfGuests = 0) AND NumberOfCustomers > 0', 'SELECT "Data already consolidated" AS Status');
PREPARE stmt1 FROM @update_sql;
EXECUTE stmt1;
DEALLOCATE PREPARE stmt1;

-- Safe Drop
SET @drop_sql = IF(@column_exists > 0, 'ALTER TABLE reservation DROP COLUMN NumberOfCustomers', 'SELECT "Column already dropped" AS Status');
PREPARE stmt2 FROM @drop_sql;
EXECUTE stmt2;
DEALLOCATE PREPARE stmt2;

-- 2. Update customer table
ALTER TABLE customer
    ADD COLUMN IF NOT EXISTS AccountStatus VARCHAR(50) DEFAULT 'Active' AFTER CustomerType;

-- 3. Verify indexes
ALTER TABLE reservation ADD INDEX IF NOT EXISTS idx_reservation_date (ReservationDate);
ALTER TABLE reservation ADD INDEX IF NOT EXISTS idx_reservation_status (ReservationStatus);

SELECT 'Database schema updated successfully.' AS Status;
