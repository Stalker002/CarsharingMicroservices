SELECT 'CREATE DATABASE carsharing_telematics'
WHERE NOT EXISTS (SELECT FROM pg_database WHERE datname = 'carsharing_telematics')\gexec
