import { Component, OnInit, OnDestroy, inject, ChangeDetectorRef, ViewChild, ElementRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms'; 
import { PostService } from '../../services/post/post'; 
import { Router, RouterLink } from '@angular/router';

// Definimos una interfaz sencilla para el Post para evitar el error TS2551
interface Post {
  id: number;
  userName: string;
  authorProfilePictureUrl?: string;
  content: string;
  createdAt: string;
  imageUrl?: string;
  aiFeedback?: string;
  points: number;
}

@Component({
  selector: 'app-feed',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink], 
  templateUrl: './feed.html',
  styleUrls: ['./feed.css']
})
export class FeedComponent implements OnInit, OnDestroy {
  private postService = inject(PostService);
  private router = inject(Router);
  private cdr = inject(ChangeDetectorRef);

  @ViewChild('fileInput') fileInput!: ElementRef;

  posts: Post[] = []; // Usamos la interfaz
  newPostContent: string = '';
  selectedFile: File | null = null;
  imagePreview: string | null = null; 
  
  aiOnline: boolean = false; 
  private intervaloIA: any;

  ngOnInit(): void {
    this.cargarPosts();
    this.verificarIA(); 
    this.intervaloIA = setInterval(() => this.verificarIA(), 30000);
  }

  ngOnDestroy(): void {
    if (this.intervaloIA) {
      clearInterval(this.intervaloIA);
    }
  }

  verificarIA() {
    this.postService.checkAiStatus().subscribe({
      next: (res) => {
        this.aiOnline = (res.status === 'healthy');
        this.cdr.detectChanges(); 
      },
      error: () => {
        this.aiOnline = false;
        this.cdr.detectChanges();
      }
    });
  }

  cargarPosts() {
    this.postService.getPosts().subscribe({
      next: (data) => {
        this.posts = data; 
        this.cdr.detectChanges(); 
      },
      error: (err) => console.error('Error al traer posts', err)
    });
  }

  onFileSelected(event: any) {
    const file = event.target.files[0];
    if (file) {
      this.selectedFile = file;
      const reader = new FileReader();
      reader.onload = () => {
        this.imagePreview = reader.result as string;
        this.cdr.detectChanges(); 
      };
      reader.readAsDataURL(file);
    }
  }

  quitarImagen() {
    this.selectedFile = null;
    this.imagePreview = null;
    if (this.fileInput) {
      this.fileInput.nativeElement.value = ''; 
    }
  }

  publicarPost() {
    if (!this.newPostContent.trim()) return;

    this.postService.createPost(this.newPostContent, this.selectedFile).subscribe({
      next: (postRecienCreado) => {
        this.newPostContent = ''; 
        this.quitarImagen(); 
        this.posts.unshift(postRecienCreado); // Lo añade al principio de la lista
        this.cdr.detectChanges(); 
      },
      error: (err) => console.error('Error al publicar:', err)
    });
  }

  eliminarPost(id: number) {
    if (confirm('¿Seguro que quieres eliminar esta publicación?')) {
      this.postService.deletePost(id).subscribe({
        next: () => {
          this.posts = this.posts.filter(p => p.id !== id);
          this.cdr.detectChanges();
        },
        error: (err) => console.error('Error al borrar:', err)
      });
    }
  }

  irAlPerfil() {
    this.router.navigate(['/profile']);
  }

  logout() {
    localStorage.removeItem('token');
    this.router.navigate(['/login']);
  }
}