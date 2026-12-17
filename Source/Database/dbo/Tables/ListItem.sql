CREATE TABLE dbo.ListItem (
    ListItemId INT IDENTITY NOT NULL,
    ListItemTypeId INT NOT NULL,
    EnumName VARCHAR(100) NOT NULL,
    DisplayName NVARCHAR(200) NOT NULL,
    Description NVARCHAR(1000) NULL,
    SortOrder TINYINT NULL,
    IsActive BIT DEFAULT ((1)) NOT NULL,
    CONSTRAINT PK_ListItem_ListItemId PRIMARY KEY CLUSTERED (ListItemId ASC),
    CONSTRAINT FK_ListItem_ListItemType FOREIGN KEY (ListItemTypeId) REFERENCES dbo.ListItemType (ListItemTypeId),
    CONSTRAINT UK_ListItem_TypeId_EnumName UNIQUE NONCLUSTERED (ListItemTypeId ASC, EnumName ASC)
);