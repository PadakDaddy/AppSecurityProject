CREATE DATABASE GlobalConnect;
use globalConnect; 
SELECT email FROM CustomerLogin;
SELECT * FROM CustomerLogin;
SELECT email, password FROM CustomerLogin;

SELECT * FROM products;

INSERT IGNORE INTO products 
(productCode, productName, catNumber, productImage, productVendor, productDescription, quantityInStock, buyPrice, MSRP) 
VALUES 
('WG-G-001', 'WebGoat Gold Coin', 1, 'goldcoin.png', 'WebGoat Corp', 'Limited edition physical gold coin for high-energy traders.', 500, 45.00, 50.00),
('WG-S-002', 'WebGoat Silver Coin', 1, 'silvercoin.png', 'WebGoat Corp', 'Pure silver coin with anti-tamper features.', 1000, 20.00, 25.00),
('WG-C-003', 'Corporate Access Card', 2, 'card.png', 'GlobalConnect', 'Digital membership card for administrative access.', 100, 80.00, 100.00),
('WG-B-004', 'Dopamine Badge', 1, 'badge.png', 'Red Bull Basement', 'Exclusive badge for innovation competition winners.', 50, 10.00, 15.00);

INSERT IGNORE INTO categories (catNumber, catName) VALUES 
(1, 'Coins & Collectibles'),
(2, 'Corporate Services');











INSERT INTO CustomerLogin (customerNumber, email, password) 
VALUES (009, 'test@test.com', MD5('password1111'));
ALTER TABLE CustomerLogin MODIFY COLUMN password VARCHAR(255);






UPDATE CustomerLogin 
SET password = 'ee11cbb19052e40b07aac0ca060c23ee' 
WHERE email = 'user@webgoat.com';

UPDATE CustomerLogin 
SET password = '084e0343a0486ff05530df6c705c8bb9' 
WHERE email = 'guest@webgoat.com';

UPDATE CustomerLogin 
SET password = '21232f297a57a5a743894a0e4a801fc3'
WHERE email = 'admin@webgoat.com';

UPDATE CustomerLogin 
SET password = '$2a$10$8.N6Xh.un07AL9PAWDvS0uNf6Yv9pY8v8B7mG4W3lK7a1y5H2Z6o6' 
WHERE email = 'matthew@test.com';

UPDATE CustomerLogin 
SET password = 'password1234' 
WHERE email = 'matthew@test.com';
COMMIT;

UPDATE CustomerLogin 
SET password = 'admin' 
WHERE email = 'admin@webgoat.com';
COMMIT;

UPDATE CustomerLogin 
SET password = 'guest' 
WHERE email = 'guest@webgoat.com';
COMMIT;

UPDATE CustomerLogin 
SET password = 'user' 
WHERE email = 'user@webgoat.com';
COMMIT;







UPDATE CustomerLogin 
SET customerNumber = 103 
WHERE email = 'matthew@test.com';
COMMIT;

CREATE TABLE Customers (password
  customerNumber INTEGER NOT NULL,
  customerName VARCHAR(50) NOT NULL,
  logoFileName VARCHAR(100) NULL,
  contactLastName VARCHAR(50) NOT NULL,
  contactFirstName VARCHAR(50) NOT NULL,
  phone VARCHAR(50) NOT NULL,
  addressLine1 VARCHAR(50) NOT NULL,
  addressLine2 VARCHAR(50) NULL,
  city VARCHAR(50) NOT NULL,
  state VARCHAR(50) NULL,
  postalCode VARCHAR(15) NULL,
  country VARCHAR(50) NOT NULL,
  salesRepEmployeeNumber INTEGER NULL,
  creditLimit DOUBLE NULL,
  PRIMARY KEY (customerNumber)
);

CREATE TABLE CustomerLogin (
	email VARCHAR(100) NOT NULL,
	customerNumber INTEGER NOT NULL,
	password VARCHAR(40) NOT NULL,
	question_id SMALLINT NULL,
	answer VARCHAR(50) NULL,
	PRIMARY KEY (email)
);

CREATE TABLE SecurityQuestions (
	question_id SMALLINT NOT NULL,
	question_text VARCHAR(400) NOT NULL,
	PRIMARY KEY (question_id)
);


CREATE TABLE Employees (
  employeeNumber INTEGER NOT NULL,
  lastName VARCHAR(50) NOT NULL,
  firstName VARCHAR(50) NOT NULL,
  extension VARCHAR(10) NOT NULL,
  email VARCHAR(100) NOT NULL,
  officeCode VARCHAR(10) NOT NULL,
  reportsTo INTEGER NULL,
  jobTitle VARCHAR(50) NOT NULL,
  PRIMARY KEY (employeeNumber)
);

CREATE TABLE Offices (
  officeCode VARCHAR(10) NOT NULL,
  city VARCHAR(50) NOT NULL,
  phone VARCHAR(50) NOT NULL,
  addressLine1 VARCHAR(50) NOT NULL,
  addressLine2 VARCHAR(50) NULL,
  state VARCHAR(50) NULL,
  country VARCHAR(50) NOT NULL,
  postalCode VARCHAR(15) NOT NULL,
  territory VARCHAR(10) NOT NULL,
  PRIMARY KEY (officeCode)
);

CREATE TABLE OrderDetails (
  orderNumber INTEGER NOT NULL,
  productCode VARCHAR(15) NOT NULL,
  quantityOrdered INTEGER NOT NULL,
  priceEach DOUBLE NOT NULL,
  orderLineNumber SMALLINT NOT NULL,
  PRIMARY KEY (orderNumber, productCode)
);

CREATE TABLE Orders (
  orderNumber INTEGER NOT NULL,
  orderDate DATETIME NOT NULL,
  requiredDate DATETIME NOT NULL,
  shippedDate DATETIME NULL,
  status VARCHAR(15) NOT NULL,
  comments TEXT NULL,
  customerNumber INTEGER NOT NULL,
  PRIMARY KEY (orderNumber)
);


CREATE TABLE Payments (
  customerNumber INTEGER NOT NULL,  
  cardType VARCHAR(50) NOT NULL,
  creditCardNumber VARCHAR(50) NOT NULL,
  verificationCode SMALLINT NOT NULL,
  cardExpirationMonth VARCHAR(3) NOT NULL,
  cardExpirationYear VARCHAR(5) NOT NULL,  
  confirmationCode VARCHAR(50) NOT NULL,
  paymentDate DATETIME NOT NULL,
  amount DOUBLE NOT NULL,
  PRIMARY KEY (customerNumber, confirmationCode)
);

CREATE TABLE Categories(
  catNumber INTEGER NOT NULL,
  catName VARCHAR(50) NOT NULL,
  catDesc TEXT NOT NULL,
  PRIMARY KEY (catNumber)
);

CREATE TABLE Products (
  productCode VARCHAR(15) NOT NULL,
  productName VARCHAR(200) NOT NULL,
  catNumber INTEGER NOT NULL,
  productImage VARCHAR(100) NOT NULL,
  productVendor VARCHAR(50) NOT NULL,
  productDescription TEXT NOT NULL,
  quantityInStock SMALLINT NOT NULL,
  buyPrice DOUBLE NOT NULL,
  MSRP DOUBLE NOT NULL,
  PRIMARY KEY (productCode)
);

CREATE TABLE Comments(
	commentNumber INTEGER NOT NULL,
	productCode VARCHAR(15) NOT NULL,
	email VARCHAR(100) NOT NULL,
	comment TEXT NOT NULL,
	PRIMARY KEY (commentNumber)
);


/******************************************************************************
 * Copyright (c) 2005 Actuate Corporation.
 * All rights reserved. This file and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http:/www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *  Actuate Corporation  - initial implementation
 *
 * Classic Models Inc. sample database developed as part of the
 * Eclipse BIRT Project. For more information, see http:/www.eclipse.org/birt
 *
 *******************************************************************************/

/* Loads the Classic Models tables using the MySQL LOAD command */

/* Preparing the load files for importing. Input file requirements:
     - Column order in the file must be the same as the columns in the table
     - Columns are Comma delimited
     - Text is quoted (")
     - NULL columns must be ,NULL,  ( ,, is not acceptable)
     - Dates must be in YYYY-MM-DDD format

   Input files expected in the datafiles direcory, parallel to this script.
*/


/* First make sure all the tables are empty */

DELETE FROM Customers;
DELETE FROM CustomerLogin;
DELETE FROM SecurityQuestions;
DELETE FROM Employees;
DELETE FROM Offices;
DELETE FROM OrderDetails;
DELETE FROM Orders;
DELETE FROM Payments;
DELETE FROM Products;
DELETE FROM Categories;
DELETE FROM Comments;

-- 기존 데이터 삭제 후 삽입
DELETE FROM CustomerLogin;
INSERT INTO CustomerLogin (email, customerNumber, password, question_id, answer) VALUES 
('admin@webgoat.com', 103, '21232f297a57a5a743894a0e4a801fc3', 1, 'admin'),
('user@webgoat.com', 112, 'ee11cbb19052e40b07aac0ca060c23ee', 2, 'user'),
('guest@webgoat.com', 124, '084e0343a0486ff05530df6c705c8bb9', 3, 'guest');

DELETE FROM Customers;
INSERT INTO Customers (customerNumber, customerName, contactLastName, contactFirstName, phone, addressLine1, city, country) VALUES 
(103, 'Atelier graphique', 'Schmitt', 'Carine', '40.32.2555', '54, rue Royale', 'Nantes', 'France'),
(112, 'Signal Gift Stores', 'King', 'Jean', '7025551838', '8489 Strong St.', 'Las Vegas', 'USA');

-- 1. 기존 주문 데이터 삭제 (깔끔하게 시작)
DELETE FROM Orders;

-- 2. 103번 고객(팀장님 계정)의 주문 데이터 넣기
INSERT INTO Orders (orderNumber, orderDate, requiredDate, status, customerNumber) VALUES 
(10001, '2026-03-20', '2026-03-27', 'Shipped', 103),
(10002, '2026-03-25', '2026-04-01', 'In Process', 103);

-- 3. 112번 고객(타인 계정 - 공격 대상)의 주문 데이터 넣기
INSERT INTO Orders (orderNumber, orderDate, requiredDate, status, customerNumber) VALUES 
(20001, '2026-03-15', '2026-03-22', 'Delivered', 112);

-- 1. root 사용자가 어디서 접속하든 옛날 방식으로 인증하게 합니다. (두 종류 다 실행)
ALTER USER 'root'@'localhost' IDENTIFIED WITH mysql_native_password BY 'Zzang789*';

-- 2. 아예 새로운 시연용 계정을 하나 만듭니다 (이게 가장 확실합니다)
CREATE USER 'connect'@'localhost' IDENTIFIED WITH mysql_native_password BY 'connect1234';
GRANT ALL PRIVILEGES ON GlobalConnect.* TO 'connect'@'localhost';

-- 3. 설정 즉시 반영
FLUSH PRIVILEGES;