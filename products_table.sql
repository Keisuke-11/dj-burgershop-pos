-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1:3306
-- Generation Time: May 08, 2026 at 03:50 AM
-- Server version: 10.4.32-MariaDB
-- PHP Version: 8.2.12

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Database: `burger_system`
--

-- --------------------------------------------------------

--
-- Table structure for table `products`
--

CREATE TABLE `products` (
  `ProductID` int(11) NOT NULL,
  `ProductName` varchar(100) NOT NULL,
  `Category` enum('Burgers','Sides','Silog Meals','Drinks') NOT NULL,
  `Description` text DEFAULT NULL,
  `Price` decimal(10,2) NOT NULL,
  `Availability` enum('Available','Not Available') NOT NULL DEFAULT 'Available',
  `ServingSize` enum('Regular','Large') DEFAULT NULL,
  `DateAdded` datetime NOT NULL DEFAULT current_timestamp(),
  `LastUpdated` datetime NOT NULL DEFAULT current_timestamp() ON UPDATE current_timestamp(),
  `Notes` varchar(255) DEFAULT NULL,
  `PopularityTag` enum('Best Seller','Regular') NOT NULL DEFAULT 'Regular',
  `MealTime` enum('Breakfast','Lunch','Dinner','All Day') DEFAULT NULL,
  `OrderCount` int(10) NOT NULL DEFAULT 0,
  `Image` varchar(255) DEFAULT NULL,
  `SpicyLevel` enum('Mild','Medium','Hot','None') NOT NULL DEFAULT 'None'
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `products`
--

INSERT INTO `products` (`ProductID`, `ProductName`, `Category`, `Description`, `Price`, `Availability`, `ServingSize`, `DateAdded`, `LastUpdated`, `Notes`, `PopularityTag`, `MealTime`, `OrderCount`, `Image`, `SpicyLevel`) VALUES
(1, 'DJ Classic Burger', 'Burgers', 'Juicy beef patty with lettuce, tomato, and house sauce', 149.00, 'Available', 'Regular', '2024-01-10 08:00:00', '2026-05-08 09:38:40', NULL, 'Best Seller', 'All Day', 320, 'djclassic.jpg', 'None'),
(2, 'Double Smash Burger', 'Burgers', 'Two smashed beef patties with cheddar and caramelized onions', 199.00, 'Available', 'Large', '2024-01-10 08:00:00', '2026-05-08 09:38:40', 'Customer favorite', 'Best Seller', 'All Day', 210, 'doublesmash.jpg', 'None'),
(3, 'Spicy Inferno Burger', 'Burgers', 'Crispy fried chicken with ghost pepper sauce', 169.00, 'Available', 'Regular', '2024-01-15 08:00:00', '2026-05-08 09:38:40', 'Very spicy — diner advisory', 'Best Seller', 'All Day', 180, 'spicyinferno.jpg', 'Hot'),
(4, 'BBQ Bacon Burger', 'Burgers', 'Beef patty with crispy bacon, BBQ sauce, and pickles', 179.00, 'Available', 'Regular', '2024-01-15 08:00:00', '2026-05-08 09:38:40', NULL, 'Regular', 'Lunch', 145, 'bbqbacon.jpg', 'Mild'),
(5, 'Mushroom Swiss Burger', 'Burgers', 'Beef patty topped with sautéed mushrooms and Swiss cheese', 189.00, 'Available', 'Regular', '2024-02-01 08:00:00', '2026-05-08 09:38:40', NULL, 'Regular', 'All Day', 90, 'mushroomswiss.jpg', 'None'),
(6, 'Crispy Chicken Sandwich', 'Sides', 'Crispy fried chicken breast in a toasted brioche bun', 159.00, 'Available', 'Regular', '2024-02-01 08:00:00', '2026-05-08 09:38:41', NULL, 'Best Seller', 'All Day', 260, 'crispychicken.jpg', 'None'),
(7, 'Loaded Nachos', 'Sides', 'Tortilla chips topped with cheese sauce, jalapeños, and salsa', 99.00, 'Available', 'Regular', '2024-02-10 08:00:00', '2026-05-08 09:38:41', 'Good for sharing', 'Best Seller', 'All Day', 195, 'loadednachos.jpg', 'Medium'),
(8, 'Mozzarella Sticks', 'Sides', 'Fried mozzarella sticks served with marinara dipping sauce', 89.00, 'Available', 'Regular', '2024-02-10 08:00:00', '2026-05-08 09:38:41', NULL, 'Regular', 'All Day', 120, 'mozzarella.jpg', 'None'),
(9, 'Onion Rings', 'Sides', 'Golden fried onion rings with ranch dipping sauce', 79.00, 'Available', 'Regular', '2024-02-15 08:00:00', '2026-05-08 09:38:41', NULL, 'Regular', 'All Day', 98, 'onionrings.jpg', 'None'),
(10, 'Tapsilog', 'Silog Meals', 'Tapsi with itlog', 89.00, 'Available', 'Regular', '2024-03-01 08:00:00', '2026-05-08 09:39:27', 'Made to order — 10 min wait', 'Best Seller', 'All Day', 150, 'lavacake.jpg', 'None'),
(11, 'Porksilog', 'Silog Meals', 'Two scoops of creamy vanilla ice cream', 59.00, 'Available', 'Regular', '2024-03-01 08:00:00', '2026-05-08 09:39:42', NULL, 'Regular', 'All Day', 80, 'icecream.jpg', 'None'),
(12, 'Chicksilog', 'Silog Meals', 'Chicken with Itlog', 69.00, 'Available', 'Large', '2024-01-10 08:00:00', '2026-05-08 09:40:05', 'Bottomless for dine-in only', 'Best Seller', 'All Day', 410, 'icedtea.jpg', 'None'),
(13, 'Fresh Lemonade', 'Drinks', 'Freshly squeezed lemonade with a hint of mint', 59.00, 'Available', 'Regular', '2024-01-10 08:00:00', '2026-05-08 09:38:41', NULL, 'Regular', 'All Day', 175, 'lemonade.jpg', 'None'),
(14, 'Salted Caramel Shake', 'Drinks', 'Thick milkshake with salted caramel drizzle', 99.00, 'Available', 'Large', '2024-03-15 08:00:00', '2026-05-08 09:38:41', NULL, 'Regular', 'All Day', 110, 'caramelshake.jpg', 'None'),
(15, 'Buffalo Wings (6pcs)', 'Drinks', '6-piece crispy chicken wings tossed in buffalo sauce', 119.00, 'Available', 'Regular', '2024-04-01 08:00:00', '2026-05-08 09:38:41', NULL, 'Best Seller', 'All Day', 230, 'buffalowings.jpg', 'Medium');

--
-- Indexes for dumped tables
--

--
-- Indexes for table `products`
--
ALTER TABLE `products`
  ADD PRIMARY KEY (`ProductID`);

--
-- AUTO_INCREMENT for dumped tables
--

--
-- AUTO_INCREMENT for table `products`
--
ALTER TABLE `products`
  MODIFY `ProductID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=16;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
