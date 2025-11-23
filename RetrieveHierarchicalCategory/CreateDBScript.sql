------------------------------------------------------------
-- Create Database
------------------------------------------------------------
CREATE DATABASE CategoryDB;
GO

USE CategoryDB;
GO

------------------------------------------------------------
-- Create Categories Table
------------------------------------------------------------
CREATE TABLE Categories
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(200) NOT NULL,
    ParentId INT NULL,
    FOREIGN KEY (ParentId) REFERENCES Categories(Id)
);
GO

------------------------------------------------------------
-- Insert Minimal Category Tree (5 Levels Deep)
------------------------------------------------------------

-- Level 0
INSERT INTO Categories (Name, ParentId) VALUES
('Electronics', NULL);

-- Level 1
INSERT INTO Categories (Name, ParentId) VALUES
('Computers', 1);

-- Level 2
INSERT INTO Categories (Name, ParentId) VALUES
('Laptops', 2);

-- Level 3
INSERT INTO Categories (Name, ParentId) VALUES
('Gaming Laptops', 3);

-- Level 4
INSERT INTO Categories (Name, ParentId) VALUES
('High-End Gaming Laptops', 4);

-- Level 5
INSERT INTO Categories (Name, ParentId) VALUES
('Ultra Performance Series', 5);
GO

------------------------------------------------------------
-- Stored Procedure: GetCategoryTree
------------------------------------------------------------
CREATE PROCEDURE GetCategoryTree
AS
BEGIN
    WITH CTE AS (
        SELECT Id, Name, ParentId, 0 AS Level
        FROM Categories
        WHERE ParentId IS NULL

        UNION ALL

        SELECT c.Id, c.Name, c.ParentId, CTE.Level + 1
        FROM Categories c
        INNER JOIN CTE ON c.ParentId = CTE.Id
    )
    SELECT Id, Name, ParentId, Level
    FROM CTE
    ORDER BY Level, ParentId, Name;
END
GO
