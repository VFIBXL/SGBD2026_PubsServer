update [Pubs].[dbo].[publishers]
set [pub_name] = @name,
    [city] = @city,
    [country] = @country
where [pub_id] = @id