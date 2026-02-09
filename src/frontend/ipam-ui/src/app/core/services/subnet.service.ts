import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Subnet } from '../models/ipam.models';
import { environment } from '../../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class SubnetService {
  private apiUrl = `${environment.apiUrl}/api/subnets`;

  constructor(private http: HttpClient) { }

  getSubnets(): Observable<Subnet[]> {
    return this.http.get<Subnet[]>(this.apiUrl);
  }

  getSubnet(id: string): Observable<Subnet> {
    return this.http.get<Subnet>(`${this.apiUrl}/${id}`);
  }

  getSubnetsBySection(sectionId: string): Observable<Subnet[]> {
    return this.http.get<Subnet[]>(`${this.apiUrl}/section/${sectionId}`);
  }

  triggerScan(id: string): Observable<void> {
    return this.http.post<void>(`${this.apiUrl}/${id}/scan`, {});
  }
}
