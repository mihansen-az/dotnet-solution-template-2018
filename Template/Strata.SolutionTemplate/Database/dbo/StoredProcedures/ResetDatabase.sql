
CREATE PROCEDURE dbo.ResetDatabase

AS

BEGIN

  -- Delete stored procedures

  DELETE dbo.ListItem
  DELETE dbo.ListItemType

  DBCC CHECKIDENT ('ListItem', RESEED, 0)
  DBCC CHECKIDENT ('ListItemType', RESEED, 0)

  RETURN 0

END
