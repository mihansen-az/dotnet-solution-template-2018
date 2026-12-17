CREATE TABLE dbo.ListItemType (
    ListItemTypeId INT IDENTITY NOT NULL,
    EnumName VARCHAR(100) NOT NULL,
    DisplayName NVARCHAR(200) NOT NULL,
    Description NVARCHAR(1000) NULL,
    IsReadOnly BIT DEFAULT ((0)) NOT NULL,
    IsActive BIT DEFAULT ((1)) NOT NULL,
    CONSTRAINT PK_ListItemType_ListItemTypeId PRIMARY KEY CLUSTERED (ListItemTypeId ASC),
    CONSTRAINT UK_ListItemType_EnumName UNIQUE NONCLUSTERED (EnumName ASC)
);
