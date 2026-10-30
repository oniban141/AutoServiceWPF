-- Таблицы ролей и пользователей для авторизации в приложении
-- Выполнять после 01_CreateAutoServiceDB.sql
USE AutoServiceDB;
GO

CREATE TABLE Roles (
RoleID INT IDENTITY(1,1) PRIMARY KEY,
RoleName NVARCHAR(30) NOT NULL UNIQUE
);

CREATE TABLE Users (
UserID INT IDENTITY(1,1) PRIMARY KEY,
Login NVARCHAR(50) NOT NULL UNIQUE,
PasswordHash NVARCHAR(64) NOT NULL,
RoleID INT NOT NULL,
ClientID INT NULL,
IsActive BIT NOT NULL DEFAULT 1,
CONSTRAINT FK_Users_Roles FOREIGN KEY (RoleID) REFERENCES Roles(RoleID),
CONSTRAINT FK_Users_Clients FOREIGN KEY (ClientID) REFERENCES Clients(ClientID)
);

INSERT INTO Roles (RoleName) VALUES
(N'Администратор'), (N'Менеджер'), (N'Клиент');

-- Пароли хранятся в виде SHA-256: admin123, manager123, client123
INSERT INTO Users (Login, PasswordHash, RoleID, ClientID) VALUES
(N'admin', '240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9', 1, NULL),
(N'manager', '866485796cfa8d7c0cf7111640205b83076433547577511d81f8030ae99ecea5', 2, NULL),
(N'ivanov', '186474c1f2c2f735a54c2cf82ee8e87f2a5cd30940e280029363fecedfc5328c', 3, 1);
GO
