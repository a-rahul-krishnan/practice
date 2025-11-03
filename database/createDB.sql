CREATE TABLE Orders(
OrderId INT IDENTITY(1,1) PRIMARY KEY,
CustomerName VARCHAR(100) NOT NULL,
OrderDate DATETIME NOT NULL DEFAULT GETDATE(),
Total DECIMAL(10,2) NOT NULL CHECK (Total>=0)
);
GO

INSERT INTO Orders (CustomerName, OrderDate, Total) 
VALUES 
('John Doe', '2025-10-30', 2500.00), 
('Mary Jane', '2025-10-31', 4200.75), 
('Chris Evans', '2025-11-01', 1250.50);