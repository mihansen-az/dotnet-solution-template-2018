
--------------------------------------------------------------------------------------
-- [Enum Type] Configuration
--------------------------------------------------------------------------------------

SET @EnumTypeName = '[EnumType]'
SET @DisplayName = @EnumTypeName

IF ((SELECT ListItemTypeId FROM dbo.ListItemType WHERE EnumName = @EnumTypeName) IS NULL) BEGIN
  INSERT INTO dbo.ListItemType (EnumName     , DisplayName , Description, IsReadOnly, IsActive)
              VALUES           (@EnumTypeName, @DisplayName, NULL       , 1         , 1       )
END

SET @ListItemTypeId = (SELECT ListItemTypeId FROM dbo.ListItemType WHERE EnumName = @EnumTypeName)
SET @SortOrder = 1

-----

SET @EnumName    = '[FirstEnumName]'
SET @DisplayName = '[First Enum Display Name]'
SET @Description = '[First Enum Description]'


IF ((SELECT ListItemId FROM dbo.ListItem WHERE ListItemTypeId = @ListItemTypeId AND EnumName = @EnumName) IS NULL) BEGIN
  INSERT INTO dbo.ListItem (ListItemTypeId , EnumName , DisplayName , Description , SortOrder , IsActive)
              VALUES       (@ListItemTypeId, @EnumName, @DisplayName, @Description, @SortOrder, 1       )
END

-----

SET @SortOrder = @SortOrder + 1
SET @EnumName    = '[SecondEnumName]'
SET @DisplayName = '[Second Enum Display Name]'
SET @Description = '[Second Enum Description]'

IF ((SELECT ListItemId FROM dbo.ListItem WHERE ListItemTypeId = @ListItemTypeId AND EnumName = @EnumName) IS NULL) BEGIN
  INSERT INTO dbo.ListItem (ListItemTypeId , EnumName , DisplayName , Description , SortOrder , IsActive)
              VALUES       (@ListItemTypeId, @EnumName, @DisplayName, @Description, @SortOrder, 1       )
END

-----
