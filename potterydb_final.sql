CREATE DATABASE IF NOT EXISTS `potterydb` /*!40100 DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci */;
USE `potterydb`;

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!50503 SET NAMES utf8mb4 */;
/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;

--
-- Table structure for table `timeslots`
--
DROP TABLE IF EXISTS `bookings`;
DROP TABLE IF EXISTS `timeslots`;
CREATE TABLE `timeslots` (
  `SlotID` int NOT NULL AUTO_INCREMENT,
  `SlotLabel` varchar(50) NOT NULL,
  PRIMARY KEY (`SlotID`),
  UNIQUE KEY `SlotLabel` (`SlotLabel`)
) ENGINE=InnoDB AUTO_INCREMENT=5 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

INSERT INTO `timeslots` (`SlotID`, `SlotLabel`) VALUES
(1, '8:00 AM - 10:00 AM'),
(2, '11:00 AM - 1:00 PM'),
(3, '3:00 PM - 5:00 PM'),
(4, '7:00 PM - 9:00 PM');

--
-- Table structure for table `users`
--
DROP TABLE IF EXISTS `users`;
CREATE TABLE `users` (
  `UserID` int NOT NULL AUTO_INCREMENT,
  `Username` varchar(50) NOT NULL,
  `Password` varchar(100) NOT NULL,
  `Role` varchar(30) NOT NULL,
  PRIMARY KEY (`UserID`),
  UNIQUE KEY `Username` (`Username`)
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

INSERT INTO `users` (`UserID`, `Username`, `Password`, `Role`) VALUES
(1, 'admin', 'admin123', 'Manager'),
(2, 'frontdesk1', 'staff123', 'Front Desk Staff'),
(3, 'frontdesk2', 'staff456', 'Front Desk Staff');

--
-- Table structure for table `bookings`
--
CREATE TABLE `bookings` (
  `BookingID` int NOT NULL AUTO_INCREMENT,
  `ORNumber` varchar(20) NOT NULL,
  `CustomerName` varchar(100) NOT NULL,
  `ContactNumber` varchar(20) NOT NULL,
  `BookingDate` date NOT NULL,
  `SlotID` int NOT NULL,
  `WheelsReserved` int NOT NULL,
  `TotalAmount` decimal(10,2) NOT NULL,
  `DownPayment` decimal(10,2) NOT NULL,
  `BalanceDue` decimal(10,2) NOT NULL,
  `PaymentMethod` varchar(30) NOT NULL,
  `PaymentStatus` varchar(30) NOT NULL DEFAULT 'Down Payment Paid',
  `BookingStatus` varchar(30) NOT NULL DEFAULT 'Confirmed',
  PRIMARY KEY (`BookingID`),
  UNIQUE KEY `ORNumber` (`ORNumber`),
  KEY `SlotID` (`SlotID`),
  CONSTRAINT `bookings_ibfk_1` FOREIGN KEY (`SlotID`) REFERENCES `timeslots` (`SlotID`)
) ENGINE=InnoDB AUTO_INCREMENT=27 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

INSERT INTO `bookings` (
  `BookingID`, `ORNumber`, `CustomerName`, `ContactNumber`, `BookingDate`, `SlotID`,
  `WheelsReserved`, `TotalAmount`, `DownPayment`, `BalanceDue`,
  `PaymentMethod`, `PaymentStatus`, `BookingStatus`
) VALUES
(1, 'OR-20261126-001', 'Maria Clara Santos', '09171234567', '2026-11-26', 1, 2, 2400.00, 1200.00, 0.00, 'GCash', 'Fully Paid', 'Confirmed'),
(2, 'OR-20261126-002', 'Juan Miguel Reyes', '09189876543', '2026-11-26', 2, 4, 4800.00, 2400.00, 0.00, 'Cash', 'Fully Paid', 'Confirmed'),
(3, 'OR-20261127-003', 'Angela Mae Cruz', '09205551234', '2026-11-27', 3, 3, 3600.00, 1800.00, 0.00, 'Bank Transfer', 'Fully Paid', 'Confirmed'),
(4, 'OR-20261129-004', 'Marlon Salino', '09182349874', '2026-11-29', 2, 2, 2400.00, 1200.00, 0.00, 'Cash', 'Fully Paid', 'Confirmed'),
(5, 'OR-20261201-005', 'Patricia Mae Villanueva', '09175428910', '2026-12-01', 1, 2, 2400.00, 1200.00, 0.00, 'GCash', 'Fully Paid', 'Confirmed'),
(6, 'OR-20261201-006', 'Gabriel Jose Mendoza', '09283910472', '2026-12-01', 2, 4, 4800.00, 2400.00, 0.00, 'Cash', 'Fully Paid', 'Confirmed'),
(7, 'OR-20261201-007', 'Clarissa Anne Tolentino', '09956123849', '2026-12-01', 3, 3, 3600.00, 1800.00, 0.00, 'Bank Transfer', 'Fully Paid', 'Confirmed'),
(8, 'OR-20261202-008', 'Rafael Antonio Navarro', '09184729103', '2026-12-02', 1, 5, 6000.00, 3000.00, 0.00, 'GCash', 'Fully Paid', 'Confirmed'),
(9, 'OR-20261202-009', 'Bianca Louise Soriano', '09398471025', '2026-12-02', 2, 2, 2400.00, 1200.00, 1200.00, 'Cash', 'Down Payment Paid', 'Cancelled'),
(10, 'OR-20261202-010', 'Lorenzo Miguel Aquino', '09162049817', '2026-12-02', 4, 6, 7200.00, 3600.00, 0.00, 'Bank Transfer', 'Fully Paid', 'Confirmed'),
(11, 'OR-20261203-011', 'Katrina Marie Fernandez', '09457812390', '2026-12-03', 1, 1, 1200.00, 600.00, 0.00, 'Cash', 'Fully Paid', 'Confirmed'),
(12, 'OR-20261203-012', 'Dominic Paolo Castillo', '09279183465', '2026-12-03', 3, 4, 4800.00, 2400.00, 0.00, 'GCash', 'Fully Paid', 'Confirmed'),
(13, 'OR-20261204-013', 'Sophia Grace Ramos', '09981234765', '2026-12-04', 2, 3, 3600.00, 1800.00, 0.00, 'GCash', 'Fully Paid', 'Confirmed'),
(14, 'OR-20261204-014', 'Christian Kyle Mercado', '09156392841', '2026-12-04', 4, 2, 2400.00, 1200.00, 1200.00, 'Cash', 'Down Payment Paid', 'Cancelled'),
(15, 'OR-20261205-015', 'Angelica Rose Domingo', '09364728190', '2026-12-05', 1, 4, 4800.00, 2400.00, 0.00, 'Bank Transfer', 'Fully Paid', 'Confirmed'),
(16, 'OR-20261205-016', 'Joshua Emmanuel Salazar', '09208475612', '2026-12-05', 2, 5, 6000.00, 3000.00, 0.00, 'GCash', 'Fully Paid', 'Confirmed'),
(17, 'OR-20261205-017', 'Denise Nicole Evangelista', '09771928374', '2026-12-05', 3, 2, 2400.00, 1200.00, 0.00, 'Cash', 'Fully Paid', 'Confirmed'),
(18, 'OR-20261206-018', 'Nathaniel Carlo Pascual', '09193847561', '2026-12-06', 1, 3, 3600.00, 1800.00, 1800.00, 'GCash', 'Down Payment Paid', 'Confirmed'),
(19, 'OR-20261206-019', 'Marielle Joy Alcantara', '09562839471', '2026-12-06', 2, 4, 4800.00, 2400.00, 2400.00, 'Cash', 'Down Payment Paid', 'Confirmed'),
(20, 'OR-20261206-020', 'Adrian Benedict Ocampo', '09214958372', '2026-12-06', 4, 2, 2400.00, 1200.00, 1200.00, 'Bank Transfer', 'Down Payment Paid', 'Confirmed'),
(21, 'OR-20261207-021', 'Camille Therese Galvez', '09178239401', '2026-12-07', 1, 4, 4800.00, 2400.00, 2400.00, 'GCash', 'Down Payment Paid', 'Confirmed'),
(22, 'OR-20261207-022', 'Vincent Lawrence Del Rosario', '09356192834', '2026-12-07', 1, 3, 3600.00, 1800.00, 1800.00, 'Cash', 'Down Payment Paid', 'Confirmed'),
(23, 'OR-20261207-023', 'Isabelle Marie Panganiban', '09994718293', '2026-12-07', 2, 5, 6000.00, 3000.00, 3000.00, 'Bank Transfer', 'Down Payment Paid', 'Confirmed'),
(24, 'OR-20261207-024', 'Jericho Daniel Manalo', '09268394012', '2026-12-07', 3, 2, 2400.00, 1200.00, 1200.00, 'GCash', 'Down Payment Paid', 'Confirmed'),
(25, 'OR-20261208-025', 'Hannah Beatrix De Guzman', '09182736450', '2026-12-08', 2, 4, 4800.00, 2400.00, 2400.00, 'Cash', 'Down Payment Paid', 'Confirmed'),
(26, 'OR-20261209-026', 'Tristan Paul Magbanua', '09475869102', '2026-12-09', 3, 6, 7200.00, 3600.00, 3600.00, 'GCash', 'Down Payment Paid', 'Confirmed');

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;

SELECT COUNT(*) AS TotalBookings FROM bookings;
