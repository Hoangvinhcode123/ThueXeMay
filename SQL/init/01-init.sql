-- ============================================
-- ThueXeMay Database Initialization Script
-- ============================================

-- Create database if not exists
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'ThueXeMayDB')
BEGIN
    CREATE DATABASE ThueXeMayDB;
END
GO

USE ThueXeMayDB;
GO

-- Enable full-text search if needed
-- EXEC sp_fulltext_database 'enable';
GO
