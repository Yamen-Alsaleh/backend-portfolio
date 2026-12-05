USE MiniMyThings;

-- Test delete of Chicken Sandwich (Decision 4)
BEGIN TRANSACTION;
DELETE FROM Product WHERE Id = 2;
ROLLBACK;