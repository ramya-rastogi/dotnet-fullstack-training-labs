CREATE TABLE Students
(
    Id INT,
    Name VARCHAR(50),
    City VARCHAR(50),
    Marks INT
);
SELECT * FROM Students;
INSERT INTO Students (Id, Name, City, Marks)
VALUES
(1, 'Asha', 'Lucknow', 85),
(2, 'Ravi', 'Delhi', 65),
(3, 'Meena', 'Kanpur', 45),
(4, 'Karan', 'Mumbai', 90),
(5, 'Neha', 'Lucknow', 55);
SELECT * FROM Students;
SELECT * 
FROM Students
WHERE Marks > 60;
UPDATE Students
SET City = 'Lucknow'
WHERE Id = 2;
SELECT * FROM Students;
DELETE FROM Students
WHERE Id = 3;
SELECT * FROM Students;