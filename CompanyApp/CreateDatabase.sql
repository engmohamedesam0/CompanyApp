
CREATE DATABASE CompanyDB;
GO

USE CompanyDB;
GO

-- Departments Table
CREATE TABLE Departments (
    DepartmentID INT PRIMARY KEY IDENTITY(1,1),
    Name         NVARCHAR(100) NOT NULL
);
GO

-- Employees Table
CREATE TABLE Employees (
    EmployeeID   INT PRIMARY KEY IDENTITY(1,1),
    FirstName    NVARCHAR(50)  NOT NULL,
    LastName     NVARCHAR(50)  NOT NULL,
    DepartmentID INT           NOT NULL,
    CONSTRAINT FK_Employees_Departments
        FOREIGN KEY (DepartmentID) REFERENCES Departments(DepartmentID)
);
GO

CREATE INDEX IX_Employees_DepartmentID ON Employees(DepartmentID);
GO

-- Projects Table
CREATE TABLE Projects (
    ProjectID   INT PRIMARY KEY IDENTITY(1,1),
    Name        NVARCHAR(100) NOT NULL,
    StartDate   DATE          NOT NULL,
    EndDate     DATE          NULL
);
GO

-- EmployeeProjects (Junction )
CREATE TABLE EmployeeProjects (
    EmployeeID INT          NOT NULL,
    ProjectID  INT          NOT NULL,
    Role       NVARCHAR(50) NOT NULL,
    CONSTRAINT PK_EmployeeProjects PRIMARY KEY (EmployeeID, ProjectID),
    CONSTRAINT FK_EmployeeProjects_Employees
        FOREIGN KEY (EmployeeID) REFERENCES Employees(EmployeeID),
    CONSTRAINT FK_EmployeeProjects_Projects
        FOREIGN KEY (ProjectID)  REFERENCES Projects(ProjectID)
);
GO

CREATE INDEX IX_EmployeeProjects_ProjectID ON EmployeeProjects(ProjectID);
GO

PRINT 'CompanyDB created successfully!';
