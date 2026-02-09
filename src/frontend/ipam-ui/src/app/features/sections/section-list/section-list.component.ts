import { Component, OnInit } from '@angular/core';
import { SectionService } from '../../../core/services/section.service';
import { Section } from '../../../core/models/ipam.models';

@Component({
  selector: 'app-section-list',
  standalone: false,
  templateUrl: './section-list.component.html',
  styleUrl: './section-list.component.scss'
})
export class SectionListComponent implements OnInit {
  sections: Section[] = [];
  loading = true;

  constructor(private sectionService: SectionService) {}

  ngOnInit(): void {
    this.loadSections();
  }

  loadSections(): void {
    this.loading = true;
    this.sectionService.getSections().subscribe({
      next: (data) => {
        this.sections = data;
        this.loading = false;
      },
      error: (err) => {
        console.error('Error loading sections', err);
        this.loading = false;
        // Mock data for demo if API fails
        this.sections = [
          { id: '1', name: 'Datacenter Principal', description: 'Servidores e infra core', createdAt: new Date() },
          { id: '2', name: 'Escritório São Paulo', description: 'Rede corporativa e WiFi', createdAt: new Date() }
        ];
      }
    });
  }
}
