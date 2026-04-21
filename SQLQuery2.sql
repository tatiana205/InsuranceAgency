USE InsuranceAgencyDB;
GO
UPDATE Users 
SET FullName = N'Системный Администратор', Role = 'Admin', Password = 'admin123'
WHERE Email = 'admin@mail.com';

UPDATE Users 
SET FullName = N'Агент по страхованию', Role = 'Agent', Password = 'agent123'
WHERE Email = 'agent@mail.com';

UPDATE Users 
SET FullName = N'Тестовый Клиент', Role = 'Client', Password = 'client123'
WHERE Email = 'client@mail.com';

-- Проверяем
SELECT * FROM Users;
GO