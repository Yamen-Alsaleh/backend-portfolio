## Part 0
SELECT COUNT(*)
FROM [Product] AS [p]

SELECT COUNT(*)
FROM [Product] AS [p]
WHERE [p].[Price] < @cheapPriceLimit

## Part 1

1- SELECT [p].[Id], [p].[IsActive], [p].[IsSoldOut], [p].[Name], [p].[Price], [p].[SectionName], [p].[StoreId]
      FROM [Product] AS [p]
      WHERE [p].[IsActive] = CAST(1 AS bit)
      ORDER BY [p].[Name]

2- SELECT COUNT(*)
      FROM [OptionGroup] AS [o]

3- SELECT CASE
          WHEN EXISTS (
              SELECT 1
              FROM [Product] AS [p]
              WHERE [p].[IsSoldOut] = CAST(1 AS bit)) THEN CAST(1 AS bit)
          ELSE CAST(0 AS bit)
      END

4- SELECT TOP(1) [p].[Id], [p].[IsActive], [p].[IsSoldOut], [p].[Name], [p].[Price], [p].[SectionName], [p].[StoreId]
      FROM [Product] AS [p]
      ORDER BY [p].[Price] DESC

5- SELECT COALESCE(SUM([c].[DeliveryFee]), 0.0)
      FROM [CustomerOrder] AS [c]

## Part 2

InvalidOperationException

cuz it didn't use the DbContext but here they use the same context

## Part 3

1- The menu query is ready.

2- at first it printed 3 after continuing the run it became 4 
it changed cuz we edited the database and when it ran the query again it took the new data

3- it is missing the where part 
the filtering happened on another list

4- 2 SQL commands

## Part 4

1 - WHERE [p].[Price] < @cheapPriceLimit 
WHERE [p].[Price] < 2.0
the variable value is not visible

2- Executed DbCommand (1ms) [Parameters=[@search='?' (Size = 100)], CommandType='Text', CommandTimeout='30']
the parameter is search with hidden value

3- Because EF Core doesn't insert the contents of search directly into the SQL command it sends it as a parameter value so it interprets it as a whole string so SQL injection won't work 

## Part 5

1- cuz firstOrder didn't load the navigation property for OrderLines and with lines used indlude to load all the objects from OrderLines

2- 1 x Classic Burger: 4.500, 1 x Classic Burger: 4.500, 2 x Fries: 2.500

3- System.NullReferenceException: 'Object reference not set to an instance of an object.'

4- Classic Burger to Home, Classic Burger to Home, Fries to Home, Chicken Sandwich to Work, Cola to Work

5- with the include it was 15 columns but the query of task 4 only 2 columns 
its because the include did Inner join on all the navigation propreties and loaded them all While in task 4 we only loadded the values we needed