-- SQL script to fix the orders table schema for online orders
-- This script adds missing columns and updates the OrderType enum
-- Reverted OrderStatus enum to match original burger_system_schema.sql

-- 1. Update orders table
ALTER TABLE `orders` 
    MODIFY COLUMN `OrderType` ENUM('Dine-in', 'Take out', 'Online') NOT NULL DEFAULT 'Dine-in',
    MODIFY COLUMN `OrderStatus` ENUM('Preparing', 'Served', 'Completed', 'Cancelled') NOT NULL DEFAULT 'Preparing',
    ADD COLUMN IF NOT EXISTS `OrderSource` VARCHAR(50) DEFAULT 'POS' AFTER `OrderType`,
    ADD COLUMN IF NOT EXISTS `DeliveryAddress` TEXT AFTER `Remarks`,
    ADD COLUMN IF NOT EXISTS `SpecialRequests` TEXT AFTER `DeliveryAddress`,
    ADD COLUMN IF NOT EXISTS `CreatedDate` DATETIME DEFAULT CURRENT_TIMESTAMP AFTER `SpecialRequestFlag`,
    ADD COLUMN IF NOT EXISTS `UpdatedDate` DATETIME DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP AFTER `CreatedDate`;

-- 2. Ensure indexes for performance
ALTER TABLE `orders` ADD INDEX IF NOT EXISTS `idx_order_source` (`OrderSource`);
ALTER TABLE `orders` ADD INDEX IF NOT EXISTS `idx_order_type` (`OrderType`);

-- 3. Migration: Mark existing orders with CustomerID as potentially Online if they are Take out
-- (Optional, but helps if website was using 'Take out' before)
-- UPDATE orders SET OrderType = 'Online', OrderSource = 'Website' WHERE CustomerID IS NOT NULL AND OrderType = 'Take out' AND OrderDate >= CURDATE();

SELECT 'Orders table schema updated successfully.' AS Status;
