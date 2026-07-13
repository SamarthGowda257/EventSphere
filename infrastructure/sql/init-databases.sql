-- =============================================================================
-- EventSphere — Database Initialization Script
-- Purpose: Creates all per-service databases in local SQL Server container
-- Run automatically by Docker entrypoint on first startup
--
-- Production: Each database is a SEPARATE Azure SQL resource.
-- This script exists only for local dev convenience.
-- =============================================================================

-- Auth Service Database
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'AuthDb')
BEGIN
    CREATE DATABASE AuthDb;
    PRINT 'AuthDb created.';
END
GO

-- User Service Database
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'UserDb')
BEGIN
    CREATE DATABASE UserDb;
    PRINT 'UserDb created.';
END
GO

-- Event Service Database
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'EventDb')
BEGIN
    CREATE DATABASE EventDb;
    PRINT 'EventDb created.';
END
GO

-- Booking Service Database
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'BookingDb')
BEGIN
    CREATE DATABASE BookingDb;
    PRINT 'BookingDb created.';
END
GO

-- Payment Service Database
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'PaymentDb')
BEGIN
    CREATE DATABASE PaymentDb;
    PRINT 'PaymentDb created.';
END
GO

-- Analytics Service Database
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'AnalyticsDb')
BEGIN
    CREATE DATABASE AnalyticsDb;
    PRINT 'AnalyticsDb created.';
END
GO

PRINT 'All EventSphere databases initialized successfully.';
GO
