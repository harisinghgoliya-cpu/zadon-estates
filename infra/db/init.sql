-- Enable PostGIS extension
CREATE EXTENSION IF NOT EXISTS postgis;
CREATE EXTENSION IF NOT EXISTS postgis_topology;
CREATE EXTENSION IF NOT EXISTS "uuid-ossp";
CREATE EXTENSION IF NOT EXISTS pg_trgm; -- for fuzzy text search

-- Create schemas for each module (GEN-ARC-03)
CREATE SCHEMA IF NOT EXISTS identity;
CREATE SCHEMA IF NOT EXISTS listings;
CREATE SCHEMA IF NOT EXISTS search;
CREATE SCHEMA IF NOT EXISTS leads;
CREATE SCHEMA IF NOT EXISTS verification;
CREATE SCHEMA IF NOT EXISTS payments;
CREATE SCHEMA IF NOT EXISTS notifications;
CREATE SCHEMA IF NOT EXISTS admin;
CREATE SCHEMA IF NOT EXISTS audit;  -- for audit_events (append-only)

-- Grant permissions to the zadon user per module schema
-- (In production each module would have its own DB user)
GRANT ALL PRIVILEGES ON SCHEMA identity TO zadon;
GRANT ALL PRIVILEGES ON SCHEMA listings TO zadon;
GRANT ALL PRIVILEGES ON SCHEMA search TO zadon;
GRANT ALL PRIVILEGES ON SCHEMA leads TO zadon;
GRANT ALL PRIVILEGES ON SCHEMA verification TO zadon;
GRANT ALL PRIVILEGES ON SCHEMA payments TO zadon;
GRANT ALL PRIVILEGES ON SCHEMA notifications TO zadon;
GRANT ALL PRIVILEGES ON SCHEMA admin TO zadon;
-- Audit schema: INSERT + SELECT only (AUD-02)
GRANT USAGE ON SCHEMA audit TO zadon;
-- Note: specific table grants will be applied after migrations create the tables

COMMENT ON SCHEMA identity IS 'Module: Identity & KYC (IDN)';
COMMENT ON SCHEMA listings IS 'Module: Listings & Media (LST)';
COMMENT ON SCHEMA search IS 'Module: Search & Discovery (SRC)';
COMMENT ON SCHEMA leads IS 'Module: Leads, Chat & Site Visits (LED)';
COMMENT ON SCHEMA verification IS 'Module: Verification & Fraud (VER)';
COMMENT ON SCHEMA payments IS 'Module: Payments & Subscriptions (PAY)';
COMMENT ON SCHEMA notifications IS 'Module: Notifications (NTF)';
COMMENT ON SCHEMA admin IS 'Module: Admin & Master Data (ADM)';
COMMENT ON SCHEMA audit IS 'Append-only audit log (AUD)';
