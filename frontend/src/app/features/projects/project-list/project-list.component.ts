import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { ProjectService, Project } from '../../../core/services/project.service';

@Component({
  selector: 'app-project-list',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './project-list.component.html',
  styleUrl: './project-list.component.scss'
})
export class ProjectListComponent implements OnInit {
  projects: Project[] = [];
  loading = true;
  showCreateForm = false;
  createForm: FormGroup;

  constructor(private projectService: ProjectService, private fb: FormBuilder) {
    this.createForm = this.fb.group({
      name: ['', [Validators.required, Validators.maxLength(200)]],
      description: [''],
      gitHubUrl: ['']
    });
  }

  ngOnInit(): void {
    this.loadProjects();
  }

  loadProjects(): void {
    this.projectService.getAll().subscribe({
      next: (projects) => {
        this.projects = projects;
        this.loading = false;
      },
      error: () => { this.loading = false; }
    });
  }

  createProject(): void {
    if (this.createForm.invalid) return;
    this.projectService.create(this.createForm.value).subscribe({
      next: (project) => {
        this.projects.unshift(project);
        this.showCreateForm = false;
        this.createForm.reset();
      }
    });
  }

  deleteProject(id: string): void {
    this.projectService.delete(id).subscribe({
      next: () => {
        this.projects = this.projects.filter(p => p.id !== id);
      }
    });
  }
}
