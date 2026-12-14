//creating database
CREATE DATABASE StoreDB;
GO

USE StoreDB;
GO

//creating table products
CREATE TABLE Products
(
    ProductId INT IDENTITY(1,1) PRIMARY KEY,
    ProductName NVARCHAR(100),
    Price DECIMAL(10,2),
    Stock INT
);

//creating table orders
CREATE TABLE Orders
(
    OrderId INT IDENTITY(1,1) PRIMARY KEY,
    ProductId INT,
    Quantity INT,

    FOREIGN KEY(ProductId)
    REFERENCES Products(ProductId)
);

//inserting values into products table
INSERT INTO Products(ProductName,Price,Stock)
VALUES
('Laptop',50000,10),
('Keyboard',1200,20),
('Mouse',700,50);

//checking output
SELECT * FROM Products;