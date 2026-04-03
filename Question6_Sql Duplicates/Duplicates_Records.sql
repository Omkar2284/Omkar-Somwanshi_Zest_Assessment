/* Question no.- 6: Finding Duplicate Records
   I'm grouping by the Email column to see which ones appear more than once in the users table.
*/

SELECT Email, COUNT(Email) AS OccurrenceCount
FROM Users
GROUP BY Email
HAVING COUNT(Email) > 1;


/* Logic:
   - I used GROUP BY to bundle all identical emails together.
   - COUNT(Email) helps me see exactly how many times each one appears.
   - I used HAVING instead of WHERE because I need to filter based 
     on the aggregate count result.
*/