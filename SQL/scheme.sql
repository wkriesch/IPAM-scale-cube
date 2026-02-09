-- Habilitar extensão para índices otimizados (opcional, mas recomendado)
CREATE EXTENSION IF NOT EXISTS "btree_gist";

-- Tabela de Seções/Grupos (Ex: DataCenter A, Clientes, VPNs)
CREATE TABLE sections (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    name VARCHAR(100) NOT NULL UNIQUE,
    description TEXT,
    created_at TIMESTAMP WITH TIME ZONE DEFAULT NOW()
);

-- Tabela de VLANs
CREATE TABLE vlans (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    "number" INT NOT NULL UNIQUE,
    name VARCHAR(100),
    description TEXT,
    created_at TIMESTAMP WITH TIME ZONE DEFAULT NOW()
);

-- Tabela de Subredes (O Core da performance)
CREATE TABLE subnets (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    section_id UUID NOT NULL REFERENCES sections(id) ON DELETE CASCADE,
    network CIDR NOT NULL UNIQUE, -- Ex: 192.168.1.0/24
    description TEXT,
    vlan_id UUID REFERENCES vlans(id),
    master_subnet_id UUID REFERENCES subnets(id), -- Para sub-redes aninhadas
    is_pool BOOL DEFAULT FALSE,
    last_scan TIMESTAMP WITH TIME ZONE,
    created_at TIMESTAMP WITH TIME ZONE DEFAULT NOW()
);

-- Índice GiST é CRUCIAL para performance de buscas "IP contido na Subnet"
CREATE INDEX idx_subnets_network_gist ON subnets USING gist (network);

-- Tabela de Endereços IP
CREATE TABLE ip_addresses (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    subnet_id UUID NOT NULL REFERENCES subnets(id) ON DELETE CASCADE,
    ip_address INET NOT NULL,
    mac_address MACADDR,      -- Tipo nativo para MAC
    hostname VARCHAR(255),
    state VARCHAR(20) NOT NULL DEFAULT 'Active', -- 'Active', 'Reserved', 'DHCP'
    description TEXT,
    last_seen TIMESTAMP WITH TIME ZONE,
    created_at TIMESTAMP WITH TIME ZONE DEFAULT NOW(),
    CONSTRAINT unique_ip_in_subnet UNIQUE (subnet_id, ip_address)
);

-- Índice para buscar IPs rapidamente
CREATE INDEX idx_ip_address ON ip_addresses (ip_address);