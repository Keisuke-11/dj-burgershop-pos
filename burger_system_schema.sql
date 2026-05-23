-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1:3306
-- Generation Time: May 08, 2026 at 06:08 PM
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
-- Table structure for table `activity_logs`
--

CREATE TABLE `activity_logs` (
  `LogID` int(11) NOT NULL,
  `UserType` enum('Admin','Staff','Customer') NOT NULL,
  `UserID` int(11) DEFAULT NULL,
  `Username` varchar(100) DEFAULT NULL,
  `Action` varchar(255) NOT NULL,
  `ActionCategory` enum('Login','Logout','Order','Reservation','Payment','Inventory','Product','User Management','Report','System') NOT NULL,
  `Description` text DEFAULT NULL,
  `SourceSystem` enum('POS','Website','Admin Panel') NOT NULL,
  `ReferenceID` varchar(50) DEFAULT NULL,
  `ReferenceTable` varchar(100) DEFAULT NULL,
  `OldValue` text DEFAULT NULL,
  `NewValue` text DEFAULT NULL,
  `Status` enum('Success','Failed','Warning') DEFAULT 'Success',
  `SessionID` varchar(100) DEFAULT NULL,
  `Timestamp` datetime NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `activity_logs`
--

INSERT INTO `activity_logs` (`LogID`, `UserType`, `UserID`, `Username`, `Action`, `ActionCategory`, `Description`, `SourceSystem`, `ReferenceID`, `ReferenceTable`, `OldValue`, `NewValue`, `Status`, `SessionID`, `Timestamp`) VALUES
(1, 'Staff', 29, 'Juan dela Cruz', 'User Login', 'Login', 'Juan dela Cruz logged into POS', 'POS', NULL, NULL, NULL, NULL, 'Success', NULL, '2026-05-08 11:38:07'),
(2, 'Staff', 29, 'Juan dela Cruz', 'User Login', 'Login', 'Juan dela Cruz logged into POS', 'POS', NULL, NULL, NULL, NULL, 'Success', NULL, '2026-05-08 12:08:55'),
(3, 'Staff', 29, 'Juan dela Cruz', 'User Login', 'Login', 'Juan dela Cruz logged into POS', 'POS', NULL, NULL, NULL, NULL, 'Success', NULL, '2026-05-08 12:11:55'),
(4, 'Staff', 29, 'Juan dela Cruz', 'User Login', 'Login', 'Juan dela Cruz logged into POS', 'POS', NULL, NULL, NULL, NULL, 'Success', NULL, '2026-05-08 13:42:02'),
(5, 'Staff', 29, 'Juan dela Cruz', 'User Login', 'Login', 'Juan dela Cruz logged into POS', 'POS', NULL, NULL, NULL, NULL, 'Success', NULL, '2026-05-08 13:54:50'),
(6, 'Staff', 29, 'Juan dela Cruz', 'User Login', 'Login', 'Juan dela Cruz logged into POS', 'POS', NULL, NULL, NULL, NULL, 'Success', NULL, '2026-05-08 14:13:06'),
(7, 'Staff', 29, 'Juan dela Cruz', 'User Login', 'Login', 'Juan dela Cruz logged into POS', 'POS', NULL, NULL, NULL, NULL, 'Success', NULL, '2026-05-08 14:31:45'),
(8, 'Staff', 29, 'Juan dela Cruz', 'User Login', 'Login', 'Juan dela Cruz logged into POS', 'POS', NULL, NULL, NULL, NULL, 'Success', NULL, '2026-05-08 16:43:29'),
(9, 'Staff', 29, 'Juan dela Cruz', 'User Login', 'Login', 'Juan dela Cruz logged into POS', 'POS', NULL, NULL, NULL, NULL, 'Success', NULL, '2026-05-08 16:45:41'),
(10, 'Staff', 29, 'Juan dela Cruz', 'User Login', 'Login', 'Juan dela Cruz logged into POS', 'POS', NULL, NULL, NULL, NULL, 'Success', NULL, '2026-05-08 17:23:31'),
(11, 'Staff', 29, 'Juan dela Cruz', 'User Login', 'Login', 'Juan dela Cruz logged into POS', 'POS', NULL, NULL, NULL, NULL, 'Success', NULL, '2026-05-08 18:34:20'),
(12, 'Customer', 18, 'Kevin Durant', 'Order Placed', 'Order', 'Customer placed a Pickup order with total amount: ₱308.00', 'Website', '18', 'orders', NULL, '{\"order_id\":18,\"total_amount\":\"308.00\",\"order_type\":\"Pickup\"}', 'Success', NULL, '2026-05-08 18:36:23'),
(13, 'Staff', 29, 'Juan dela Cruz', 'User Login', 'Login', 'Juan dela Cruz logged into POS', 'POS', NULL, NULL, NULL, NULL, 'Success', NULL, '2026-05-08 20:25:46'),
(14, 'Staff', 29, 'Juan dela Cruz', 'User Login', 'Login', 'Juan dela Cruz logged into POS', 'POS', NULL, NULL, NULL, NULL, 'Success', NULL, '2026-05-08 21:01:04'),
(15, 'Staff', 29, 'Juan dela Cruz', 'User Login', 'Login', 'Juan dela Cruz logged into POS', 'POS', NULL, NULL, NULL, NULL, 'Success', NULL, '2026-05-08 21:18:36'),
(16, 'Staff', 29, 'Juan dela Cruz', 'User Login', 'Login', 'Juan dela Cruz logged into POS', 'POS', NULL, NULL, NULL, NULL, 'Success', NULL, '2026-05-08 21:21:24'),
(17, 'Staff', 29, 'Juan dela Cruz', 'Order Cancelled', 'Order', 'Cancelled order in progress (1 items, Total: ₱89.00)', 'POS', NULL, NULL, NULL, NULL, 'Success', NULL, '2026-05-08 21:30:50'),
(18, 'Staff', 29, 'Juan dela Cruz', 'User Login', 'Login', 'Juan dela Cruz logged into POS', 'POS', NULL, NULL, NULL, NULL, 'Success', NULL, '2026-05-08 21:33:06'),
(19, 'Staff', 29, 'Juan dela Cruz', 'User Login', 'Login', 'Juan dela Cruz logged into POS', 'POS', NULL, NULL, NULL, NULL, 'Success', NULL, '2026-05-08 21:46:13'),
(20, 'Staff', 29, 'Juan dela Cruz', 'User Login', 'Login', 'Juan dela Cruz logged into POS', 'POS', NULL, NULL, NULL, NULL, 'Success', NULL, '2026-05-08 23:08:05'),
(21, 'Staff', 29, 'Juan dela Cruz', 'User Login', 'Login', 'Juan dela Cruz logged into POS', 'POS', NULL, NULL, NULL, NULL, 'Success', NULL, '2026-05-08 23:16:24'),
(22, 'Staff', 29, 'Juan dela Cruz', 'User Login', 'Login', 'Juan dela Cruz logged into POS', 'POS', NULL, NULL, NULL, NULL, 'Success', NULL, '2026-05-08 23:31:16'),
(23, 'Staff', 29, 'Juan dela Cruz', 'User Login', 'Login', 'Juan dela Cruz logged into POS', 'POS', NULL, NULL, NULL, NULL, 'Success', NULL, '2026-05-08 23:34:38'),
(24, 'Staff', 29, 'Juan dela Cruz', 'User Login', 'Login', 'Juan dela Cruz logged into POS', 'POS', NULL, NULL, NULL, NULL, 'Success', NULL, '2026-05-08 23:44:31'),
(25, 'Staff', 29, 'Juan dela Cruz', 'User Login', 'Login', 'Juan dela Cruz logged into POS', 'POS', NULL, NULL, NULL, NULL, 'Success', NULL, '2026-05-08 23:56:12'),
(26, 'Staff', 29, 'Juan dela Cruz', 'Order Cancelled', 'Order', 'Cancelled order in progress (2 items, Total: ₱158.00)', 'POS', NULL, NULL, NULL, NULL, 'Success', NULL, '2026-05-08 23:56:39'),
(27, 'Staff', 29, 'Juan dela Cruz', 'User Login', 'Login', 'Juan dela Cruz logged into POS', 'POS', NULL, NULL, NULL, NULL, 'Success', NULL, '2026-05-09 00:04:42');

-- --------------------------------------------------------

--
-- Table structure for table `customer`
--

CREATE TABLE `customer` (
  `CustomerID` int(11) NOT NULL,
  `FirstName` varchar(50) NOT NULL,
  `LastName` varchar(50) NOT NULL,
  `Email` varchar(100) DEFAULT NULL,
  `Password` varchar(255) DEFAULT NULL,
  `LastLoginDate` datetime DEFAULT NULL,
  `FeedbackCount` int(5) NOT NULL DEFAULT 0,
  `ContactNumber` varchar(20) DEFAULT NULL,
  `Address` varchar(255) DEFAULT NULL,
  `CustomerType` enum('Walk-in','Reservation') DEFAULT 'Walk-in',
  `AccountStatus` varchar(50) DEFAULT 'Active',
  `CustomerTag` varchar(50) NOT NULL DEFAULT 'New Customer',
  `TotalOrdersCount` int(10) NOT NULL DEFAULT 0,
  `LastTransactionDate` datetime DEFAULT NULL,
  `ReservationCount` int(10) NOT NULL DEFAULT 0,
  `CreatedDate` datetime NOT NULL DEFAULT current_timestamp(),
  `SatisfactionRating` decimal(3,2) NOT NULL DEFAULT 0.00,
  `LastReservationDate` date DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `customer`
--

INSERT INTO `customer` (`CustomerID`, `FirstName`, `LastName`, `Email`, `Password`, `LastLoginDate`, `FeedbackCount`, `ContactNumber`, `Address`, `CustomerType`, `AccountStatus`, `CustomerTag`, `TotalOrdersCount`, `LastTransactionDate`, `ReservationCount`, `CreatedDate`, `SatisfactionRating`, `LastReservationDate`) VALUES
(1, 'Maria', 'Santos', 'maria@gmail.com', 'Maria123', '2025-04-30 10:15:00', 3, '09171234567', 'Blk 4 Lot 2 Sampaguita St., Quezon City', 'Walk-in', 'Active', 'Regular Customer', 12, '2025-04-30 10:15:00', 2, '2024-11-01 08:00:00', 4.50, '2025-03-15'),
(2, 'Jose', 'Reyes', NULL, NULL, '2025-04-28 14:30:00', 1, '09281234568', '123 Rizal Ave., Manila', 'Walk-in', 'Active', 'Regular Customer', 8, '2025-04-28 14:30:00', 0, '2024-12-05 09:00:00', 4.00, NULL),
(3, 'Ana', 'Cruz', NULL, NULL, '2025-04-25 11:00:00', 5, '09391234569', '45 Mabini St., Caloocan City', 'Reservation', 'Active', 'Regular Customer', 20, '2025-04-25 11:00:00', 4, '2024-10-10 07:30:00', 4.80, '2025-04-10'),
(4, 'Carlos', 'Garcia', NULL, NULL, '2025-04-20 09:45:00', 0, '09501234570', '78 Del Pilar St., Pasay City', 'Walk-in', 'Active', 'New Customer', 3, '2025-04-20 09:45:00', 0, '2025-03-01 10:00:00', 3.50, NULL),
(5, 'Rosa', 'Mendoza', NULL, NULL, '2025-04-18 16:00:00', 2, '09611234571', '12 Luna St., Makati City', 'Reservation', 'Active', 'Regular Customer', 15, '2025-04-18 16:00:00', 3, '2024-09-20 08:00:00', 4.20, '2025-04-01'),
(6, 'Miguel', 'Torres', NULL, NULL, '2025-04-15 12:30:00', 1, '09721234572', '99 Bonifacio St., Mandaluyong', 'Walk-in', 'Active', 'New Customer', 5, '2025-04-15 12:30:00', 0, '2025-02-14 09:00:00', 3.80, NULL),
(7, 'Liza', 'Ramos', NULL, NULL, '2025-04-10 08:00:00', 4, '09831234573', '33 Aguinaldo Ave., Cavite City', 'Reservation', 'Active', 'Regular Customer', 18, '2025-04-10 08:00:00', 5, '2024-08-30 07:00:00', 4.90, '2025-04-05'),
(8, 'Ramon', 'Flores', NULL, NULL, '2025-04-08 13:15:00', 0, '09941234574', '21 Katipunan Rd., Quezon City', 'Walk-in', 'Active', 'New Customer', 2, '2025-04-08 13:15:00', 0, '2025-04-01 11:00:00', 0.00, NULL),
(9, 'Elena', 'Villanueva', NULL, NULL, '2025-04-05 17:45:00', 2, '09051234575', '55 Shaw Blvd., Mandaluyong', 'Walk-in', 'Active', 'Regular Customer', 9, '2025-04-05 17:45:00', 1, '2024-11-11 08:30:00', 4.10, '2025-02-20'),
(10, 'Danilo', 'Aquino', NULL, NULL, '2025-03-30 10:00:00', 3, '09161234576', '8 EDSA, Pasig City', 'Reservation', 'Active', 'Regular Customer', 11, '2025-03-30 10:00:00', 2, '2024-07-07 09:00:00', 4.60, '2025-03-20'),
(11, 'Patricia', 'Bautista', NULL, NULL, '2025-03-25 14:00:00', 1, '09271234577', '67 Taft Ave., Manila', 'Walk-in', 'Active', 'New Customer', 4, '2025-03-25 14:00:00', 0, '2025-01-15 10:30:00', 3.70, NULL),
(12, 'Roberto', 'Dela Cruz', NULL, NULL, '2025-03-20 09:30:00', 0, '09381234578', '14 Commonwealth Ave., Quezon City', 'Walk-in', 'Active', 'New Customer', 1, '2025-03-20 09:30:00', 0, '2025-03-15 08:00:00', 0.00, NULL),
(13, 'Gloria', 'Pascual', NULL, NULL, '2025-03-15 15:00:00', 6, '09491234579', '30 Aurora Blvd., Quezon City', 'Reservation', 'Active', 'Regular Customer', 25, '2025-03-15 15:00:00', 6, '2024-06-01 07:30:00', 4.95, '2025-03-10'),
(14, 'Fernando', 'Castillo', NULL, NULL, '2025-03-10 11:00:00', 1, '09601234580', '77 España St., Sampaloc, Manila', 'Walk-in', 'Active', 'Regular Customer', 7, '2025-03-10 11:00:00', 0, '2024-12-20 09:00:00', 4.30, NULL),
(15, 'Josephine', 'Navarro', NULL, NULL, '2025-03-05 08:45:00', 2, '09711234581', '5 Mayon St., Quezon City', 'Reservation', 'Active', 'Regular Customer', 13, '2025-03-05 08:45:00', 3, '2024-05-18 08:00:00', 4.40, '2025-02-25'),
(16, 'Lebron', 'James', 'lebronjames@gmail.com', '$2y$12$OkDEzQrfzl7AjK92b4eJ2OX8fkY5TkMSdeuQBmOCudKfekjwvxSwm', NULL, 0, '09886545589', NULL, 'Reservation', 'Active', 'New Customer', 0, '2026-05-07 15:33:10', 1, '2026-05-06 19:47:39', 0.00, NULL),
(17, 'Keldon', 'Johnson Jr.', 'keldon@gmail.com', '$2y$12$URgMdH3vimy8QfqbY49Tfed7chyHesvbJzvLXPOtlQwRqMdRVd0jO', '2026-05-07 19:58:48', 0, '09886545555', NULL, 'Reservation', 'Active', 'New Customer', 0, '2026-05-07 20:01:59', 2, '2026-05-07 16:25:03', 0.00, NULL),
(18, 'Kevin', 'Durant', 'kd@gmail.com', '$2y$12$ZinjY9YolOm3P0JtUSk/j.Pfgiz1gsKu9nDHTyQsE2Z3ANzSQ1SCy', NULL, 0, '09886545444', NULL, 'Reservation', 'Active', 'New Customer', 2, '2026-05-08 18:36:23', 0, '2026-05-07 20:11:23', 0.00, NULL),
(19, 'Chris', 'Paul', '', NULL, NULL, 0, '09887865555', NULL, 'Walk-in', 'Active', 'New Customer', 0, NULL, 0, '2026-05-08 23:08:57', 0.00, NULL),
(20, 'Luka', 'Doncic', '', NULL, NULL, 0, '09876665453', NULL, 'Walk-in', 'Active', 'New Customer', 0, NULL, 0, '2026-05-08 23:45:43', 0.00, NULL),
(21, 'Nikola', 'Jokic', '', NULL, NULL, 0, '09783213333', NULL, 'Walk-in', 'Active', 'New Customer', 0, NULL, 0, '2026-05-09 00:05:56', 0.00, NULL);

-- --------------------------------------------------------

--
-- Table structure for table `customer_feedback`
--

CREATE TABLE `customer_feedback` (
  `FeedbackID` int(11) NOT NULL,
  `CustomerID` int(11) NOT NULL,
  `OrderID` int(11) DEFAULT NULL,
  `ReservationID` int(11) DEFAULT NULL,
  `FeedbackType` enum('Order','Reservation','General') NOT NULL DEFAULT 'General',
  `OverallRating` int(11) NOT NULL,
  `FoodTasteRating` int(11) DEFAULT NULL,
  `PortionSizeRating` int(11) DEFAULT NULL,
  `ServiceRating` int(11) DEFAULT NULL,
  `AmbienceRating` int(11) DEFAULT NULL,
  `CleanlinessRating` int(11) DEFAULT NULL,
  `FoodTasteComment` text DEFAULT NULL,
  `PortionSizeComment` text DEFAULT NULL,
  `ServiceComment` text DEFAULT NULL,
  `AmbienceComment` text DEFAULT NULL,
  `CleanlinessComment` text DEFAULT NULL,
  `ReviewMessage` text DEFAULT NULL,
  `IsAnonymous` tinyint(1) NOT NULL DEFAULT 0,
  `Status` enum('Pending','Approved','Rejected') NOT NULL DEFAULT 'Pending',
  `CreatedDate` datetime NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `customer_feedback`
--

INSERT INTO `customer_feedback` (`FeedbackID`, `CustomerID`, `OrderID`, `ReservationID`, `FeedbackType`, `OverallRating`, `FoodTasteRating`, `PortionSizeRating`, `ServiceRating`, `AmbienceRating`, `CleanlinessRating`, `FoodTasteComment`, `PortionSizeComment`, `ServiceComment`, `AmbienceComment`, `CleanlinessComment`, `ReviewMessage`, `IsAnonymous`, `Status`, `CreatedDate`) VALUES
(1, 16, NULL, NULL, 'General', 4, 4, NULL, NULL, NULL, NULL, 'Masarap', 'Malaki', 'Mabait', 'Maayos', 'Malinis', 'Ayos naman', 0, 'Approved', '2026-05-07 12:24:06');

-- --------------------------------------------------------

--
-- Table structure for table `employee`
--

CREATE TABLE `employee` (
  `EmployeeID` int(11) NOT NULL,
  `FirstName` varchar(50) NOT NULL,
  `LastName` varchar(50) NOT NULL,
  `Gender` enum('Male','Female','Other') DEFAULT NULL,
  `DateOfBirth` date DEFAULT NULL,
  `ContactNumber` varchar(20) DEFAULT NULL,
  `Email` varchar(100) DEFAULT NULL,
  `Address` varchar(255) DEFAULT NULL,
  `HireDate` date NOT NULL,
  `Position` varchar(50) NOT NULL,
  `MaritalStatus` enum('Single','Married','Separated','Divorced','Widowed') NOT NULL DEFAULT 'Single',
  `EmploymentStatus` enum('Active','On Leave','Resigned') NOT NULL DEFAULT 'Active',
  `EmploymentType` enum('Full-time','Part-time','Contract') NOT NULL DEFAULT 'Full-time',
  `EmergencyContact` varchar(100) DEFAULT NULL,
  `WorkShift` enum('Morning','Evening','Split') DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `employee`
--

INSERT INTO `employee` (`EmployeeID`, `FirstName`, `LastName`, `Gender`, `DateOfBirth`, `ContactNumber`, `Email`, `Address`, `HireDate`, `Position`, `MaritalStatus`, `EmploymentStatus`, `EmploymentType`, `EmergencyContact`, `WorkShift`) VALUES
(1, 'Kenneth', 'Villagen', 'Male', '1998-03-12', '09171110001', 'kenneth.villagen@djsburger.com', 'Blk 1 Lot 5 Bayan St., Quezon City', '2022-01-10', 'Administrator', 'Single', 'Active', 'Full-time', 'Ivan Villagen - 09171110099', 'Morning'),
(2, 'Sarah', 'Manalo', 'Female', '2000-06-25', '09281110002', 'sarah.manalo@djsburger.com', '23 Laging Handa St., Quezon City', '2022-03-15', 'Cashier', 'Single', 'Active', 'Full-time', 'Mark Manalo - 09281110088', 'Morning'),
(3, 'Jason', 'Ocampo', 'Male', '1999-11-08', '09391110003', 'jason.ocampo@djsburger.com', '10 Bohol Ave., Quezon City', '2022-05-20', 'Cook', 'Single', 'Active', 'Full-time', 'Linda Ocampo - 09391110077', 'Morning'),
(4, 'Maricel', 'Espinosa', 'Female', '2001-02-14', '09501110004', 'maricel.espinosa@djsburger.com', '88 P. Tuazon Blvd., Cubao, Quezon City', '2023-01-05', 'Waitstaff', 'Single', 'Active', 'Part-time', 'Juan Espinosa - 09501110066', 'Evening'),
(5, 'Ronaldo', 'Delos Reyes', 'Male', '1997-08-30', '09611110005', 'ronaldo.delosreyes@djsburger.com', '45 Gen. Luna St., Pasig City', '2021-11-01', 'Cook', 'Married', 'Active', 'Full-time', 'Cynthia Delos Reyes - 09611110055', 'Morning'),
(6, 'Abegail', 'Fernandez', 'Female', '2002-05-19', '09721110006', 'abegail.fernandez@djsburger.com', '7 Kamias Rd., Quezon City', '2023-06-10', 'Waitstaff', 'Single', 'Active', 'Part-time', 'Raul Fernandez - 09721110044', 'Split'),
(7, 'Marco', 'Lim', 'Male', '1995-12-01', '09831110007', 'marco.lim@djsburger.com', '200 Scout Tuason St., Quezon City', '2020-08-15', 'Supervisor', 'Married', 'Active', 'Full-time', 'Teresa Lim - 09831110033', 'Morning'),
(8, 'Clarissa', 'Tan', 'Female', '2000-09-22', '09941110008', 'clarissa.tan@djsburger.com', '11 Maginhawa St., Quezon City', '2023-09-01', 'Cashier', 'Single', 'Active', 'Full-time', 'Benito Tan - 09941110022', 'Evening'),
(9, 'Eduardo', 'Pascua', 'Male', '1996-04-17', '09051110009', 'eduardo.pascua@djsburger.com', '56 Maliksi St., Caloocan City', '2022-07-20', 'Delivery Rider', 'Single', 'On Leave', 'Full-time', 'Nena Pascua - 09051110011', 'Evening'),
(10, 'Sophia', 'Aguilar', 'Female', '2003-01-30', '09161110010', 'sophia.aguilar@djsburger.com', '3 Sikatuna Village, Quezon City', '2024-02-01', 'Waitstaff', 'Single', 'Active', 'Part-time', 'Renato Aguilar - 09161110000', 'Split');

-- --------------------------------------------------------

--
-- Table structure for table `employeeattendance`
--

CREATE TABLE `employeeattendance` (
  `AttendanceID` int(11) NOT NULL,
  `EmployeeID` int(11) NOT NULL,
  `Date` date NOT NULL,
  `TimeIn` time DEFAULT NULL,
  `TimeOut` time DEFAULT NULL,
  `Status` enum('Present','Absent','Late','On Leave') NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `employeeattendance`
--

INSERT INTO `employeeattendance` (`AttendanceID`, `EmployeeID`, `Date`, `TimeIn`, `TimeOut`, `Status`) VALUES
(1, 1, '2025-04-28', '08:02:00', '17:05:00', 'Present'),
(2, 2, '2025-04-28', '07:58:00', '17:00:00', 'Present'),
(3, 3, '2025-04-28', '08:10:00', '17:15:00', 'Present'),
(4, 4, '2025-04-28', '14:00:00', '22:00:00', 'Present'),
(5, 5, '2025-04-28', '08:00:00', '17:00:00', 'Present'),
(6, 6, '2025-04-28', '08:30:00', '17:00:00', 'Late'),
(7, 7, '2025-04-28', '07:55:00', '17:00:00', 'Present'),
(8, 8, '2025-04-28', '14:05:00', '22:00:00', 'Present'),
(9, 9, '2025-04-28', NULL, NULL, 'On Leave'),
(10, 10, '2025-04-28', '07:50:00', '14:30:00', 'Present'),
(11, 1, '2025-04-29', '08:01:00', '17:03:00', 'Present'),
(12, 2, '2025-04-29', '08:00:00', '17:00:00', 'Present'),
(13, 3, '2025-04-29', '08:05:00', '17:10:00', 'Present'),
(14, 4, '2025-04-29', '14:00:00', '22:00:00', 'Present'),
(15, 5, '2025-04-29', NULL, NULL, 'Absent'),
(16, 6, '2025-04-29', '08:00:00', '17:00:00', 'Present'),
(17, 7, '2025-04-29', '07:58:00', '17:00:00', 'Present'),
(18, 8, '2025-04-29', '14:00:00', '22:05:00', 'Present'),
(19, 9, '2025-04-29', NULL, NULL, 'On Leave'),
(20, 10, '2025-04-29', '09:00:00', '15:00:00', 'Late'),
(21, 1, '2026-05-08', '13:41:58', NULL, 'Present'),
(22, 1, '2026-05-09', '00:04:41', NULL, 'Present');

-- --------------------------------------------------------

--
-- Table structure for table `ingredients`
--

CREATE TABLE `ingredients` (
  `IngredientID` int(11) NOT NULL,
  `IngredientName` varchar(100) NOT NULL,
  `Category` varchar(50) DEFAULT NULL,
  `UnitType` varchar(20) NOT NULL,
  `StockQuantity` decimal(12,3) NOT NULL DEFAULT 0.000,
  `ReorderLevel` decimal(12,3) NOT NULL DEFAULT 0.000,
  `UnitCost` decimal(12,2) NOT NULL DEFAULT 0.00,
  `Status` enum('Active','Inactive') NOT NULL DEFAULT 'Active',
  `CreatedDate` datetime NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `ingredients`
--

INSERT INTO `ingredients` (`IngredientID`, `IngredientName`, `Category`, `UnitType`, `StockQuantity`, `ReorderLevel`, `UnitCost`, `Status`, `CreatedDate`) VALUES
(1, 'Beef Patty', 'Meat', 'pcs', 150.000, 30.000, 45.00, 'Active', '2026-05-08 17:07:40'),
(2, 'Chicken Breast', 'Meat', 'pcs', 120.000, 25.000, 38.00, 'Active', '2026-05-08 17:07:40'),
(3, 'Bacon', 'Meat', 'pcs', 80.000, 20.000, 25.00, 'Active', '2026-05-08 17:07:40'),
(4, 'Cheddar Cheese', 'Dairy', 'pcs', 100.000, 20.000, 12.00, 'Active', '2026-05-08 17:07:40'),
(5, 'Swiss Cheese', 'Dairy', 'pcs', 60.000, 15.000, 14.00, 'Active', '2026-05-08 17:07:40'),
(6, 'Brioche Bun', 'Bread', 'pcs', 200.000, 50.000, 8.00, 'Active', '2026-05-08 17:07:40'),
(7, 'Lettuce', 'Vegetables', 'pcs', 90.000, 20.000, 3.00, 'Active', '2026-05-08 17:07:40'),
(8, 'Tomato', 'Vegetables', 'pcs', 80.000, 20.000, 4.00, 'Active', '2026-05-08 17:07:40'),
(9, 'Caramelized Onions', 'Vegetables', 'kg', 10.000, 2.000, 15.00, 'Active', '2026-05-08 17:07:40'),
(10, 'Sauteed Mushrooms', 'Vegetables', 'kg', 8.000, 2.000, 20.00, 'Active', '2026-05-08 17:07:40'),
(11, 'House Sauce', 'Condiments', 'ml', 5000.000, 500.000, 0.05, 'Active', '2026-05-08 17:07:40'),
(12, 'BBQ Sauce', 'Condiments', 'ml', 4000.000, 500.000, 0.04, 'Active', '2026-05-08 17:07:40'),
(13, 'Ghost Pepper Sauce', 'Condiments', 'ml', 2000.000, 300.000, 0.08, 'Active', '2026-05-08 17:07:40'),
(14, 'Tortilla Chips', 'Dry Goods', 'kg', 15.000, 3.000, 30.00, 'Active', '2026-05-08 17:07:40'),
(15, 'Mozzarella', 'Dairy', 'kg', 10.000, 2.000, 55.00, 'Active', '2026-05-08 17:07:40'),
(16, 'Onion Rings', 'Vegetables', 'pcs', 200.000, 50.000, 5.00, 'Active', '2026-05-08 17:07:40'),
(17, 'Buffalo Sauce', 'Condiments', 'ml', 3000.000, 400.000, 0.06, 'Active', '2026-05-08 17:07:40'),
(18, 'Garlic Rice', 'Rice', 'cups', 100.000, 20.000, 10.00, 'Active', '2026-05-08 17:07:40'),
(19, 'Egg', 'Dairy', 'pcs', 150.000, 30.000, 6.00, 'Active', '2026-05-08 17:07:40'),
(20, 'Beef Tapa', 'Meat', 'pcs', 80.000, 15.000, 50.00, 'Active', '2026-05-08 17:07:40'),
(21, 'Longganisa', 'Meat', 'pcs', 70.000, 15.000, 35.00, 'Active', '2026-05-08 17:07:40'),
(22, 'Iced Tea Powder', 'Beverages', 'kg', 5.000, 1.000, 80.00, 'Active', '2026-05-08 17:07:40'),
(23, 'Lemon', 'Fruits', 'pcs', 100.000, 20.000, 5.00, 'Active', '2026-05-08 17:07:40'),
(24, 'Caramel Syrup', 'Condiments', 'ml', 3000.000, 500.000, 0.07, 'Active', '2026-05-08 17:07:40'),
(25, 'Milk', 'Dairy', 'ml', 10000.000, 1000.000, 0.03, 'Active', '2026-05-08 17:07:40');

-- --------------------------------------------------------

--
-- Table structure for table `inventory`
--

CREATE TABLE `inventory` (
  `InventoryID` int(11) NOT NULL,
  `ProductID` int(11) NOT NULL,
  `StockQuantity` int(11) NOT NULL DEFAULT 0,
  `ReorderLevel` int(11) NOT NULL DEFAULT 10,
  `UnitType` varchar(50) DEFAULT NULL,
  `LastRestockedDate` datetime DEFAULT NULL,
  `ExpirationDate` date DEFAULT NULL,
  `SupplierID` int(11) DEFAULT NULL,
  `Remarks` varchar(255) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `inventory`
--

INSERT INTO `inventory` (`InventoryID`, `ProductID`, `StockQuantity`, `ReorderLevel`, `UnitType`, `LastRestockedDate`, `ExpirationDate`, `SupplierID`, `Remarks`) VALUES
(1, 1, 85, 20, 'piece', '2025-04-28 08:00:00', '2025-05-05', 1, NULL),
(2, 2, 60, 15, 'piece', '2025-04-28 08:00:00', '2025-05-05', 1, NULL),
(3, 3, 70, 20, 'piece', '2025-04-28 08:00:00', '2025-05-05', 1, 'Check spice sauce stock weekly'),
(4, 4, 55, 15, 'piece', '2025-04-27 08:00:00', '2025-05-04', 1, NULL),
(5, 5, 40, 10, 'piece', '2025-04-27 08:00:00', '2025-05-04', 1, NULL),
(6, 6, 75, 20, 'piece', '2025-04-28 08:00:00', '2025-05-05', 1, NULL),
(7, 7, 50, 15, 'pack', '2025-04-26 08:00:00', '2025-05-10', 3, NULL),
(8, 8, 30, 10, 'piece', '2025-04-26 08:00:00', '2025-05-08', 3, NULL),
(9, 9, 45, 15, 'piece', '2025-04-26 08:00:00', '2025-05-08', 3, NULL),
(10, 10, 25, 10, 'piece', '2025-04-25 08:00:00', '2025-05-03', 3, 'Made to order — do not pre-bake'),
(11, 11, 100, 30, 'scoop', '2025-04-25 08:00:00', '2025-05-15', 3, NULL),
(12, 12, 200, 50, 'liter', '2025-04-29 08:00:00', '2025-05-06', 4, 'Bottomless — monitor daily usage'),
(13, 13, 90, 25, 'liter', '2025-04-29 08:00:00', '2025-05-06', 4, NULL),
(14, 14, 60, 20, 'cup', '2025-04-28 08:00:00', '2025-05-04', 4, NULL),
(15, 15, 80, 20, 'piece', '2025-04-27 08:00:00', '2025-05-05', 5, NULL);

-- --------------------------------------------------------

--
-- Table structure for table `inventory_batches`
--

CREATE TABLE `inventory_batches` (
  `BatchID` int(11) NOT NULL,
  `IngredientID` int(11) NOT NULL,
  `BatchNumber` varchar(50) NOT NULL,
  `StockQuantity` decimal(12,3) NOT NULL DEFAULT 0.000,
  `UnitType` varchar(20) NOT NULL,
  `CostPerUnit` decimal(12,2) NOT NULL DEFAULT 0.00,
  `PurchaseDate` date NOT NULL DEFAULT curdate(),
  `ExpirationDate` date DEFAULT NULL,
  `StorageLocation` varchar(100) DEFAULT NULL,
  `BatchStatus` enum('Active','Depleted','Expired','Discarded') NOT NULL DEFAULT 'Active',
  `Notes` text DEFAULT NULL,
  `CreatedDate` datetime NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `inventory_batches`
--

INSERT INTO `inventory_batches` (`BatchID`, `IngredientID`, `BatchNumber`, `StockQuantity`, `UnitType`, `CostPerUnit`, `PurchaseDate`, `ExpirationDate`, `StorageLocation`, `BatchStatus`, `Notes`, `CreatedDate`) VALUES
(1, 1, 'BATCH-001', 150.000, 'pcs', 45.00, '2026-05-01', '2026-05-15', 'Freezer A', 'Active', 'Beef patty stock', '2026-05-08 17:08:34'),
(2, 2, 'BATCH-002', 120.000, 'pcs', 38.00, '2026-05-01', '2026-05-15', 'Freezer A', 'Active', 'Chicken breast stock', '2026-05-08 17:08:34'),
(3, 3, 'BATCH-003', 80.000, 'pcs', 25.00, '2026-05-01', '2026-05-10', 'Freezer B', 'Active', 'Bacon stock', '2026-05-08 17:08:34'),
(4, 4, 'BATCH-004', 100.000, 'pcs', 12.00, '2026-05-01', '2026-05-20', 'Chiller A', 'Active', 'Cheddar stock', '2026-05-08 17:08:34'),
(5, 5, 'BATCH-005', 60.000, 'pcs', 14.00, '2026-05-01', '2026-05-20', 'Chiller A', 'Active', 'Swiss cheese stock', '2026-05-08 17:08:34'),
(6, 6, 'BATCH-006', 200.000, 'pcs', 8.00, '2026-05-03', '2026-05-10', 'Dry Storage', 'Active', 'Brioche buns', '2026-05-08 17:08:34'),
(7, 7, 'BATCH-007', 90.000, 'pcs', 3.00, '2026-05-05', '2026-05-12', 'Chiller B', 'Active', 'Fresh lettuce', '2026-05-08 17:08:34'),
(8, 8, 'BATCH-008', 80.000, 'pcs', 4.00, '2026-05-05', '2026-05-12', 'Chiller B', 'Active', 'Fresh tomatoes', '2026-05-08 17:08:34'),
(9, 18, 'BATCH-009', 96.000, 'cups', 10.00, '2026-05-04', NULL, 'Dry Storage', 'Active', 'Garlic rice supply', '2026-05-08 17:08:34'),
(10, 19, 'BATCH-010', 146.000, 'pcs', 6.00, '2026-05-06', '2026-05-13', 'Chiller A', 'Active', 'Eggs', '2026-05-08 17:08:34'),
(11, 20, 'BATCH-011', 78.000, 'pcs', 50.00, '2026-05-01', '2026-05-10', 'Freezer B', 'Active', 'Beef tapa', '2026-05-08 17:08:34'),
(12, 21, 'BATCH-012', 66.000, 'pcs', 35.00, '2026-05-01', '2026-05-10', 'Freezer B', 'Active', 'Longganisa', '2026-05-08 17:08:34'),
(13, 22, 'BATCH-013', 4.970, 'kg', 80.00, '2026-05-01', '2026-12-31', 'Dry Storage', 'Active', 'Iced tea powder', '2026-05-08 17:08:34'),
(14, 23, 'BATCH-014', 98.000, 'pcs', 5.00, '2026-05-05', '2026-05-15', 'Chiller B', 'Active', 'Fresh lemons', '2026-05-08 17:08:34'),
(15, 25, 'BATCH-015', 10000.000, 'ml', 0.03, '2026-05-06', '2026-05-20', 'Chiller A', 'Active', 'Fresh milk', '2026-05-08 17:08:34');

-- --------------------------------------------------------

--
-- Table structure for table `orderdetails`
--

CREATE TABLE `orderdetails` (
  `OrderDetailID` int(11) NOT NULL,
  `OrderID` int(11) NOT NULL,
  `ProductID` int(11) NOT NULL,
  `Quantity` int(4) NOT NULL,
  `UnitPrice` decimal(10,2) NOT NULL,
  `TotalPrice` decimal(10,2) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `orderdetails`
--

INSERT INTO `orderdetails` (`OrderDetailID`, `OrderID`, `ProductID`, `Quantity`, `UnitPrice`, `TotalPrice`) VALUES
(1, 1, 1, 2, 149.00, 298.00),
(2, 1, 12, 2, 69.00, 138.00),
(3, 1, 7, 1, 99.00, 99.00),
(4, 1, 10, 1, 89.00, 89.00),
(5, 2, 6, 1, 159.00, 159.00),
(6, 2, 13, 1, 59.00, 59.00),
(7, 3, 2, 2, 199.00, 398.00),
(8, 3, 12, 2, 69.00, 138.00),
(9, 3, 7, 1, 99.00, 99.00),
(10, 3, 8, 1, 89.00, 89.00),
(11, 3, 11, 1, 59.00, 59.00),
(12, 3, 13, 1, 59.00, 59.00),
(13, 4, 1, 1, 149.00, 149.00),
(14, 5, 3, 1, 169.00, 169.00),
(15, 5, 12, 2, 69.00, 138.00),
(16, 5, 9, 1, 79.00, 79.00),
(17, 6, 4, 1, 179.00, 179.00),
(18, 6, 13, 1, 59.00, 59.00),
(19, 7, 1, 1, 149.00, 149.00),
(20, 7, 6, 1, 159.00, 159.00),
(21, 7, 15, 1, 119.00, 119.00),
(22, 7, 12, 2, 69.00, 138.00),
(23, 7, 10, 1, 89.00, 89.00),
(24, 8, 2, 1, 199.00, 199.00),
(25, 8, 12, 1, 69.00, 69.00),
(26, 8, 10, 1, 89.00, 89.00),
(27, 9, 3, 1, 169.00, 169.00),
(28, 9, 13, 1, 59.00, 59.00),
(29, 10, 5, 1, 189.00, 189.00),
(30, 10, 7, 1, 99.00, 99.00),
(31, 10, 12, 2, 69.00, 138.00),
(32, 10, 11, 1, 59.00, 59.00),
(33, 11, 3, 1, 169.00, 169.00),
(34, 12, 1, 1, 149.00, 149.00),
(35, 12, 14, 1, 99.00, 99.00),
(36, 13, 2, 2, 199.00, 398.00),
(37, 13, 1, 2, 149.00, 298.00),
(38, 13, 15, 1, 119.00, 119.00),
(39, 13, 12, 3, 69.00, 207.00),
(40, 13, 7, 1, 99.00, 99.00),
(41, 14, 6, 1, 159.00, 159.00),
(42, 14, 13, 1, 59.00, 59.00),
(43, 15, 4, 1, 179.00, 179.00),
(44, 15, 12, 2, 69.00, 138.00),
(45, 15, 9, 1, 79.00, 79.00),
(49, 17, 1, 1, 149.00, 149.00),
(50, 17, 6, 1, 159.00, 159.00),
(51, 17, 12, 2, 69.00, 138.00),
(52, 18, 1, 1, 149.00, 149.00),
(53, 18, 6, 1, 159.00, 159.00),
(54, 20, 11, 1, 59.00, 59.00),
(55, 20, 10, 1, 89.00, 89.00),
(56, 21, 10, 1, 89.00, 89.00),
(57, 21, 11, 1, 59.00, 59.00),
(58, 21, 14, 1, 99.00, 99.00),
(59, 21, 13, 1, 59.00, 59.00);

-- --------------------------------------------------------

--
-- Table structure for table `orders`
--

CREATE TABLE `orders` (
  `OrderID` int(11) NOT NULL,
  `CustomerID` int(11) DEFAULT NULL,
  `OrderType` enum('Dine-in','Take out') NOT NULL,
  `ReceiptNumber` varchar(20) DEFAULT NULL,
  `NumberOfDiners` int(3) DEFAULT NULL,
  `OrderDate` date NOT NULL,
  `OrderTime` time NOT NULL,
  `EmployeeID` int(11) DEFAULT NULL,
  `ItemsOrderedCount` int(4) NOT NULL,
  `TotalAmount` decimal(10,2) NOT NULL,
  `OrderStatus` enum('Preparing','Served','Completed','Cancelled') NOT NULL DEFAULT 'Preparing',
  `Remarks` text DEFAULT NULL,
  `OrderPriority` enum('Normal','Rush') NOT NULL DEFAULT 'Normal',
  `PreparationTimeEstimate` int(4) DEFAULT NULL,
  `SpecialRequestFlag` tinyint(1) NOT NULL DEFAULT 0
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `orders`
--

INSERT INTO `orders` (`OrderID`, `CustomerID`, `OrderType`, `ReceiptNumber`, `NumberOfDiners`, `OrderDate`, `OrderTime`, `EmployeeID`, `ItemsOrderedCount`, `TotalAmount`, `OrderStatus`, `Remarks`, `OrderPriority`, `PreparationTimeEstimate`, `SpecialRequestFlag`) VALUES
(1, 1, 'Dine-in', 'RCP-20250401-001', 3, '2025-04-01', '11:30:00', 2, 4, 556.00, 'Completed', NULL, 'Normal', 15, 0),
(2, 2, 'Take out', 'RCP-20250401-002', NULL, '2025-04-01', '12:00:00', 2, 2, 268.00, 'Completed', 'Extra sauce on the side', 'Normal', 10, 1),
(3, 3, 'Dine-in', 'RCP-20250402-001', 5, '2025-04-02', '13:15:00', 8, 6, 847.00, 'Completed', NULL, 'Normal', 20, 0),
(4, 4, 'Take out', 'RCP-20250403-001', NULL, '2025-04-03', '10:45:00', 2, 1, 149.00, 'Completed', NULL, 'Normal', 8, 0),
(5, 5, 'Dine-in', 'RCP-20250403-002', 2, '2025-04-03', '19:00:00', 8, 3, 417.00, 'Completed', 'No onions please', 'Normal', 12, 1),
(6, 6, 'Take out', 'RCP-20250405-001', NULL, '2025-04-05', '14:30:00', 2, 2, 288.00, 'Completed', NULL, 'Rush', 10, 0),
(7, 7, 'Dine-in', 'RCP-20250407-001', 4, '2025-04-07', '12:00:00', 8, 5, 685.00, 'Completed', NULL, 'Normal', 18, 0),
(8, 8, 'Dine-in', 'RCP-20250410-001', 2, '2025-04-10', '20:00:00', 8, 3, 407.00, 'Completed', 'Celebrate birthday — candle', 'Normal', 15, 1),
(9, 9, 'Take out', 'RCP-20250412-001', NULL, '2025-04-12', '09:30:00', 2, 2, 228.00, 'Completed', NULL, 'Normal', 8, 0),
(10, 10, 'Dine-in', 'RCP-20250415-001', 3, '2025-04-15', '18:30:00', 8, 4, 606.00, 'Completed', NULL, 'Normal', 15, 0),
(11, 11, 'Take out', 'RCP-20250418-001', NULL, '2025-04-18', '11:00:00', 2, 1, 169.00, 'Completed', NULL, 'Rush', 8, 0),
(12, 12, 'Dine-in', 'RCP-20250420-001', 1, '2025-04-20', '13:00:00', 8, 2, 248.00, 'Completed', NULL, 'Normal', 10, 0),
(13, 13, 'Dine-in', 'RCP-20250425-001', 6, '2025-04-25', '19:30:00', 8, 7, 978.00, 'Completed', 'Company dinner — split bill', 'Normal', 25, 1),
(14, NULL, 'Take out', 'RCP-20250428-001', NULL, '2025-04-28', '10:00:00', 2, 2, 268.00, 'Completed', NULL, 'Normal', 10, 0),
(15, 1, 'Dine-in', 'RCP-20250430-001', 2, '2025-04-30', '12:30:00', 8, 3, 407.00, 'Completed', NULL, 'Normal', 12, 0),
(17, 18, 'Take out', NULL, NULL, '2026-05-07', '20:13:48', NULL, 3, 446.00, '', 'Source: Website | PICKUP | Requests: ', 'Normal', NULL, 0),
(18, 18, 'Take out', NULL, NULL, '2026-05-08', '18:36:23', NULL, 2, 308.00, 'Completed', 'Source: Website | PICKUP | Requests: Testing', 'Normal', NULL, 0),
(20, NULL, 'Dine-in', 'VT-2026-000020-366', NULL, '2026-05-08', '21:02:26', 1, 2, 148.00, 'Completed', NULL, 'Normal', NULL, 0),
(21, NULL, 'Dine-in', 'VT-2026-000021-682', NULL, '2026-05-08', '21:19:06', 1, 4, 306.00, 'Completed', NULL, 'Normal', NULL, 0);

-- --------------------------------------------------------

--
-- Table structure for table `payment`
--

CREATE TABLE `payment` (
  `PaymentID` int(11) NOT NULL,
  `OrderID` int(11) NOT NULL,
  `PaymentDate` datetime NOT NULL DEFAULT current_timestamp(),
  `PaymentMethod` enum('Cash','GCash') NOT NULL DEFAULT 'Cash',
  `PaymentStatus` enum('Pending','Completed','Refunded','Failed') NOT NULL DEFAULT 'Pending',
  `AmountPaid` decimal(10,2) NOT NULL,
  `PaymentSource` varchar(50) DEFAULT 'Website',
  `ProofOfPayment` varchar(255) DEFAULT NULL,
  `ReceiptFileName` varchar(255) DEFAULT NULL,
  `Notes` text DEFAULT NULL,
  `TransactionID` varchar(100) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `payment`
--

INSERT INTO `payment` (`PaymentID`, `OrderID`, `PaymentDate`, `PaymentMethod`, `PaymentStatus`, `AmountPaid`, `PaymentSource`, `ProofOfPayment`, `ReceiptFileName`, `Notes`, `TransactionID`) VALUES
(1, 1, '2025-04-01 12:15:00', 'Cash', 'Completed', 556.00, 'Website', NULL, NULL, NULL, NULL),
(2, 2, '2025-04-01 12:30:00', 'Cash', 'Completed', 268.00, 'Website', NULL, NULL, NULL, NULL),
(3, 3, '2025-04-02 14:00:00', 'Cash', 'Completed', 847.00, 'Website', NULL, NULL, NULL, NULL),
(4, 4, '2025-04-03 11:00:00', 'Cash', 'Completed', 149.00, 'Website', NULL, NULL, NULL, NULL),
(5, 5, '2025-04-03 19:45:00', 'Cash', 'Completed', 417.00, 'Website', NULL, NULL, NULL, NULL),
(6, 6, '2025-04-05 14:50:00', 'Cash', 'Completed', 288.00, 'Website', NULL, NULL, NULL, NULL),
(7, 7, '2025-04-07 13:00:00', 'Cash', 'Completed', 685.00, 'Website', NULL, NULL, NULL, NULL),
(8, 8, '2025-04-10 20:45:00', 'Cash', 'Completed', 407.00, 'Website', NULL, NULL, NULL, NULL),
(9, 9, '2025-04-12 09:50:00', 'Cash', 'Completed', 228.00, 'Website', NULL, NULL, NULL, NULL),
(10, 10, '2025-04-15 19:15:00', 'Cash', 'Completed', 606.00, 'Website', NULL, NULL, NULL, NULL),
(11, 11, '2025-04-18 11:15:00', 'Cash', 'Completed', 169.00, 'Website', NULL, NULL, NULL, NULL),
(12, 12, '2025-04-20 13:30:00', 'Cash', 'Completed', 248.00, 'Website', NULL, NULL, NULL, NULL),
(13, 13, '2025-04-25 20:30:00', 'Cash', 'Completed', 978.00, 'Website', NULL, NULL, NULL, NULL),
(14, 14, '2025-04-28 10:20:00', 'Cash', 'Completed', 268.00, 'Website', NULL, NULL, NULL, NULL),
(15, 15, '2025-04-30 13:00:00', 'Cash', 'Completed', 407.00, 'Website', NULL, NULL, NULL, NULL),
(16, 17, '2026-05-07 20:13:48', 'GCash', 'Pending', 446.00, 'Website', 'uploads/order_receipts/2026/05/order_18_1778156028_4778.jpg', 'order_18_1778156028_4778.jpg', 'GCash receipt uploaded - awaiting verification', NULL),
(17, 18, '2026-05-08 18:36:23', 'GCash', 'Pending', 308.00, 'Website', 'uploads/order_receipts/2026/05/order_18_1778236583_8441.jpg', 'order_18_1778236583_8441.jpg', 'GCash receipt uploaded - awaiting verification', NULL),
(18, 20, '2026-05-08 21:02:26', 'Cash', 'Completed', 148.00, 'POS', NULL, NULL, NULL, 'POS-20260508-000020'),
(19, 21, '2026-05-08 21:19:06', 'Cash', 'Completed', 306.00, 'POS', NULL, NULL, NULL, 'POS-20260508-000021');

-- --------------------------------------------------------

--
-- Table structure for table `payroll`
--

CREATE TABLE `payroll` (
  `PayrollID` int(11) NOT NULL,
  `EmployeeID` int(11) NOT NULL,
  `PayPeriodStart` date NOT NULL,
  `PayPeriodEnd` date NOT NULL,
  `BaseSalary` decimal(10,2) NOT NULL,
  `OvertimePay` decimal(10,2) NOT NULL DEFAULT 0.00,
  `Deductions` decimal(10,2) NOT NULL DEFAULT 0.00,
  `NetPay` decimal(10,2) NOT NULL,
  `PaymentDate` date NOT NULL DEFAULT curdate(),
  `Status` enum('Paid','Unpaid','Pending') NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `payroll`
--

INSERT INTO `payroll` (`PayrollID`, `EmployeeID`, `PayPeriodStart`, `PayPeriodEnd`, `BaseSalary`, `OvertimePay`, `Deductions`, `NetPay`, `PaymentDate`, `Status`) VALUES
(1, 1, '2025-04-01', '2025-04-30', 25000.00, 500.00, 1500.00, 24000.00, '2025-04-30', 'Paid'),
(2, 2, '2025-04-01', '2025-04-30', 18000.00, 200.00, 1100.00, 17100.00, '2025-04-30', 'Paid'),
(3, 3, '2025-04-01', '2025-04-30', 20000.00, 750.00, 1300.00, 19450.00, '2025-04-30', 'Paid'),
(4, 4, '2025-04-01', '2025-04-30', 12000.00, 0.00, 800.00, 11200.00, '2025-04-30', 'Paid'),
(5, 5, '2025-04-01', '2025-04-30', 20000.00, 1000.00, 1300.00, 19700.00, '2025-04-30', 'Paid'),
(6, 6, '2025-04-01', '2025-04-30', 12000.00, 0.00, 800.00, 11200.00, '2025-04-30', 'Paid'),
(7, 7, '2025-04-01', '2025-04-30', 22000.00, 300.00, 1400.00, 20900.00, '2025-04-30', 'Paid'),
(8, 8, '2025-04-01', '2025-04-30', 18000.00, 0.00, 1100.00, 16900.00, '2025-04-30', 'Paid'),
(9, 9, '2025-04-01', '2025-04-30', 18000.00, 0.00, 1100.00, 16900.00, '2025-04-30', 'Pending'),
(10, 10, '2025-04-01', '2025-04-30', 12000.00, 0.00, 800.00, 11200.00, '2025-04-30', 'Paid');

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

-- --------------------------------------------------------

--
-- Table structure for table `product_ingredients`
--

CREATE TABLE `product_ingredients` (
  `ProductIngredientID` int(11) NOT NULL,
  `ProductID` int(11) NOT NULL,
  `IngredientID` int(11) NOT NULL,
  `QuantityUsed` decimal(12,3) NOT NULL DEFAULT 0.000,
  `UnitType` varchar(20) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `product_ingredients`
--

INSERT INTO `product_ingredients` (`ProductIngredientID`, `ProductID`, `IngredientID`, `QuantityUsed`, `UnitType`) VALUES
(1, 1, 1, 1.000, 'pcs'),
(2, 1, 6, 1.000, 'pcs'),
(3, 1, 7, 1.000, 'pcs'),
(4, 1, 8, 1.000, 'pcs'),
(5, 1, 11, 30.000, 'ml'),
(6, 2, 1, 2.000, 'pcs'),
(7, 2, 6, 1.000, 'pcs'),
(8, 2, 4, 2.000, 'pcs'),
(9, 2, 9, 0.050, 'kg'),
(10, 3, 2, 1.000, 'pcs'),
(11, 3, 6, 1.000, 'pcs'),
(12, 3, 13, 40.000, 'ml'),
(13, 4, 1, 1.000, 'pcs'),
(14, 4, 3, 2.000, 'pcs'),
(15, 4, 6, 1.000, 'pcs'),
(16, 4, 12, 30.000, 'ml'),
(17, 5, 1, 1.000, 'pcs'),
(18, 5, 6, 1.000, 'pcs'),
(19, 5, 5, 1.000, 'pcs'),
(20, 5, 10, 0.050, 'kg'),
(21, 6, 14, 0.150, 'kg'),
(22, 6, 4, 2.000, 'pcs'),
(23, 7, 15, 0.100, 'kg'),
(24, 8, 16, 5.000, 'pcs'),
(25, 9, 2, 6.000, 'pcs'),
(26, 9, 17, 50.000, 'ml'),
(27, 10, 20, 1.000, 'pcs'),
(28, 10, 18, 1.000, 'cups'),
(29, 10, 19, 1.000, 'pcs'),
(30, 11, 21, 2.000, 'pcs'),
(31, 11, 18, 1.000, 'cups'),
(32, 11, 19, 1.000, 'pcs'),
(33, 12, 2, 1.000, 'pcs'),
(34, 12, 18, 1.000, 'cups'),
(35, 12, 19, 1.000, 'pcs'),
(36, 13, 22, 0.030, 'kg'),
(37, 14, 23, 2.000, 'pcs'),
(38, 15, 24, 30.000, 'ml'),
(39, 15, 25, 200.000, 'ml');

-- --------------------------------------------------------

--
-- Table structure for table `receipt_items`
--

CREATE TABLE `receipt_items` (
  `ReceiptItemID` int(10) NOT NULL COMMENT 'Unique receipt item identifier',
  `ReceiptID` int(10) NOT NULL COMMENT 'Reference to sales_receipts table',
  `ItemName` varchar(200) NOT NULL COMMENT 'Name of the product/item',
  `ProductID` int(10) DEFAULT NULL COMMENT 'Reference to products table if exists',
  `Quantity` int(10) NOT NULL COMMENT 'Quantity ordered',
  `UnitPrice` decimal(10,2) NOT NULL COMMENT 'Price per unit',
  `LineTotal` decimal(10,2) NOT NULL COMMENT 'Total for this line (Quantity × UnitPrice)',
  `BatchNumber` varchar(50) DEFAULT NULL COMMENT 'Batch number deducted from inventory',
  `QtyDeducted` int(10) NOT NULL COMMENT 'Quantity deducted from inventory',
  `ItemCategory` varchar(100) DEFAULT NULL COMMENT 'Category of item (e.g., Food, Beverage, Combo)',
  `ItemType` enum('Single','Combo','Add-on') DEFAULT 'Single' COMMENT 'Type of item',
  `CreatedDate` datetime DEFAULT current_timestamp() COMMENT 'Record creation timestamp',
  `Notes` text DEFAULT NULL COMMENT 'Additional notes about this item'
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Line items for each sales receipt';

--
-- Dumping data for table `receipt_items`
--

INSERT INTO `receipt_items` (`ReceiptItemID`, `ReceiptID`, `ItemName`, `ProductID`, `Quantity`, `UnitPrice`, `LineTotal`, `BatchNumber`, `QtyDeducted`, `ItemCategory`, `ItemType`, `CreatedDate`, `Notes`) VALUES
(1, 1, 'Coca-Cola (1.5L)', NULL, 1, 45.00, 45.00, 'BATCH-CC01', 1, 'Beverage', 'Single', '2025-11-27 11:32:00', NULL),
(2, 1, 'Nissin Cup Noodles', NULL, 2, 15.00, 30.00, 'BATCH-NISSIN03', 2, 'Food', 'Single', '2025-11-27 11:32:00', NULL),
(3, 1, 'Tender Juicy Hotdog (Pack)', NULL, 1, 120.00, 120.00, 'BATCH-TJ02', 1, 'Food', 'Single', '2025-11-27 11:32:00', NULL),
(4, 2, 'Porksilog', 11, 1, 59.00, 59.00, 'N/A', 1, 'Silog Meals', 'Single', '2026-05-08 21:02:26', NULL),
(5, 2, 'Tapsilog', 10, 1, 89.00, 89.00, 'N/A', 1, 'Silog Meals', 'Single', '2026-05-08 21:02:26', NULL),
(6, 3, 'Tapsilog', 10, 1, 89.00, 89.00, 'N/A', 1, 'Silog Meals', 'Single', '2026-05-08 21:19:06', NULL),
(7, 3, 'Porksilog', 11, 1, 59.00, 59.00, 'N/A', 1, 'Silog Meals', 'Single', '2026-05-08 21:19:06', NULL),
(8, 3, 'Salted Caramel Shake', 14, 1, 99.00, 99.00, 'N/A', 1, 'Drinks', 'Single', '2026-05-08 21:19:06', NULL),
(9, 3, 'Fresh Lemonade', 13, 1, 59.00, 59.00, 'N/A', 1, 'Drinks', 'Single', '2026-05-08 21:19:06', NULL);

-- --------------------------------------------------------

--
-- Table structure for table `reservation`
--

CREATE TABLE `reservation` (
  `ReservationID` int(11) NOT NULL,
  `CustomerID` int(11) NOT NULL,
  `FullName` varchar(255) DEFAULT NULL,
  `ContactNumber` varchar(50) DEFAULT NULL,
  `ReservationType` varchar(50) DEFAULT 'Walk-in',
  `EventType` varchar(50) DEFAULT 'General',
  `ReservationCode` varchar(20) DEFAULT NULL,
  `ReservationDate` date NOT NULL,
  `ReservationTime` time NOT NULL,
  `NumberOfGuests` int(11) DEFAULT 1,
  `ProductSelection` text DEFAULT NULL,
  `DeliveryAddress` text DEFAULT NULL,
  `DeliveryOption` varchar(50) DEFAULT 'Pickup',
  `NumberOfCustomers` int(4) NOT NULL,
  `SpecialRequests` text DEFAULT NULL,
  `ReservationStatus` enum('Pending','Confirmed','Cancelled','Completed') NOT NULL DEFAULT 'Pending',
  `CreatedAt` datetime NOT NULL DEFAULT current_timestamp(),
  `AssignedStaffID` int(11) DEFAULT NULL,
  `Notes` varchar(255) DEFAULT NULL,
  `SeatType` enum('Indoor','Outdoor') DEFAULT 'Indoor',
  `UpdatedAt` datetime NOT NULL DEFAULT current_timestamp() ON UPDATE current_timestamp(),
  `TableNumber` varchar(20) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `reservation`
--

INSERT INTO `reservation` (`ReservationID`, `CustomerID`, `FullName`, `ContactNumber`, `ReservationType`, `EventType`, `ReservationCode`, `ReservationDate`, `ReservationTime`, `NumberOfGuests`, `ProductSelection`, `DeliveryAddress`, `DeliveryOption`, `NumberOfCustomers`, `SpecialRequests`, `ReservationStatus`, `CreatedAt`, `AssignedStaffID`, `Notes`, `SeatType`, `UpdatedAt`, `TableNumber`) VALUES
(1, 3, NULL, NULL, 'Walk-in', 'General', 'RES-2025-0001', '2025-05-10', '12:00:00', 1, NULL, NULL, 'Pickup', 30, 'Vegetarian option for 2 guests', 'Confirmed', '2025-04-20 09:00:00', 4, 'Deposit received — ₱2,000', 'Indoor', '2025-04-22 10:00:00', 'T-01'),
(2, 5, NULL, NULL, 'Walk-in', 'General', 'RES-2025-0002', '2025-05-15', '18:00:00', 1, NULL, NULL, 'Pickup', 50, 'Birthday celebration — request for cake table', 'Confirmed', '2025-04-22 10:30:00', 6, 'Coordinate with florist for table setup', 'Indoor', '2025-04-23 08:00:00', 'T-02'),
(3, 7, NULL, NULL, 'Walk-in', 'General', 'RES-2025-0003', '2025-05-18', '11:00:00', 1, NULL, NULL, 'Pickup', 15, NULL, 'Confirmed', '2025-04-25 14:00:00', 4, NULL, 'Outdoor', '2025-04-25 14:00:00', 'T-05'),
(4, 10, NULL, NULL, 'Walk-in', 'General', 'RES-2025-0004', '2025-05-20', '19:30:00', 1, NULL, NULL, 'Pickup', 20, 'Allergy note: 2 guests are lactose intolerant', 'Pending', '2025-04-27 11:00:00', NULL, 'Awaiting staff assignment', 'Indoor', '2025-04-27 11:00:00', NULL),
(5, 13, NULL, NULL, 'Walk-in', 'General', 'RES-2025-0005', '2025-05-22', '12:00:00', 1, NULL, NULL, 'Pickup', 60, 'Company anniversary — need projector setup area', 'Confirmed', '2025-04-28 08:00:00', 7, 'VIP guests — prepare extra seating', 'Indoor', '2025-04-29 09:00:00', 'T-01'),
(6, 15, NULL, NULL, 'Walk-in', 'General', 'RES-2025-0006', '2025-05-25', '17:00:00', 1, NULL, NULL, 'Pickup', 10, 'Request for outdoor garden area', 'Confirmed', '2025-04-28 15:00:00', 6, NULL, 'Outdoor', '2025-04-28 15:00:00', 'T-06'),
(7, 1, NULL, NULL, 'Walk-in', 'General', 'RES-2025-0007', '2025-06-01', '13:00:00', 1, NULL, NULL, 'Pickup', 8, NULL, 'Pending', '2025-04-30 10:00:00', NULL, NULL, 'Indoor', '2025-04-30 10:00:00', NULL),
(8, 9, NULL, NULL, 'Walk-in', 'General', 'RES-2025-0008', '2025-06-05', '18:30:00', 1, NULL, NULL, 'Pickup', 25, 'Debut celebration — request for photo wall backdrop', 'Pending', '2025-04-30 11:00:00', NULL, 'Customer will visit for Ocular', 'Indoor', '2025-04-30 11:00:00', NULL),
(9, 4, NULL, NULL, 'Walk-in', 'General', 'RES-2025-0009', '2025-04-15', '12:00:00', 1, NULL, NULL, 'Pickup', 5, NULL, 'Completed', '2025-04-10 09:00:00', 4, NULL, 'Outdoor', '2025-04-15 14:00:00', 'T-04'),
(10, 2, NULL, NULL, 'Walk-in', 'General', 'RES-2025-0010', '2025-04-20', '19:00:00', 1, NULL, NULL, 'Pickup', 12, 'Need separate table for kids', 'Cancelled', '2025-04-12 10:00:00', 6, 'Cancelled by customer — full refund', 'Indoor', '2025-04-14 09:00:00', NULL),
(11, 16, NULL, NULL, 'Walk-in', 'General', NULL, '2026-05-07', '10:00:00', 1, NULL, NULL, 'Pickup', 50, 'No Spice', 'Pending', '2026-05-07 15:33:10', NULL, 'Event: birthday | Phone: 09886545589 | Delivery: Pickup | Address: ', 'Indoor', '2026-05-07 15:33:10', NULL),
(12, 17, NULL, NULL, 'Walk-in', 'General', NULL, '2026-05-08', '19:00:00', 1, NULL, NULL, 'Pickup', 10, 'Masarap sana yan', 'Pending', '2026-05-07 16:27:10', NULL, 'Event: indoor | Phone: 09886545555 | Delivery: Pickup | Address: ', 'Indoor', '2026-05-07 16:27:10', NULL),
(13, 17, NULL, NULL, 'Walk-in', 'General', NULL, '2026-05-08', '19:00:00', 1, NULL, NULL, 'Pickup', 3, 'No kiss pls', 'Pending', '2026-05-07 20:01:59', NULL, 'Event: outdoor | Phone: 09886545555 | Delivery: Pickup | Address: ', 'Indoor', '2026-05-07 20:01:59', NULL),
(14, 19, NULL, '09887865555', 'Walk-in', 'Indoor', NULL, '2026-05-09', '23:08:29', 3, 'Tapsilog (1), Porksilog (1)', NULL, NULL, 0, NULL, 'Pending', '2026-05-08 23:08:57', NULL, NULL, 'Indoor', '2026-05-08 23:08:57', NULL),
(15, 19, NULL, '09887865555', 'Walk-in', 'Indoor', NULL, '2026-05-09', '23:08:29', 3, 'Tapsilog (1), Porksilog (1)', NULL, NULL, 0, 'No kiss', 'Pending', '2026-05-08 23:09:09', NULL, NULL, 'Indoor', '2026-05-08 23:09:09', NULL),
(16, 20, NULL, '09876665453', 'Walk-in', 'Indoor', NULL, '2026-05-09', '23:45:05', 4, 'Porksilog (1)', NULL, NULL, 0, 'I canoot', 'Pending', '2026-05-08 23:45:43', NULL, NULL, 'Indoor', '2026-05-08 23:45:43', NULL),
(17, 20, NULL, '09876665453', 'Walk-in', 'Indoor', NULL, '2026-05-09', '23:45:05', 4, 'Porksilog (1), Salted Caramel Shake (1)', NULL, NULL, 0, 'I canoot', 'Pending', '2026-05-08 23:53:05', NULL, NULL, 'Indoor', '2026-05-08 23:53:05', NULL),
(18, 21, NULL, '09783213333', 'Walk-in', 'Indoor', NULL, '2026-05-09', '00:05:16', 2, 'Tapsilog (1), Porksilog (1)', NULL, NULL, 0, 'No kiss', 'Pending', '2026-05-09 00:05:57', NULL, NULL, 'Indoor', '2026-05-09 00:05:57', NULL);

-- --------------------------------------------------------

--
-- Table structure for table `reservationpayment`
--

CREATE TABLE `reservationpayment` (
  `ReservationPaymentID` int(11) NOT NULL,
  `ReservationID` int(11) NOT NULL,
  `PaymentDate` datetime NOT NULL DEFAULT current_timestamp(),
  `PaymentMethod` enum('Cash') NOT NULL DEFAULT 'Cash',
  `PaymentStatus` enum('Pending','Completed','Refunded','Failed') NOT NULL DEFAULT 'Pending',
  `AmountPaid` decimal(10,2) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `reservationpayment`
--

INSERT INTO `reservationpayment` (`ReservationPaymentID`, `ReservationID`, `PaymentDate`, `PaymentMethod`, `PaymentStatus`, `AmountPaid`) VALUES
(1, 1, '2025-04-20 09:30:00', 'Cash', 'Completed', 2000.00),
(2, 2, '2025-04-22 11:00:00', 'Cash', 'Completed', 3000.00),
(3, 3, '2025-04-25 14:30:00', 'Cash', 'Completed', 1500.00),
(4, 5, '2025-04-28 08:30:00', 'Cash', 'Completed', 5000.00),
(5, 6, '2025-04-28 15:30:00', 'Cash', 'Completed', 1000.00),
(6, 9, '2025-04-10 09:15:00', 'Cash', 'Completed', 750.00),
(7, 10, '2025-04-12 10:30:00', 'Cash', 'Refunded', 500.00),
(8, 7, '2025-04-30 10:30:00', 'Cash', 'Pending', 0.00),
(9, 11, '2026-05-07 15:33:10', 'Cash', 'Pending', 368.00),
(10, 12, '2026-05-07 16:27:10', 'Cash', 'Pending', 696.00),
(11, 13, '2026-05-07 20:01:59', 'Cash', 'Pending', 457.00);

-- --------------------------------------------------------

--
-- Table structure for table `reservation_items`
--

CREATE TABLE `reservation_items` (
  `ReservationItemID` int(11) NOT NULL,
  `ReservationID` int(11) NOT NULL,
  `ProductID` int(11) NOT NULL,
  `ProductName` varchar(100) NOT NULL,
  `Quantity` int(11) NOT NULL,
  `UnitPrice` decimal(10,2) NOT NULL,
  `TotalPrice` decimal(10,2) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `reservation_items`
--

INSERT INTO `reservation_items` (`ReservationItemID`, `ReservationID`, `ProductID`, `ProductName`, `Quantity`, `UnitPrice`, `TotalPrice`) VALUES
(1, 11, 2, 'Double Smash Burger', 1, 199.00, 199.00),
(2, 11, 3, 'Spicy Inferno Burger', 1, 169.00, 169.00),
(3, 12, 2, 'Double Smash Burger', 1, 199.00, 199.00),
(4, 12, 3, 'Spicy Inferno Burger', 2, 169.00, 338.00),
(5, 12, 6, 'Crispy Chicken Sandwich', 1, 159.00, 159.00),
(6, 13, 2, 'Double Smash Burger', 1, 199.00, 199.00),
(7, 13, 3, 'Spicy Inferno Burger', 1, 169.00, 169.00),
(8, 13, 8, 'Mozzarella Sticks', 1, 89.00, 89.00);

-- --------------------------------------------------------

--
-- Table structure for table `sales_receipts`
--

CREATE TABLE `sales_receipts` (
  `ReceiptID` int(10) NOT NULL COMMENT 'Unique receipt identifier',
  `OrderNumber` varchar(50) NOT NULL COMMENT 'Unique order/receipt number (e.g., VT-2025-001238)',
  `ReceiptDate` date NOT NULL COMMENT 'Date of transaction',
  `ReceiptTime` time NOT NULL COMMENT 'Time of transaction',
  `EmployeeID` int(10) DEFAULT NULL COMMENT 'Reference to employee table',
  `CashierName` varchar(100) DEFAULT NULL COMMENT 'Name of cashier/employee',
  `CustomerID` int(10) DEFAULT NULL COMMENT 'Reference to customers table',
  `CustomerName` varchar(200) DEFAULT 'Walk-in Customer' COMMENT 'Customer name',
  `CustomerType` enum('Walk-in','Online','Reservation') DEFAULT 'Walk-in' COMMENT 'Type of customer',
  `Subtotal` decimal(10,2) NOT NULL COMMENT 'Subtotal before tax/discount',
  `TaxAmount` decimal(10,2) DEFAULT 0.00 COMMENT 'Tax amount applied',
  `DiscountAmount` decimal(10,2) DEFAULT 0.00 COMMENT 'Discount amount applied',
  `TotalAmount` decimal(10,2) NOT NULL COMMENT 'Final total amount',
  `PaymentMethod` enum('CASH','CARD','GCASH','PAYMAYA','BANK_TRANSFER') NOT NULL COMMENT 'Method of payment',
  `AmountGiven` decimal(10,2) DEFAULT NULL COMMENT 'Amount given by customer',
  `ChangeAmount` decimal(10,2) DEFAULT NULL COMMENT 'Change returned to customer',
  `TransactionStatus` enum('Completed','Cancelled','Refunded') DEFAULT 'Completed' COMMENT 'Status of transaction',
  `OrderSource` enum('POS','WEBSITE','RESERVATION') DEFAULT 'POS' COMMENT 'Source of order',
  `CreatedDate` datetime DEFAULT current_timestamp() COMMENT 'Record creation timestamp',
  `UpdatedDate` datetime DEFAULT current_timestamp() ON UPDATE current_timestamp() COMMENT 'Last update timestamp',
  `Notes` text DEFAULT NULL COMMENT 'Additional notes about transaction'
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Main sales receipt/invoice records';

--
-- Dumping data for table `sales_receipts`
--

INSERT INTO `sales_receipts` (`ReceiptID`, `OrderNumber`, `ReceiptDate`, `ReceiptTime`, `EmployeeID`, `CashierName`, `CustomerID`, `CustomerName`, `CustomerType`, `Subtotal`, `TaxAmount`, `DiscountAmount`, `TotalAmount`, `PaymentMethod`, `AmountGiven`, `ChangeAmount`, `TransactionStatus`, `OrderSource`, `CreatedDate`, `UpdatedDate`, `Notes`) VALUES
(1, 'VT-2025-001238', '2025-11-27', '11:32:00', NULL, 'Staff 01', NULL, 'Walk-in Customer', 'Walk-in', 225.00, 27.00, 0.00, 252.00, 'CASH', 300.00, 48.00, 'Completed', 'POS', '2025-11-27 11:32:00', '2026-05-08 17:20:05', NULL),
(2, 'VT-2026-000020-366', '2026-05-08', '21:02:26', NULL, 'POS Cashier', NULL, 'Walk-in Customer', 'Walk-in', 148.00, 0.00, 0.00, 148.00, 'CASH', 200.00, 52.00, 'Completed', 'POS', '2026-05-08 21:02:26', '2026-05-08 21:02:26', NULL),
(3, 'VT-2026-000021-682', '2026-05-08', '21:19:06', NULL, 'POS Cashier', NULL, 'Walk-in Customer', 'Walk-in', 306.00, 0.00, 0.00, 306.00, 'CASH', 320.00, 14.00, 'Completed', 'POS', '2026-05-08 21:19:06', '2026-05-08 21:19:06', NULL);

-- --------------------------------------------------------

--
-- Table structure for table `supplier`
--

CREATE TABLE `supplier` (
  `SupplierID` int(11) NOT NULL,
  `SupplierName` varchar(100) NOT NULL,
  `ContactNumber` varchar(20) DEFAULT NULL,
  `Email` varchar(100) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `supplier`
--

INSERT INTO `supplier` (`SupplierID`, `SupplierName`, `ContactNumber`, `Email`) VALUES
(1, 'Prime Meat Distributors', '02-8123-4567', 'sales@primemeat.ph'),
(2, 'Fresh Bun Bakery Supply', '02-8234-5678', 'orders@freshbun.ph'),
(3, 'QC Veggie & Produce', '02-8345-6789', 'supply@qcveggie.ph'),
(4, 'Beverages Central Corp.', '02-8456-7890', 'info@beveragescentral.ph'),
(5, 'Golden Fryer Ingredients', '02-8567-8901', 'orders@goldenfryer.ph');

-- --------------------------------------------------------

--
-- Table structure for table `user_accounts`
--

CREATE TABLE `user_accounts` (
  `id` int(11) NOT NULL,
  `employee_id` int(11) DEFAULT NULL,
  `name` varchar(100) NOT NULL,
  `username` varchar(50) NOT NULL,
  `password` varchar(255) NOT NULL,
  `type` int(11) NOT NULL DEFAULT 1,
  `position` varchar(100) DEFAULT NULL,
  `status` varchar(50) DEFAULT 'Active',
  `created_at` datetime DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `user_accounts`
--

INSERT INTO `user_accounts` (`id`, `employee_id`, `name`, `username`, `password`, `type`, `position`, `status`, `created_at`) VALUES
(29, 1, 'Juan dela Cruz', 'juan.delacruz', '1234', 1, 'Manager', 'Active', '2026-05-08 10:36:31'),
(30, 2, 'Maria Santos', 'maria.santos', '1234', 2, 'Cashier', 'Active', '2026-05-08 10:36:31'),
(31, 3, 'Carlo Reyes', 'carlo.reyes', '1234', 2, 'Waiter', 'Active', '2026-05-08 10:36:31'),
(32, 4, 'Anna Villanueva', 'anna.villanueva', '1234', 2, 'Kitchen Crew', 'Active', '2026-05-08 10:36:31'),
(33, 5, 'Rico Bautista', 'rico.bautista', '1234', 1, 'Supervisor', 'Active', '2026-05-08 10:36:31'),
(34, 6, 'Liza Mendoza', 'liza.mendoza', '1234', 2, 'Waiter', 'Inactive', '2026-05-08 10:36:31'),
(35, 7, 'Paolo Cruz', 'paolo.cruz', '1234', 2, 'Cashier', 'Active', '2026-05-08 10:36:31');

-- --------------------------------------------------------

--
-- Stand-in structure for view `v_cashier_performance`
-- (See below for the actual view)
--
CREATE TABLE `v_cashier_performance` (
`EmployeeID` int(10)
,`CashierName` varchar(100)
,`ReceiptDate` date
,`TransactionCount` bigint(21)
,`TotalSales` decimal(32,2)
,`AverageTransaction` decimal(14,6)
,`MinTransaction` decimal(10,2)
,`MaxTransaction` decimal(10,2)
);

-- --------------------------------------------------------

--
-- Stand-in structure for view `v_daily_sales_summary`
-- (See below for the actual view)
--
CREATE TABLE `v_daily_sales_summary` (
`SalesDate` date
,`TotalReceipts` bigint(21)
,`TotalSubtotal` decimal(32,2)
,`TotalTax` decimal(32,2)
,`TotalDiscounts` decimal(32,2)
,`TotalSales` decimal(32,2)
,`AverageSale` decimal(14,6)
,`ActiveCashiers` bigint(21)
,`CashTransactions` decimal(22,0)
,`CardTransactions` decimal(22,0)
,`GCashTransactions` decimal(22,0)
);

-- --------------------------------------------------------

--
-- Stand-in structure for view `v_receipt_details`
-- (See below for the actual view)
--
CREATE TABLE `v_receipt_details` (
`ReceiptID` int(10)
,`OrderNumber` varchar(50)
,`ReceiptDate` date
,`ReceiptTime` time
,`CashierName` varchar(100)
,`CustomerName` varchar(200)
,`CustomerType` enum('Walk-in','Online','Reservation')
,`ItemName` varchar(200)
,`Quantity` int(10)
,`UnitPrice` decimal(10,2)
,`LineTotal` decimal(10,2)
,`BatchNumber` varchar(50)
,`QtyDeducted` int(10)
,`Subtotal` decimal(10,2)
,`TaxAmount` decimal(10,2)
,`DiscountAmount` decimal(10,2)
,`TotalAmount` decimal(10,2)
,`PaymentMethod` enum('CASH','CARD','GCASH','PAYMAYA','BANK_TRANSFER')
,`AmountGiven` decimal(10,2)
,`ChangeAmount` decimal(10,2)
,`TransactionStatus` enum('Completed','Cancelled','Refunded')
);

-- --------------------------------------------------------

--
-- Structure for view `v_cashier_performance`
--
DROP TABLE IF EXISTS `v_cashier_performance`;

CREATE ALGORITHM=UNDEFINED DEFINER=`root`@`localhost` SQL SECURITY DEFINER VIEW `v_cashier_performance`  AS SELECT `sales_receipts`.`EmployeeID` AS `EmployeeID`, `sales_receipts`.`CashierName` AS `CashierName`, `sales_receipts`.`ReceiptDate` AS `ReceiptDate`, count(0) AS `TransactionCount`, sum(`sales_receipts`.`TotalAmount`) AS `TotalSales`, avg(`sales_receipts`.`TotalAmount`) AS `AverageTransaction`, min(`sales_receipts`.`TotalAmount`) AS `MinTransaction`, max(`sales_receipts`.`TotalAmount`) AS `MaxTransaction` FROM `sales_receipts` WHERE `sales_receipts`.`TransactionStatus` = 'Completed' GROUP BY `sales_receipts`.`EmployeeID`, `sales_receipts`.`CashierName`, `sales_receipts`.`ReceiptDate` ORDER BY `sales_receipts`.`ReceiptDate` DESC, sum(`sales_receipts`.`TotalAmount`) DESC ;

-- --------------------------------------------------------

--
-- Structure for view `v_daily_sales_summary`
--
DROP TABLE IF EXISTS `v_daily_sales_summary`;

CREATE ALGORITHM=UNDEFINED DEFINER=`root`@`localhost` SQL SECURITY DEFINER VIEW `v_daily_sales_summary`  AS SELECT `sales_receipts`.`ReceiptDate` AS `SalesDate`, count(0) AS `TotalReceipts`, sum(`sales_receipts`.`Subtotal`) AS `TotalSubtotal`, sum(`sales_receipts`.`TaxAmount`) AS `TotalTax`, sum(`sales_receipts`.`DiscountAmount`) AS `TotalDiscounts`, sum(`sales_receipts`.`TotalAmount`) AS `TotalSales`, avg(`sales_receipts`.`TotalAmount`) AS `AverageSale`, count(distinct `sales_receipts`.`EmployeeID`) AS `ActiveCashiers`, sum(case when `sales_receipts`.`PaymentMethod` = 'CASH' then 1 else 0 end) AS `CashTransactions`, sum(case when `sales_receipts`.`PaymentMethod` = 'CARD' then 1 else 0 end) AS `CardTransactions`, sum(case when `sales_receipts`.`PaymentMethod` = 'GCASH' then 1 else 0 end) AS `GCashTransactions` FROM `sales_receipts` WHERE `sales_receipts`.`TransactionStatus` = 'Completed' GROUP BY `sales_receipts`.`ReceiptDate` ORDER BY `sales_receipts`.`ReceiptDate` DESC ;

-- --------------------------------------------------------

--
-- Structure for view `v_receipt_details`
--
DROP TABLE IF EXISTS `v_receipt_details`;

CREATE ALGORITHM=UNDEFINED DEFINER=`root`@`localhost` SQL SECURITY DEFINER VIEW `v_receipt_details`  AS SELECT `sr`.`ReceiptID` AS `ReceiptID`, `sr`.`OrderNumber` AS `OrderNumber`, `sr`.`ReceiptDate` AS `ReceiptDate`, `sr`.`ReceiptTime` AS `ReceiptTime`, `sr`.`CashierName` AS `CashierName`, `sr`.`CustomerName` AS `CustomerName`, `sr`.`CustomerType` AS `CustomerType`, `ri`.`ItemName` AS `ItemName`, `ri`.`Quantity` AS `Quantity`, `ri`.`UnitPrice` AS `UnitPrice`, `ri`.`LineTotal` AS `LineTotal`, `ri`.`BatchNumber` AS `BatchNumber`, `ri`.`QtyDeducted` AS `QtyDeducted`, `sr`.`Subtotal` AS `Subtotal`, `sr`.`TaxAmount` AS `TaxAmount`, `sr`.`DiscountAmount` AS `DiscountAmount`, `sr`.`TotalAmount` AS `TotalAmount`, `sr`.`PaymentMethod` AS `PaymentMethod`, `sr`.`AmountGiven` AS `AmountGiven`, `sr`.`ChangeAmount` AS `ChangeAmount`, `sr`.`TransactionStatus` AS `TransactionStatus` FROM (`sales_receipts` `sr` left join `receipt_items` `ri` on(`sr`.`ReceiptID` = `ri`.`ReceiptID`)) ORDER BY `sr`.`ReceiptDate` DESC, `sr`.`ReceiptTime` DESC ;

--
-- Indexes for dumped tables
--

--
-- Indexes for table `activity_logs`
--
ALTER TABLE `activity_logs`
  ADD PRIMARY KEY (`LogID`),
  ADD KEY `idx_user_type` (`UserType`),
  ADD KEY `idx_action_category` (`ActionCategory`),
  ADD KEY `idx_timestamp` (`Timestamp`),
  ADD KEY `idx_user_id` (`UserID`),
  ADD KEY `idx_source_system` (`SourceSystem`);

--
-- Indexes for table `customer`
--
ALTER TABLE `customer`
  ADD PRIMARY KEY (`CustomerID`);

--
-- Indexes for table `customer_feedback`
--
ALTER TABLE `customer_feedback`
  ADD PRIMARY KEY (`FeedbackID`),
  ADD KEY `fk_feedback_customer` (`CustomerID`);

--
-- Indexes for table `employee`
--
ALTER TABLE `employee`
  ADD PRIMARY KEY (`EmployeeID`),
  ADD UNIQUE KEY `uq_employee_email` (`Email`);

--
-- Indexes for table `employeeattendance`
--
ALTER TABLE `employeeattendance`
  ADD PRIMARY KEY (`AttendanceID`),
  ADD KEY `fk_attendance_employee` (`EmployeeID`);

--
-- Indexes for table `ingredients`
--
ALTER TABLE `ingredients`
  ADD PRIMARY KEY (`IngredientID`);

--
-- Indexes for table `inventory`
--
ALTER TABLE `inventory`
  ADD PRIMARY KEY (`InventoryID`),
  ADD KEY `fk_inventory_product` (`ProductID`),
  ADD KEY `fk_inventory_supplier` (`SupplierID`);

--
-- Indexes for table `inventory_batches`
--
ALTER TABLE `inventory_batches`
  ADD PRIMARY KEY (`BatchID`),
  ADD UNIQUE KEY `uq_inventory_batches_batchnumber` (`BatchNumber`),
  ADD KEY `idx_inventory_batches_status` (`IngredientID`,`BatchStatus`);

--
-- Indexes for table `orderdetails`
--
ALTER TABLE `orderdetails`
  ADD PRIMARY KEY (`OrderDetailID`),
  ADD KEY `fk_orderdetails_order` (`OrderID`),
  ADD KEY `fk_orderdetails_product` (`ProductID`);

--
-- Indexes for table `orders`
--
ALTER TABLE `orders`
  ADD PRIMARY KEY (`OrderID`),
  ADD UNIQUE KEY `uq_orders_receipt` (`ReceiptNumber`),
  ADD KEY `fk_orders_customer` (`CustomerID`),
  ADD KEY `fk_orders_employee` (`EmployeeID`);

--
-- Indexes for table `payment`
--
ALTER TABLE `payment`
  ADD PRIMARY KEY (`PaymentID`),
  ADD KEY `fk_payment_order` (`OrderID`);

--
-- Indexes for table `payroll`
--
ALTER TABLE `payroll`
  ADD PRIMARY KEY (`PayrollID`),
  ADD KEY `fk_payroll_employee` (`EmployeeID`);

--
-- Indexes for table `products`
--
ALTER TABLE `products`
  ADD PRIMARY KEY (`ProductID`);

--
-- Indexes for table `product_ingredients`
--
ALTER TABLE `product_ingredients`
  ADD PRIMARY KEY (`ProductIngredientID`),
  ADD KEY `idx_prod_ing_product` (`ProductID`),
  ADD KEY `idx_prod_ing_ingredient` (`IngredientID`);

--
-- Indexes for table `receipt_items`
--
ALTER TABLE `receipt_items`
  ADD PRIMARY KEY (`ReceiptItemID`),
  ADD KEY `IDX_ReceiptID` (`ReceiptID`),
  ADD KEY `IDX_ProductID` (`ProductID`),
  ADD KEY `IDX_BatchNumber` (`BatchNumber`);

--
-- Indexes for table `reservation`
--
ALTER TABLE `reservation`
  ADD PRIMARY KEY (`ReservationID`),
  ADD UNIQUE KEY `uq_reservation_code` (`ReservationCode`),
  ADD KEY `fk_reservation_customer` (`CustomerID`),
  ADD KEY `fk_reservation_staff` (`AssignedStaffID`),
  ADD KEY `idx_reservation_date` (`ReservationDate`),
  ADD KEY `idx_reservation_status` (`ReservationStatus`);

--
-- Indexes for table `reservationpayment`
--
ALTER TABLE `reservationpayment`
  ADD PRIMARY KEY (`ReservationPaymentID`),
  ADD KEY `fk_respayment_reservation` (`ReservationID`);

--
-- Indexes for table `reservation_items`
--
ALTER TABLE `reservation_items`
  ADD PRIMARY KEY (`ReservationItemID`),
  ADD KEY `fk_resitems_reservation` (`ReservationID`),
  ADD KEY `fk_resitems_product` (`ProductID`);

--
-- Indexes for table `sales_receipts`
--
ALTER TABLE `sales_receipts`
  ADD PRIMARY KEY (`ReceiptID`),
  ADD UNIQUE KEY `UQ_OrderNumber` (`OrderNumber`),
  ADD KEY `IDX_ReceiptDate` (`ReceiptDate`),
  ADD KEY `IDX_EmployeeID` (`EmployeeID`),
  ADD KEY `IDX_CustomerID` (`CustomerID`),
  ADD KEY `IDX_TransactionStatus` (`TransactionStatus`);

--
-- Indexes for table `supplier`
--
ALTER TABLE `supplier`
  ADD PRIMARY KEY (`SupplierID`);

--
-- Indexes for table `user_accounts`
--
ALTER TABLE `user_accounts`
  ADD PRIMARY KEY (`id`),
  ADD UNIQUE KEY `username` (`username`);

--
-- AUTO_INCREMENT for dumped tables
--

--
-- AUTO_INCREMENT for table `activity_logs`
--
ALTER TABLE `activity_logs`
  MODIFY `LogID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=28;

--
-- AUTO_INCREMENT for table `customer`
--
ALTER TABLE `customer`
  MODIFY `CustomerID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=22;

--
-- AUTO_INCREMENT for table `customer_feedback`
--
ALTER TABLE `customer_feedback`
  MODIFY `FeedbackID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=2;

--
-- AUTO_INCREMENT for table `employee`
--
ALTER TABLE `employee`
  MODIFY `EmployeeID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=11;

--
-- AUTO_INCREMENT for table `employeeattendance`
--
ALTER TABLE `employeeattendance`
  MODIFY `AttendanceID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=23;

--
-- AUTO_INCREMENT for table `ingredients`
--
ALTER TABLE `ingredients`
  MODIFY `IngredientID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=26;

--
-- AUTO_INCREMENT for table `inventory`
--
ALTER TABLE `inventory`
  MODIFY `InventoryID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=16;

--
-- AUTO_INCREMENT for table `inventory_batches`
--
ALTER TABLE `inventory_batches`
  MODIFY `BatchID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=16;

--
-- AUTO_INCREMENT for table `orderdetails`
--
ALTER TABLE `orderdetails`
  MODIFY `OrderDetailID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=60;

--
-- AUTO_INCREMENT for table `orders`
--
ALTER TABLE `orders`
  MODIFY `OrderID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=22;

--
-- AUTO_INCREMENT for table `payment`
--
ALTER TABLE `payment`
  MODIFY `PaymentID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=20;

--
-- AUTO_INCREMENT for table `payroll`
--
ALTER TABLE `payroll`
  MODIFY `PayrollID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=11;

--
-- AUTO_INCREMENT for table `products`
--
ALTER TABLE `products`
  MODIFY `ProductID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=16;

--
-- AUTO_INCREMENT for table `product_ingredients`
--
ALTER TABLE `product_ingredients`
  MODIFY `ProductIngredientID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=40;

--
-- AUTO_INCREMENT for table `receipt_items`
--
ALTER TABLE `receipt_items`
  MODIFY `ReceiptItemID` int(10) NOT NULL AUTO_INCREMENT COMMENT 'Unique receipt item identifier', AUTO_INCREMENT=10;

--
-- AUTO_INCREMENT for table `reservation`
--
ALTER TABLE `reservation`
  MODIFY `ReservationID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=19;

--
-- AUTO_INCREMENT for table `reservationpayment`
--
ALTER TABLE `reservationpayment`
  MODIFY `ReservationPaymentID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=12;

--
-- AUTO_INCREMENT for table `reservation_items`
--
ALTER TABLE `reservation_items`
  MODIFY `ReservationItemID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=14;

--
-- AUTO_INCREMENT for table `sales_receipts`
--
ALTER TABLE `sales_receipts`
  MODIFY `ReceiptID` int(10) NOT NULL AUTO_INCREMENT COMMENT 'Unique receipt identifier', AUTO_INCREMENT=4;

--
-- AUTO_INCREMENT for table `supplier`
--
ALTER TABLE `supplier`
  MODIFY `SupplierID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=6;

--
-- AUTO_INCREMENT for table `user_accounts`
--
ALTER TABLE `user_accounts`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=36;

--
-- Constraints for dumped tables
--

--
-- Constraints for table `customer_feedback`
--
ALTER TABLE `customer_feedback`
  ADD CONSTRAINT `fk_feedback_customer` FOREIGN KEY (`CustomerID`) REFERENCES `customer` (`CustomerID`) ON DELETE CASCADE;

--
-- Constraints for table `employeeattendance`
--
ALTER TABLE `employeeattendance`
  ADD CONSTRAINT `fk_attendance_employee` FOREIGN KEY (`EmployeeID`) REFERENCES `employee` (`EmployeeID`);

--
-- Constraints for table `inventory`
--
ALTER TABLE `inventory`
  ADD CONSTRAINT `fk_inventory_product` FOREIGN KEY (`ProductID`) REFERENCES `products` (`ProductID`),
  ADD CONSTRAINT `fk_inventory_supplier` FOREIGN KEY (`SupplierID`) REFERENCES `supplier` (`SupplierID`);

--
-- Constraints for table `inventory_batches`
--
ALTER TABLE `inventory_batches`
  ADD CONSTRAINT `fk_inventory_batches_ingredient` FOREIGN KEY (`IngredientID`) REFERENCES `ingredients` (`IngredientID`) ON UPDATE CASCADE;

--
-- Constraints for table `orderdetails`
--
ALTER TABLE `orderdetails`
  ADD CONSTRAINT `fk_orderdetails_order` FOREIGN KEY (`OrderID`) REFERENCES `orders` (`OrderID`),
  ADD CONSTRAINT `fk_orderdetails_product` FOREIGN KEY (`ProductID`) REFERENCES `products` (`ProductID`);

--
-- Constraints for table `orders`
--
ALTER TABLE `orders`
  ADD CONSTRAINT `fk_orders_customer` FOREIGN KEY (`CustomerID`) REFERENCES `customer` (`CustomerID`),
  ADD CONSTRAINT `fk_orders_employee` FOREIGN KEY (`EmployeeID`) REFERENCES `employee` (`EmployeeID`);

--
-- Constraints for table `payment`
--
ALTER TABLE `payment`
  ADD CONSTRAINT `fk_payment_order` FOREIGN KEY (`OrderID`) REFERENCES `orders` (`OrderID`);

--
-- Constraints for table `payroll`
--
ALTER TABLE `payroll`
  ADD CONSTRAINT `fk_payroll_employee` FOREIGN KEY (`EmployeeID`) REFERENCES `employee` (`EmployeeID`);

--
-- Constraints for table `product_ingredients`
--
ALTER TABLE `product_ingredients`
  ADD CONSTRAINT `fk_product_ingredients_ingredient` FOREIGN KEY (`IngredientID`) REFERENCES `ingredients` (`IngredientID`) ON UPDATE CASCADE,
  ADD CONSTRAINT `fk_product_ingredients_product` FOREIGN KEY (`ProductID`) REFERENCES `products` (`ProductID`) ON DELETE CASCADE ON UPDATE CASCADE;

--
-- Constraints for table `reservation`
--
ALTER TABLE `reservation`
  ADD CONSTRAINT `fk_reservation_customer` FOREIGN KEY (`CustomerID`) REFERENCES `customer` (`CustomerID`),
  ADD CONSTRAINT `fk_reservation_staff` FOREIGN KEY (`AssignedStaffID`) REFERENCES `employee` (`EmployeeID`);

--
-- Constraints for table `reservationpayment`
--
ALTER TABLE `reservationpayment`
  ADD CONSTRAINT `fk_respayment_reservation` FOREIGN KEY (`ReservationID`) REFERENCES `reservation` (`ReservationID`);

--
-- Constraints for table `reservation_items`
--
ALTER TABLE `reservation_items`
  ADD CONSTRAINT `fk_resitems_product` FOREIGN KEY (`ProductID`) REFERENCES `products` (`ProductID`) ON DELETE NO ACTION ON UPDATE CASCADE,
  ADD CONSTRAINT `fk_resitems_reservation` FOREIGN KEY (`ReservationID`) REFERENCES `reservation` (`ReservationID`) ON DELETE CASCADE ON UPDATE CASCADE;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
