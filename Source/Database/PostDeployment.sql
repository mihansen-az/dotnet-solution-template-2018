/*
Post-Deployment Script Template              
--------------------------------------------------------------------------------------
 This file contains SQL statements that will be appended to the build script.    
 Use SQLCMD syntax to include a file in the post-deployment script.      
 Example:      :r .\myfile.sql                
 Use SQLCMD syntax to reference a variable in the post-deployment script.    
 Example:      :setvar TableName MyTable              
               SELECT * FROM [$(TableName)]          
--------------------------------------------------------------------------------------
*/

--------------------------------------------------------------------------------------
-- ListItem Setup
--------------------------------------------------------------------------------------

DECLARE @ListItemTypeId INT
DECLARE @EnumTypeName VARCHAR(100)
DECLARE @DisplayName NVARCHAR(200)
DECLARE @EnumName VARCHAR(200)
DECLARE @Description NVARCHAR(1000)
DECLARE @SortOrder TINYINT

-- Commented out the line below so everything builds correctly
-- :r .\dbo\PostDeployment\[ListItemTypeDefinition].sql

--------------------------------------------------------------------------------------
-- General Setup
--------------------------------------------------------------------------------------

-- :r .\dbo\PostDeployment\[IndividualTableDataInsertion].sql

