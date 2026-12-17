
CREATE FUNCTION dbo.IsListItemOfType (

  @ListItemId INT,
  @ListItemTypeName VARCHAR(100)
)

RETURNS BIT

AS

BEGIN

  DECLARE @Count INT

  SET @Count = (
    SELECT
      COUNT(*)
    FROM
      dbo.ListItem li 
    INNER JOIN dbo.ListItemType lit ON
      lit.ListItemTypeId = li.ListItemTypeId
    WHERE
      li.ListItemId = @ListItemId
      AND lit.EnumName = @ListItemTypeName 
  ) 
  
  RETURN ISNULL(@Count, 0)
        
END