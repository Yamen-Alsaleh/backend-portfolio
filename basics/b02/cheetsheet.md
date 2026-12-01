# Create Database exmple_Database Collate SQL_Latin1_General_CP1_CI_AS;
this way we create a database and select the collation for this database collation helps with recognizing many other languages and indicates the way the database deals with case sensitivity 

# use example_Database;
to start editing the database and tell the server that the queries will run for this specific database

# create table table_name (name_of_the_column, type_of_the_column)
it creates tables with the columns specified and their types each column can be given a type and other keywords 
most used types:

| Type | What it holds | Use it for |
|---|---|---|
| `int` | A whole number, up to about 2 billion | Ids, counts |
| `tinyint` | A small whole number, from 0 to 255 | Codes, like a gender or a status |
| `decimal(18,3)` | An exact number: 18 digits in total, 3 after the dot | Money |
| `float` | A number that is close, not exact | Science, measurements. Never money |
| `varchar(20)` | Text, up to 20 characters: English letters, digits and signs | Phone numbers, emails, codes |
| `nvarchar(50)` | Text, up to 50 characters, in any language | Names, addresses |
| `char(1)` | Exactly 1 character | A one-letter code |
| `date` | A day, with no time | Birthdays, expiry dates |
| `datetime2(0)` | A day and a time, to the second. The 0 means no part of a second | When something happened |

other keywords:
| Identity(n1, n2) | Primary Key | null|
|---|---|---|
| identity lets sql to set the values itself starting with the number n1 and adding n2 for each item | Primary key makes the database reject any two rows with the same value of the specific collumn| null tells the database that this column might have a null value which is used for optional columns and not null the opposite|

# Insert into table_name (columns) Values (value for each column specified in the order of columns)
this will add a row with the values given

# Select (columns names) from (Table) Where (condition for the rows) Order by (specify the column in which to order the rows based on)
Select return the rows based on what you specified in the query
you can add Distinct before the columns names to only display the different values of this column

# Drop Table (table name)
this will delete the table 


# Begin Transaction;
to start backing up before changes 

# Rollback;
to undo the changes and go back to the last backup from the transaction

# Commit;
will submit the changes and can't be undone