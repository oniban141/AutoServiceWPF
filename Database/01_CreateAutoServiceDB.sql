-- Скрипт создания и заполнения БД AutoServiceDB (из лабораторной работы № 3)
CREATE DATABASE AutoServiceDB;
GO
USE AutoServiceDB;
GO
CREATE TABLE ClientTypes (
TypeID INT IDENTITY(1,1) PRIMARY KEY,
TypeName NVARCHAR(30) NOT NULL UNIQUE
);
CREATE TABLE Clients (
ClientID INT IDENTITY(1,1) PRIMARY KEY,
FullName NVARCHAR(150) NOT NULL,
Phone NVARCHAR(20) NOT NULL UNIQUE,
Email NVARCHAR(100) NULL,
Address NVARCHAR(200) NULL,
TypeID INT NOT NULL,
RegDate DATE NOT NULL DEFAULT GETDATE(),
CONSTRAINT FK_Clients_Types FOREIGN KEY (TypeID) REFERENCES ClientTypes(TypeID)
);
CREATE TABLE Cars (
CarID INT IDENTITY(1,1) PRIMARY KEY,
PlateNumber NVARCHAR(15) NOT NULL UNIQUE,
VIN NVARCHAR(17) NOT NULL UNIQUE,
Brand NVARCHAR(50) NOT NULL,
Model NVARCHAR(50) NOT NULL,
Year INT NOT NULL CHECK (Year BETWEEN 1950 AND 2030),
Color NVARCHAR(30) NULL,
BodyType NVARCHAR(30) NULL,
EngineVolume DECIMAL(3,1) NULL CHECK (EngineVolume > 0),
FuelType NVARCHAR(20) NULL,
ClientID INT NOT NULL,
CONSTRAINT FK_Cars_Clients FOREIGN KEY (ClientID) REFERENCES Clients(ClientID)
);
CREATE TABLE Masters (
MasterID INT IDENTITY(1,1) PRIMARY KEY,
FullName NVARCHAR(150) NOT NULL,
Specialization NVARCHAR(50) NOT NULL,
Phone NVARCHAR(20) NULL,
HireDate DATE NOT NULL DEFAULT GETDATE(),
Grade INT NOT NULL CHECK (Grade BETWEEN 1 AND 6)
);
CREATE TABLE ServiceCategories (
CategoryID INT IDENTITY(1,1) PRIMARY KEY,
CategoryName NVARCHAR(50) NOT NULL UNIQUE
);
CREATE TABLE Services (
ServiceID INT IDENTITY(1,1) PRIMARY KEY,
ServiceName NVARCHAR(100) NOT NULL,
Description NVARCHAR(300) NULL,
Price DECIMAL(10,2) NOT NULL CHECK (Price >= 0),
DurationMin INT NOT NULL CHECK (DurationMin > 0),
CategoryID INT NOT NULL,
CONSTRAINT FK_Services_Categories FOREIGN KEY (CategoryID) REFERENCES ServiceCategories(CategoryID)
);
CREATE TABLE Parts (
PartID INT IDENTITY(1,1) PRIMARY KEY,
Article NVARCHAR(30) NOT NULL UNIQUE,
PartName NVARCHAR(100) NOT NULL,
Manufacturer NVARCHAR(50) NULL,
Unit NVARCHAR(10) NOT NULL DEFAULT N'шт',
PurchasePrice DECIMAL(10,2) NOT NULL CHECK (PurchasePrice >= 0),
SalePrice DECIMAL(10,2) NOT NULL CHECK (SalePrice >= 0),
StockQty INT NOT NULL DEFAULT 0 CHECK (StockQty >= 0),
MinStock INT NOT NULL DEFAULT 0 CHECK (MinStock >= 0)
);
CREATE TABLE WorkOrders (
OrderID INT IDENTITY(1,1) PRIMARY KEY,
OrderDate DATE NOT NULL DEFAULT GETDATE(),
PlannedDate DATE NULL,
ClosedDate DATE NULL,
CarID INT NOT NULL,
MasterID INT NOT NULL,
Status NVARCHAR(20) NOT NULL DEFAULT N'Открыт'
CHECK (Status IN (N'Открыт', N'В работе', N'Закрыт', N'Отменён')),
Reason NVARCHAR(300) NULL,
TotalAmount DECIMAL(12,2) NOT NULL DEFAULT 0 CHECK (TotalAmount >= 0),
CONSTRAINT FK_WO_Cars FOREIGN KEY (CarID) REFERENCES Cars(CarID),
CONSTRAINT FK_WO_Masters FOREIGN KEY (MasterID) REFERENCES Masters(MasterID),
CONSTRAINT CK_WO_Dates CHECK (PlannedDate IS NULL OR PlannedDate >= OrderDate),
CONSTRAINT CK_WO_Closed CHECK (ClosedDate IS NULL OR ClosedDate >= OrderDate)
);
CREATE TABLE OrderServices (
OrderID INT NOT NULL,
ServiceID INT NOT NULL,
Quantity INT NOT NULL DEFAULT 1 CHECK (Quantity > 0),
ActualPrice DECIMAL(10,2) NOT NULL CHECK (ActualPrice >= 0),
CONSTRAINT PK_OrderServices PRIMARY KEY (OrderID, ServiceID),
CONSTRAINT FK_OS_Orders FOREIGN KEY (OrderID) REFERENCES WorkOrders(OrderID),
CONSTRAINT FK_OS_Services FOREIGN KEY (ServiceID) REFERENCES Services(ServiceID)
);
CREATE TABLE OrderParts (
OrderID INT NOT NULL,
PartID INT NOT NULL,
Quantity INT NOT NULL DEFAULT 1 CHECK (Quantity > 0),
ActualPrice DECIMAL(10,2) NOT NULL CHECK (ActualPrice >= 0),
CONSTRAINT PK_OrderParts PRIMARY KEY (OrderID, PartID),
CONSTRAINT FK_OP_Orders FOREIGN KEY (OrderID) REFERENCES WorkOrders(OrderID),
CONSTRAINT FK_OP_Parts FOREIGN KEY (PartID) REFERENCES Parts(PartID)
);
CREATE TABLE Payments (
PaymentID INT IDENTITY(1,1) PRIMARY KEY,
OrderID INT NOT NULL UNIQUE,
PaymentDate DATE NOT NULL DEFAULT GETDATE(),
Amount DECIMAL(12,2) NOT NULL CHECK (Amount >= 0),
PaymentMethod NVARCHAR(20) NOT NULL
CHECK (PaymentMethod IN (N'Наличные', N'Карта', N'Безнал')),
Status NVARCHAR(20) NOT NULL DEFAULT N'Оплачен'
CHECK (Status IN (N'Оплачен', N'Не оплачен', N'Возврат')),
CONSTRAINT FK_Payments_Orders FOREIGN KEY (OrderID) REFERENCES WorkOrders(OrderID)
);

-- Тестовые данные
INSERT INTO ClientTypes (TypeName) VALUES
(N'Физическое лицо'), (N'Юридическое лицо'), (N'ИП'),
(N'Автопарк'), (N'Таксопарк');
INSERT INTO Clients (FullName, Phone, Email, Address, TypeID, RegDate) VALUES
(N'Иванов Иван Иванович', '+79001112233', 'ivanov@mail.ru', N'г. Москва, ул. Ленина, 1', 1, '2023-01-15'),
(N'ООО "Ромашка"', '+79002223344', 'romashka@mail.ru', N'г. Москва, ул. Мира, 10', 2, '2023-02-20'),
(N'Сидорова Анна Сергеевна', '+79003334455', 'sidorova@mail.ru', N'г. Химки, ул. Победы, 5', 1, '2023-03-10'),
(N'ИП Кузнецов Олег', '+79004445566', 'kuznetsov@mail.ru', N'г. Мытищи, ул. Садовая, 7', 3, '2023-04-05'),
(N'Таксопарк "Быстро"', '+79005556677', 'fast@taxi.ru', N'г. Москва, ш. Энтузиастов, 3',5, '2023-05-12');
INSERT INTO Cars (PlateNumber, VIN, Brand, Model, Year, Color, BodyType, EngineVolume, FuelType, ClientID) VALUES
(N'А123ВС77', 'XW8ZZZ61ZJG000001', N'Toyota', N'Camry', 2020, N'Белый', N'Седан', 2.5, N'Бензин', 1),
(N'В456ЕК50', 'XW8ZZZ61ZJG000002', N'Kia', N'Rio', 2019, N'Серый', N'Седан', 1.6, N'Бензин', 2),
(N'С789МН99', 'XW8ZZZ61ZJG000003', N'BMW', N'X5', 2021, N'Чёрный', N'Внедорожник',3.0, N'Дизель',3),
(N'Е012ОР78', 'XW8ZZZ61ZJG000004', N'Lada', N'Vesta', 2018, N'Синий', N'Седан', 1.6, N'Бензин', 4),
(N'К345ТУ47', 'XW8ZZZ61ZJG000005', N'Hyundai', N'Solaris', 2022, N'Красный', N'Седан', 1.4, N'Бензин', 5);
INSERT INTO Masters (FullName, Specialization, Phone, HireDate, Grade) VALUES
(N'Алексеев Алексей', N'Двигатели', '+79111111111', '2018-03-01', 5),
(N'Борисов Борис', N'Ходовая', '+79222222222', '2019-06-15', 4),
(N'Васильев Василий', N'Электрика', '+79333333333', '2020-09-20', 5),
(N'Григорьев Григорий',N'Кузовной', '+79444444444', '2021-01-10', 3),
(N'Дмитриев Дмитрий', N'Универсал', '+79555555555', '2022-02-25', 4);
INSERT INTO ServiceCategories (CategoryName) VALUES
(N'ТО'), (N'Ремонт'), (N'Диагностика'), (N'Шиномонтаж'), (N'Кузовные работы');
INSERT INTO Services (ServiceName, Description, Price, DurationMin, CategoryID) VALUES
(N'Замена масла', N'Замена моторного масла и масляного фильтра', 1500.00, 30, 1),
(N'Диагностика ходовой', N'Осмотр подвески на подъёмнике', 2000.00, 60, 3),
(N'Замена тормозных колодок', N'Замена передних/задних колодок', 3500.00, 90, 2),
(N'Компьютерная диагностика', N'Считывание ошибок ЭБУ', 2500.00, 45, 3),
(N'Шиномонтаж', N'Снятие/установка колёс, балансировка', 1200.00, 40, 4);
INSERT INTO Parts (Article, PartName, Manufacturer, Unit, PurchasePrice, SalePrice, StockQty, MinStock) VALUES
(N'ART-001', N'Масляный фильтр', N'Bosch', N'шт', 300.00, 500.00, 50, 10),
(N'ART-002', N'Тормозные колодки', N'Brembo', N'компл',1500.00,2500.00, 20, 5),
(N'ART-003', N'Моторное масло 5W-40', N'Mobil', N'л', 400.00, 700.00, 100, 20),
(N'ART-004', N'Свеча зажигания', N'NGK', N'шт', 200.00, 350.00, 80, 15),
(N'ART-005', N'Воздушный фильтр', N'Mann', N'шт', 400.00, 650.00, 30, 10);
INSERT INTO WorkOrders (OrderDate, PlannedDate, ClosedDate, CarID, MasterID, Status, Reason, TotalAmount) VALUES
('2024-05-01','2024-05-01','2024-05-01', 1, 1, N'Закрыт', N'Плановое ТО', 2500.00),
('2024-05-03','2024-05-04','2024-05-03', 2, 2, N'Закрыт', N'Скрип тормозов', 6000.00),
('2024-05-05','2024-05-07', NULL, 3, 3, N'В работе',N'Ошибка на панели', 2500.00),
('2024-05-07','2024-05-08', NULL, 4, 1, N'Открыт', N'Замена масла', 1500.00),
('2024-05-10','2024-05-10','2024-05-10', 5, 5, N'Закрыт', N'Шиномонтаж + ТО', 2700.00);
INSERT INTO OrderServices (OrderID, ServiceID, Quantity, ActualPrice) VALUES
(1, 1, 1, 1500.00),
(2, 2, 1, 2000.00), (2, 3, 1, 3500.00),
(3, 4, 1, 2500.00),
(4, 1, 1, 1500.00),
(5, 1, 1, 1500.00), (5, 5, 1, 1200.00);
INSERT INTO OrderParts (OrderID, PartID, Quantity, ActualPrice) VALUES
(1, 1, 1, 500.00), (1, 3, 1, 700.00),
(2, 2, 1, 2500.00),
(3, 4, 4, 350.00),
(4, 1, 1, 500.00), (4, 3, 1, 700.00),
(5, 5, 1, 650.00);
INSERT INTO Payments (OrderID, PaymentDate, Amount, PaymentMethod, Status) VALUES
(1, '2024-05-01', 2500.00, N'Карта', N'Оплачен'),
(2, '2024-05-03', 6000.00, N'Наличные',N'Оплачен'),
(3, '2024-05-06', 2500.00, N'Безнал', N'Не оплачен'),
(4, '2024-05-07', 1500.00, N'Карта', N'Не оплачен'),
(5, '2024-05-10', 2700.00, N'Наличные',N'Оплачен');
GO
