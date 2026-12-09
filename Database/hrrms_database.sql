-- ============================================================================
-- Hotel Reservation and Room Management System (HRRMS)
-- StudentDetails - MySQL 8.0 or later
--
-- This ONE script (1) creates the database and the 6 tables and
-- (2) inserts the sample data.
-- How to run: open it in MySQL Workbench and click Execute, or in a terminal:
--     mysql -u root -p < hrrms_database.sql
-- WARNING: it drops hrrms_db first, so any existing data in that database is lost.
-- ============================================================================

DROP DATABASE IF EXISTS hrrms_db;
CREATE DATABASE hrrms_db CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE hrrms_db;

-- ----------------------------------------------------------------------------
-- 1. TABLES  (the table and column names match the C# Models)
-- ----------------------------------------------------------------------------

-- Staff accounts used on the Login page
CREATE TABLE Users (
    UserId        INT AUTO_INCREMENT PRIMARY KEY,
    Username      VARCHAR(50)  NOT NULL UNIQUE,
    PasswordHash  VARCHAR(64)  NOT NULL,                 -- SHA-256 hash, never plain text
    FullName      VARCHAR(100) NOT NULL,
    Role          VARCHAR(20)  NOT NULL,
    CONSTRAINT CK_Users_Role CHECK (Role IN ('Administrator', 'Receptionist'))
);

-- Guests
CREATE TABLE Guests (
    GuestId        INT AUTO_INCREMENT PRIMARY KEY,
    FirstName      VARCHAR(50)  NOT NULL,
    LastName       VARCHAR(50)  NOT NULL,
    ContactNumber  VARCHAR(20)  NOT NULL,
    Email          VARCHAR(100) NULL,
    Address        VARCHAR(200) NULL
);

-- Room types (category, capacity, rate per night)
CREATE TABLE RoomTypes (
    RoomTypeId    INT AUTO_INCREMENT PRIMARY KEY,
    Name          VARCHAR(50)   NOT NULL UNIQUE,
    Description   VARCHAR(255)  NULL,
    Capacity      INT           NOT NULL,
    RatePerNight  DECIMAL(10,2) NOT NULL,
    CONSTRAINT CK_RoomTypes_Capacity CHECK (Capacity >= 1),
    CONSTRAINT CK_RoomTypes_Rate CHECK (RatePerNight > 0)
);

-- Rooms
CREATE TABLE Rooms (
    RoomId      INT AUTO_INCREMENT PRIMARY KEY,
    RoomNumber  VARCHAR(10) NOT NULL UNIQUE,
    RoomTypeId  INT         NOT NULL,
    Status      VARCHAR(20) NOT NULL DEFAULT 'Available',
    CONSTRAINT CK_Rooms_Status CHECK (Status IN ('Available', 'Occupied', 'Maintenance')),
    CONSTRAINT FK_Rooms_RoomTypes FOREIGN KEY (RoomTypeId) REFERENCES RoomTypes (RoomTypeId)
);

-- Reservations
CREATE TABLE Reservations (
    ReservationId    INT AUTO_INCREMENT PRIMARY KEY,
    GuestId          INT           NOT NULL,
    RoomId           INT           NOT NULL,
    CheckInDate      DATE          NOT NULL,
    CheckOutDate     DATE          NOT NULL,
    NumberOfGuests   INT           NOT NULL DEFAULT 1,
    SpecialRequests  VARCHAR(300)  NULL,
    Status           VARCHAR(20)   NOT NULL DEFAULT 'Confirmed',
    TotalCost        DECIMAL(10,2) NOT NULL,
    PaymentStatus    VARCHAR(20)   NOT NULL DEFAULT 'Unpaid',
    ActualCheckIn    DATETIME      NULL,
    ActualCheckOut   DATETIME      NULL,
    CreatedByUserId  INT           NULL,
    CreatedAt        DATETIME      NOT NULL,
    UpdatedByUserId  INT           NULL,
    UpdatedAt        DATETIME      NULL,
    CONSTRAINT CK_Reservations_Dates  CHECK (CheckOutDate > CheckInDate),
    CONSTRAINT CK_Reservations_Guests CHECK (NumberOfGuests >= 1),
    CONSTRAINT CK_Reservations_Status CHECK (Status IN ('Confirmed', 'Checked-in', 'Checked-out', 'Cancelled')),
    CONSTRAINT CK_Reservations_PayStatus CHECK (PaymentStatus IN ('Unpaid', 'Partial', 'Paid')),
    CONSTRAINT FK_Reservations_Guests  FOREIGN KEY (GuestId) REFERENCES Guests (GuestId),
    CONSTRAINT FK_Reservations_Rooms   FOREIGN KEY (RoomId)  REFERENCES Rooms (RoomId),
    CONSTRAINT FK_Reservations_Created FOREIGN KEY (CreatedByUserId) REFERENCES Users (UserId) ON DELETE SET NULL,
    CONSTRAINT FK_Reservations_Updated FOREIGN KEY (UpdatedByUserId) REFERENCES Users (UserId) ON DELETE SET NULL
);

-- Payments
CREATE TABLE Payments (
    PaymentId         INT AUTO_INCREMENT PRIMARY KEY,
    ReservationId     INT           NOT NULL,
    Amount            DECIMAL(10,2) NOT NULL,
    PaymentDate       DATE          NOT NULL,
    Method            VARCHAR(20)   NOT NULL,
    RecordedByUserId  INT           NULL,
    RecordedAt        DATETIME      NOT NULL,
    CONSTRAINT CK_Payments_Amount CHECK (Amount > 0),
    CONSTRAINT CK_Payments_Method CHECK (Method IN ('Cash', 'Card', 'Online Transfer')),
    CONSTRAINT FK_Payments_Reservations FOREIGN KEY (ReservationId) REFERENCES Reservations (ReservationId),
    CONSTRAINT FK_Payments_Users FOREIGN KEY (RecordedByUserId) REFERENCES Users (UserId) ON DELETE SET NULL
);

-- Helps the availability (overlap) check
CREATE INDEX IX_Reservations_Room_Dates ON Reservations (RoomId, CheckInDate, CheckOutDate);

-- ----------------------------------------------------------------------------
-- 2. SAMPLE DATA
-- Dates are relative to today (CURDATE) so the Home page always has
-- arrivals and departures to show.
-- ----------------------------------------------------------------------------

-- Users. Login accounts:   admin / Admin@123      (Administrator)
--                          reception / Reception@123 (Receptionist)
-- SHA2(text, 256) gives the same hash that the C# PasswordHelper produces.
INSERT INTO Users (UserId, Username, PasswordHash, FullName, Role) VALUES
(1, 'admin',     SHA2('Admin@123', 256),     'Hotel Administrator', 'Administrator'),
(2, 'reception', SHA2('Reception@123', 256), 'Front Desk Receptionist', 'Receptionist');

INSERT INTO RoomTypes (RoomTypeId, Name, Description, Capacity, RatePerNight) VALUES
(1, 'Standard', 'Cozy room with one double bed, air-conditioning, and TV.', 2, 1500.00),
(2, 'Deluxe',   'Larger room with a queen bed, work desk, and city view.',   3, 2500.00),
(3, 'Family',   'Spacious room with two double beds for the whole family.',  4, 3500.00),
(4, 'Suite',    'Premium suite with living area, king bed, and bathtub.',    4, 5500.00);

INSERT INTO Rooms (RoomId, RoomNumber, RoomTypeId, Status) VALUES
(1,  '101', 1, 'Occupied'),      -- reservation 1 is checked in
(2,  '102', 1, 'Available'),
(3,  '103', 1, 'Available'),
(4,  '104', 1, 'Maintenance'),   -- not offered for reservations
(5,  '201', 2, 'Occupied'),      -- reservation 2 is checked in
(6,  '202', 2, 'Available'),
(7,  '203', 2, 'Available'),
(8,  '301', 3, 'Available'),
(9,  '302', 3, 'Available'),
(10, '303', 3, 'Available'),
(11, '401', 4, 'Available'),
(12, '402', 4, 'Available');

INSERT INTO Guests (GuestId, FirstName, LastName, ContactNumber, Email, Address) VALUES
(1, 'Maria',  'Santos',    '0917-123-4567', 'maria.santos@gmail.com', 'Banilad, Cebu City'),
(2, 'Juan',   'Dela Cruz', '0918-234-5678', 'juan.delacruz@gmail.com', 'Lahug, Cebu City'),
(3, 'Ana',    'Reyes',     '0919-345-6789', 'ana.reyes@gmail.com', 'Mandaue City, Cebu'),
(4, 'Pedro',  'Garcia',    '0920-456-7890', 'pedro.garcia@gmail.com', 'Talisay City, Cebu'),
(5, 'Liza',   'Mendoza',   '0921-567-8901', 'liza.mendoza@gmail.com',  'Lapu-Lapu City, Cebu');

-- Reservations: every status is represented.
-- TotalCost = nights x rate per night of the room type.
INSERT INTO Reservations
(ReservationId, GuestId, RoomId, CheckInDate, CheckOutDate, NumberOfGuests, SpecialRequests, Status, TotalCost, PaymentStatus, ActualCheckIn, ActualCheckOut, CreatedByUserId, CreatedAt, UpdatedByUserId, UpdatedAt) VALUES
-- 1: Checked-in, Standard 101, 3 nights x 1500 = 4500, partly paid
(1, 1, 1,  DATE_ADD(CURDATE(), INTERVAL -2 DAY),  DATE_ADD(CURDATE(), INTERVAL 1 DAY),  2, 'Extra pillows',          'Checked-in',  4500.00, 'Partial', DATE_ADD(NOW(), INTERVAL -2 DAY), NULL, 2, DATE_ADD(NOW(), INTERVAL -5 DAY), 2, DATE_ADD(NOW(), INTERVAL -2 DAY)),
-- 2: Checked-in, Deluxe 201, 1 night x 2500 = 2500, fully paid (departure today)
(2, 2, 5,  DATE_ADD(CURDATE(), INTERVAL -1 DAY),  CURDATE(),                              2, NULL,                     'Checked-in',  2500.00, 'Paid',    DATE_ADD(NOW(), INTERVAL -1 DAY), NULL, 2, DATE_ADD(NOW(), INTERVAL -4 DAY), 2, DATE_ADD(NOW(), INTERVAL -1 DAY)),
-- 3: Confirmed, Standard 102, 2 nights x 1500 = 3000, unpaid (arrival today)
(3, 3, 2,  CURDATE(),                              DATE_ADD(CURDATE(), INTERVAL 2 DAY),   2, 'Late arrival around 9 PM','Confirmed',   3000.00, 'Unpaid',  NULL, NULL, 2, DATE_ADD(NOW(), INTERVAL -3 DAY), NULL, NULL),
-- 4: Confirmed, Family 301, 3 nights x 3500 = 10500, partly paid
(4, 4, 8,  DATE_ADD(CURDATE(), INTERVAL 3 DAY),   DATE_ADD(CURDATE(), INTERVAL 6 DAY),   4, 'Baby crib',              'Confirmed',  10500.00, 'Partial', NULL, NULL, 1, DATE_ADD(NOW(), INTERVAL -2 DAY), NULL, NULL),
-- 5: Confirmed, Suite 401, 3 nights x 5500 = 16500, unpaid
(5, 5, 11, DATE_ADD(CURDATE(), INTERVAL 10 DAY),  DATE_ADD(CURDATE(), INTERVAL 13 DAY),  2, 'Anniversary decoration', 'Confirmed',  16500.00, 'Unpaid',  NULL, NULL, 2, DATE_ADD(NOW(), INTERVAL -1 DAY), NULL, NULL),
-- 6: Checked-out, Deluxe 202, 3 nights x 2500 = 7500, paid
(6, 3, 6,  DATE_ADD(CURDATE(), INTERVAL -6 DAY),  DATE_ADD(CURDATE(), INTERVAL -3 DAY),  2, NULL,                     'Checked-out',  7500.00, 'Paid',   DATE_ADD(NOW(), INTERVAL -6 DAY), DATE_ADD(NOW(), INTERVAL -3 DAY), 1, DATE_ADD(NOW(), INTERVAL -9 DAY), 1, DATE_ADD(NOW(), INTERVAL -3 DAY)),
-- 7: Checked-out, Standard 103, 2 nights x 1500 = 3000, paid
(7, 4, 3,  DATE_ADD(CURDATE(), INTERVAL -10 DAY), DATE_ADD(CURDATE(), INTERVAL -8 DAY),  1, NULL,                     'Checked-out',  3000.00, 'Paid',   DATE_ADD(NOW(), INTERVAL -10 DAY), DATE_ADD(NOW(), INTERVAL -8 DAY), 2, DATE_ADD(NOW(), INTERVAL -12 DAY), 2, DATE_ADD(NOW(), INTERVAL -8 DAY)),
-- 8: Cancelled, Family 302, 2 nights x 3500 = 7000, unpaid
(8, 5, 9,  DATE_ADD(CURDATE(), INTERVAL 5 DAY),   DATE_ADD(CURDATE(), INTERVAL 7 DAY),   3, NULL,                     'Cancelled',    7000.00, 'Unpaid', NULL, NULL, 2, DATE_ADD(NOW(), INTERVAL -4 DAY), 2, DATE_ADD(NOW(), INTERVAL -1 DAY)),
-- 9: Confirmed, Deluxe 203, 1 night x 2500 = 2500, unpaid (arrives tomorrow)
(9, 1, 7,  DATE_ADD(CURDATE(), INTERVAL 1 DAY),   DATE_ADD(CURDATE(), INTERVAL 2 DAY),   2, NULL,                     'Confirmed',    2500.00, 'Unpaid', NULL, NULL, 2, DATE_ADD(NOW(), INTERVAL -1 DAY), NULL, NULL),
-- 10: Checked-out, Suite 402, 3 nights x 5500 = 16500, paid
(10, 2, 12, DATE_ADD(CURDATE(), INTERVAL -20 DAY), DATE_ADD(CURDATE(), INTERVAL -17 DAY), 2, 'Quiet room',            'Checked-out', 16500.00, 'Paid',   DATE_ADD(NOW(), INTERVAL -20 DAY), DATE_ADD(NOW(), INTERVAL -17 DAY), 1, DATE_ADD(NOW(), INTERVAL -25 DAY), 1, DATE_ADD(NOW(), INTERVAL -17 DAY));
-- Payments: Unpaid (3, 5, 9), Partial (1, 4), Paid (2, 6, 7, 10)
INSERT INTO Payments (PaymentId, ReservationId, Amount, PaymentDate, Method, RecordedByUserId, RecordedAt) VALUES
(1, 1,  2000.00, DATE_ADD(CURDATE(), INTERVAL -2 DAY),  'Cash',            2, DATE_ADD(NOW(), INTERVAL -2 DAY)),
(2, 2,  1000.00, DATE_ADD(CURDATE(), INTERVAL -1 DAY),  'Cash',            2, DATE_ADD(NOW(), INTERVAL -1 DAY)),
(3, 2,  1500.00, CURDATE(),                              'Card',            2, NOW()),
(4, 4,  3000.00, DATE_ADD(CURDATE(), INTERVAL -1 DAY),  'Online Transfer', 1, DATE_ADD(NOW(), INTERVAL -1 DAY)),
(5, 6,  7500.00, DATE_ADD(CURDATE(), INTERVAL -3 DAY),  'Card',            1, DATE_ADD(NOW(), INTERVAL -3 DAY)),
(6, 7,  3000.00, DATE_ADD(CURDATE(), INTERVAL -8 DAY),  'Cash',            2, DATE_ADD(NOW(), INTERVAL -8 DAY)),
(7, 10, 8000.00, DATE_ADD(CURDATE(), INTERVAL -20 DAY), 'Online Transfer', 1, DATE_ADD(NOW(), INTERVAL -20 DAY)),
(8, 10, 8500.00, DATE_ADD(CURDATE(), INTERVAL -17 DAY), 'Cash',            1, DATE_ADD(NOW(), INTERVAL -17 DAY));

-- Quick check (optional): row count of each table
-- SELECT 'Users' t, COUNT(*) c FROM Users UNION ALL SELECT 'Guests', COUNT(*) FROM Guests
-- UNION ALL SELECT 'RoomTypes', COUNT(*) FROM RoomTypes UNION ALL SELECT 'Rooms', COUNT(*) FROM Rooms
-- UNION ALL SELECT 'Reservations', COUNT(*) FROM Reservations UNION ALL SELECT 'Payments', COUNT(*) FROM Payments;
