import { Component, OnInit, inject, ChangeDetectorRef, ViewChild, ElementRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { API_BASE_URL } from '../../config';

@Component({
  selector: 'app-profile',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './profile.html',
  styleUrls: ['./profile.css']
})
export class ProfileComponent implements OnInit {
  private http = inject(HttpClient);
  private router = inject(Router);
  private cdr = inject(ChangeDetectorRef);

  @ViewChild('fileInput') fileInput!: ElementRef;

  user: any = {
    userName: '',
    bio: '',
    profilePictureUrl: '',
    rank: '',
    totalExperience: 0,
    postCount: 0,
    createdAt: ''
  };

  selectedFile: File | null = null;
  imagePreview: string | null = null;
  isLoading: boolean = true;
  mensajeExito: string | null = null;

  ngOnInit(): void {
    this.obtenerPerfil();
  }

  obtenerPerfil() {
    this.isLoading = true;
    this.http.get(`${API_BASE_URL}/api/users/profile`).subscribe({
      next: (data) => {
        this.user = data;
        this.isLoading = false;
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error al cargar perfil', err);
        this.isLoading = false;
      }
    });
  }

  onFileSelected(event: any) {
    const file = event.target.files[0];
    if (file) {
      this.selectedFile = file;
      this.user.profilePictureUrl = ''; // Borramos URL de texto al subir archivo
      
      // Generar vista previa
      const reader = new FileReader();
      reader.onload = () => {
        this.imagePreview = reader.result as string;
        this.cdr.detectChanges();
      };
      reader.readAsDataURL(file);
    }
  }

  quitarArchivo() {
    this.selectedFile = null;
    this.imagePreview = null;
    if (this.fileInput) {
      this.fileInput.nativeElement.value = '';
    }
  }

  guardarCambios() {
    this.mensajeExito = null;
    const formData = new FormData();
    
    // Mandamos el nombre, bio y fotos
    formData.append('userName', this.user.userName);
    formData.append('bio', this.user.bio || '');

    if (this.selectedFile) {
      formData.append('profilePicture', this.selectedFile);
    } else if (this.user.profilePictureUrl) {
      formData.append('profilePictureUrl', this.user.profilePictureUrl);
    }

    this.http.put(`${API_BASE_URL}/api/users/profile`, formData).subscribe({
      next: (res: any) => {
        this.mensajeExito = res.message;
        // Actualizamos datos locales con la respuesta del servidor
        this.user.profilePictureUrl = res.profilePictureUrl;
        this.user.userName = res.userName;
        
        this.selectedFile = null;
        this.imagePreview = null;
        
        // Limpiar mensaje tras 3 segundos
        setTimeout(() => this.mensajeExito = null, 3000);
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error al actualizar', err);
        alert(err.error || 'No se pudo actualizar el perfil. ¿Quizás el nombre de usuario ya existe?');
      }
    });
  }

  volverAlFeed() {
    this.router.navigate(['/feed']);
  }
}