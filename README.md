# CatFacts Projects

This solution contains two projects:

1. **cat-getter**  
   Console app that calls the CatFact API 20 times, saves the results in a CSV file, and uploads it to the FTP server laria-net.com.  
   File name format: `<yyyy-MM-dd-HHmmss>-catfacts.csv`.

2. **cat-setter**  
   Console app that calls the CatFact API 5 times and inserts results into a MySQL database flaria_doctumstest in laria-net.com.  

## Build & Run

1. Install .NET 6 or later.  
2. Run `cat-getter`.
3. Run `cat-setter`.


# Data Migration Assignment

1. You have a Microsoft SQL database for which you have no documentation. You are tasked with finding the table where users are stored.
You know that users have a first name, last name, email address and a unique public facing identifier because you’ve been shown a screen with user details.
Write a SQL script that could find tables that are likely to hold this information.

    SELECT 
      t.name AS TableName,
      c.name AS ColumnName
    FROM 
      sys.tables t
    INNER JOIN
      sys.columns c ON t.object_id = c.object_id
    WHERE
      c.name LIKE '%first%' 
      OR c.name LIKE '%last%' 
      OR c.name LIKE '%email%' 
      OR c.name LIKE '%identifier%'

  
2. Besides table and column names, what other information could you use to identify the table that holds this information?

  - Primary and Foreign Keys.
  - Unique Constraints.
  - Index

3. In the following query, assuming the academics.catalogPrograms table has 1240 records, explain the reasons why the output could show only 842 records:

  - JOINS are filtering records.
  - NON EXISTS filters data that has already non related data in catalogProgramCategories.

4.  In this same query, explain what the NOT EXIST clause is doing.

  Avoids retreiving duplicates from catalogProgramCategories.

5.  In this same query, explain what the first line is for? How is that used in the main query.
  Search for the last Id that has been used in catalogProgramCategories.
