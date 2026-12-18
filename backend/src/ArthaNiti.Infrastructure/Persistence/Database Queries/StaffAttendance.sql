IF OBJECT_ID('dbo.StaffAttendance', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.StaffAttendance
    (
        AttendanceId INT IDENTITY(1,1) NOT NULL
            CONSTRAINT PK_StaffAttendance PRIMARY KEY,
        TenantId INT NOT NULL,
        StaffId INT NOT NULL,
        AttendanceDate DATE NOT NULL,
        CheckInTime DATETIME2(0) NOT NULL,
        CheckOutTime DATETIME2(0) NULL,
        WorkingHours AS
            (CASE
                WHEN CheckOutTime IS NULL THEN NULL
                ELSE CAST(ROUND(DATEDIFF(SECOND, CheckInTime, CheckOutTime) / 3600.0, 2) AS DECIMAL(9,2))
             END) PERSISTED,
        Status NVARCHAR(20) NOT NULL,
        CreatedAt DATETIME2(0) NOT NULL
            CONSTRAINT DF_StaffAttendance_CreatedAt DEFAULT SYSUTCDATETIME(),
        CreatedBy NVARCHAR(450) NULL,
        UpdatedAt DATETIME2(0) NULL,
        UpdatedBy NVARCHAR(450) NULL,
        CONSTRAINT UQ_StaffAttendance_StaffDate
            UNIQUE (StaffId, AttendanceDate),
        CONSTRAINT FK_StaffAttendance_Staff
            FOREIGN KEY (StaffId) REFERENCES dbo.Staff(StaffId)
    );
END;
