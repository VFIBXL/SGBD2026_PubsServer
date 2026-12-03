SELECT [pub_id]
      ,[pub_name]
      ,[city]
      ,[state]
      ,[country]
  FROM [Pubs].[dbo].[publishers]
  WHERE pub_id = @id