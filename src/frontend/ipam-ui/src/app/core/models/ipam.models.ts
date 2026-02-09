export interface Section {
  id: string;
  name: string;
  description?: string;
  createdAt: Date;
}

export interface Vlan {
  id: string;
  number: number;
  name?: string;
  description?: string;
  createdAt: Date;
}

export interface Subnet {
  id: string;
  sectionId: string;
  vlanId?: string;
  network: string;
  isPool: boolean;
  masterSubnetId?: string;
  description?: string;
  lastScan?: Date;
  createdAt: Date;
}

export interface IpAddress {
  id: string;
  subnetId: string;
  address: string;
  macAddress?: string;
  hostname?: string;
  state: string;
  description?: string;
  lastSeen?: Date;
  createdAt: Date;
}
