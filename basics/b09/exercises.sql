-- SQL 1.a
DECLARE @text nvarchar(100) = N'Burger';

DECLARE @sql nvarchar(max) =
    N'SELECT Name FROM Store WHERE Name LIKE N''%'
    + @text + N'%'';';

PRINT @sql;
EXEC (@sql);
-- 'x''; SELECT Phone FROM Customer; --'

-- SQL 1.b
-- SQL 1.b
DECLARE @text nvarchar(100) = N'Burger';

EXEC sp_executesql
    N'SELECT Name FROM Store WHERE Name LIKE N''%'' + @name + N''%'';',
    N'@name nvarchar(50)',
    @name = @text;