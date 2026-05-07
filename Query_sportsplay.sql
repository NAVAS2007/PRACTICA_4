-- =========================================
-- CREAR BASE DE DATOS EN MYSQL
-- =========================================

CREATE DATABASE SportsPlay;
USE SportsPlay;

-- =========================================
-- TABLA CATEGORY
-- =========================================

CREATE TABLE Category (
    CategoryID INT AUTO_INCREMENT PRIMARY KEY,
    Category VARCHAR(50)
);

-- =========================================
-- TABLA CUSTOMER
-- =========================================

CREATE TABLE Customer (
    CustomerID INT AUTO_INCREMENT PRIMARY KEY,
    LastName VARCHAR(50),
    FirstName VARCHAR(50),
    MiddleInitial CHAR(1),
    Address VARCHAR(50),
    City VARCHAR(50),
    State CHAR(2),
    ZipCode VARCHAR(5),
    Phone VARCHAR(20),
    EmailAddress VARCHAR(50),
    Password VARCHAR(10),
    Notes TEXT
);

-- =========================================
-- TABLA EMPLOYEE
-- =========================================

CREATE TABLE Employee (
    EmployeeID INT AUTO_INCREMENT PRIMARY KEY,
    LastName VARCHAR(50),
    FirstName VARCHAR(50),
    MiddleInitial CHAR(1),
    Address VARCHAR(50),
    City VARCHAR(50),
    State CHAR(2),
    ZipCode VARCHAR(5),
    Phone VARCHAR(20),
    EmailAddress VARCHAR(50),
    Password VARCHAR(10),
    Status CHAR(1)
);

-- =========================================
-- TABLA SHIPPER
-- =========================================

CREATE TABLE Shipper (
    ShipperID INT AUTO_INCREMENT PRIMARY KEY,
    Shipper VARCHAR(50),
    PointOfContact VARCHAR(50),
    Address VARCHAR(50),
    City VARCHAR(50),
    State CHAR(2),
    ZipCode VARCHAR(5),
    Phone VARCHAR(20),
    EmailAddress VARCHAR(50)
);

-- =========================================
-- TABLA SUPPLIER
-- =========================================

CREATE TABLE Supplier (
    SupplierID INT AUTO_INCREMENT PRIMARY KEY,
    Supplier VARCHAR(50),
    PointOfContact VARCHAR(50),
    Address VARCHAR(50),
    City VARCHAR(50),
    State CHAR(2),
    ZipCode VARCHAR(5),
    Phone VARCHAR(20),
    EmailAddress VARCHAR(50)
);

-- =========================================
-- TABLA PRODUCT
-- =========================================

CREATE TABLE Product (
    ProductID INT AUTO_INCREMENT PRIMARY KEY,
    CategoryID INT,
    SupplierID INT,
    Product VARCHAR(50),
    Description TEXT,
    Image VARCHAR(50),
    Price DECIMAL(18,2),
    NumberInStock TINYINT,
    NumberOnOrder TINYINT,
    ReorderLevel TINYINT,

    CONSTRAINT FK_Product_Category
        FOREIGN KEY (CategoryID)
        REFERENCES Category(CategoryID),

    CONSTRAINT FK_Product_Supplier
        FOREIGN KEY (SupplierID)
        REFERENCES Supplier(SupplierID)
);

-- =========================================
-- TABLA `Order`
-- (ORDER es palabra reservada en MySQL)
-- =========================================

CREATE TABLE Orders (
    OrderID INT AUTO_INCREMENT PRIMARY KEY,
    CustomerID INT,
    EmployeeID INT,
    ShipperID INT,
    Date DATE,
    LastName VARCHAR(50),
    FirstName VARCHAR(50),
    MiddleInitial CHAR(1),
    Address VARCHAR(50),
    City VARCHAR(50),
    State CHAR(2),
    ZipCode VARCHAR(5),
    Phone VARCHAR(20),

    CONSTRAINT FK_Order_Customer
        FOREIGN KEY (CustomerID)
        REFERENCES Customer(CustomerID),

    CONSTRAINT FK_Order_Employee
        FOREIGN KEY (EmployeeID)
        REFERENCES Employee(EmployeeID),

    CONSTRAINT FK_Order_Shipper
        FOREIGN KEY (ShipperID)
        REFERENCES Shipper(ShipperID)
);

-- =========================================
-- TABLA ORDERLINE
-- =========================================

CREATE TABLE OrderLine (
    OrderLineID INT AUTO_INCREMENT PRIMARY KEY,
    OrderID INT,
    ProductID INT,
    Price DECIMAL(18,2),
    Quantity TINYINT,

    CONSTRAINT FK_OrderLine_Order
        FOREIGN KEY (OrderID)
        REFERENCES Orders(OrderID)
        ON DELETE CASCADE,

    CONSTRAINT FK_OrderLine_Product
        FOREIGN KEY (ProductID)
        REFERENCES Product(ProductID)
);

-- =========================================
-- PROCEDURE: EmployeeLogin
-- =========================================

DELIMITER //

CREATE PROCEDURE EmployeeLogin(
    IN p_EmailAddress VARCHAR(50),
    IN p_Password VARCHAR(10)
)
BEGIN
    SELECT 
        EmployeeID,
        CONCAT(FirstName, ' ', MiddleInitial, ' ', LastName) AS FullName
    FROM Employee
    WHERE EmailAddress = p_EmailAddress
      AND Password = p_Password;
END //

DELIMITER ;

-- =========================================
-- PROCEDURE: ProductModify
-- =========================================

DELIMITER //

CREATE PROCEDURE ProductModify(
    IN p_ProductID INT,
    IN p_CategoryID INT,
    IN p_SupplierID INT,
    IN p_Product VARCHAR(50),
    IN p_Description TEXT,
    IN p_Image VARCHAR(50),
    IN p_Price DECIMAL(18,2),
    IN p_NumberInStock TINYINT,
    IN p_NumberOnOrder TINYINT,
    IN p_ReorderLevel TINYINT
)
BEGIN
    UPDATE Product
    SET
        CategoryID = p_CategoryID,
        SupplierID = p_SupplierID,
        Product = p_Product,
        Description = p_Description,
        Image = p_Image,
        Price = p_Price,
        NumberInStock = p_NumberInStock,
        NumberOnOrder = p_NumberOnOrder,
        ReorderLevel = p_ReorderLevel
    WHERE ProductID = p_ProductID;
END //

DELIMITER ;
