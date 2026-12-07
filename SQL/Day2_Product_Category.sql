
USE EcommerceFoundationDB;
GO

-- 1. Verify Foreign Key Relationship
SELECT
    fk.name AS ForeignKeyName,
    OBJECT_NAME(fk.parent_object_id) AS ChildTable,
    OBJECT_NAME(fk.referenced_object_id) AS ParentTable
FROM sys.foreign_keys fk;
GO

-- 2. Retrieve Products with Category Names
SELECT
    p.ProductId,
    p.ProductName,
    p.Price,
    c.CategoryName
FROM Products p
INNER JOIN Categories c
    ON p.CategoryId = c.CategoryId;
GO
