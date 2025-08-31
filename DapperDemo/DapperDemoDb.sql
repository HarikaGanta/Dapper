-- Addresses
CREATE TABLE Addresses (
    Id INT IDENTITY PRIMARY KEY,
    City NVARCHAR(100) NOT NULL
);

-- Users
CREATE TABLE Users (
    Id INT IDENTITY PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Email NVARCHAR(200) NULL,
    AddressId INT NULL,
    FOREIGN KEY (AddressId) REFERENCES Addresses(Id)
);

-- Orders
CREATE TABLE Orders (
    Id INT IDENTITY PRIMARY KEY,
    UserId INT NOT NULL,
    Total DECIMAL(10,2) NOT NULL,
    FOREIGN KEY (UserId) REFERENCES Users(Id)
);

-- Roles
CREATE TABLE Roles (
    Id INT IDENTITY PRIMARY KEY,
    Name NVARCHAR(50) NOT NULL
);

-- Seed data
INSERT INTO Addresses (City) VALUES ('New York'), ('London'), ('Paris');

INSERT INTO Users (Name, Email, AddressId)
VALUES 
('Alice', 'alice@example.com', 1),
('Bob', 'bob@example.com', 2),
('Charlie', 'charlie@example.com', 3);

INSERT INTO Orders (UserId, Total)
VALUES 
(1, 120.50),
(1, 85.00),
(2, 240.00);

INSERT INTO Roles (Name)
VALUES ('Admin'), ('User'), ('Manager');