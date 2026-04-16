import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { API_BASE_URL, AI_API_URL } from '../../config';

@Injectable({
  providedIn: 'root'
})
export class PostService {
  private http = inject(HttpClient);
  private apiUrl = `${API_BASE_URL}/api/posts`; 

  getPosts(): Observable<any[]> {
    return this.http.get<any[]>(this.apiUrl);
  }

  createPost(content: string, image: File | null) {
    const formData = new FormData();
    formData.append('Content', content); 

    if (image) {
      formData.append('Image', image); 
    }
    return this.http.post<any>(this.apiUrl, formData);
  }

  deletePost(id: number) {
    return this.http.delete(`${this.apiUrl}/${id}`);
  }

  // 🟢 IA LOCAL: Ahora apunta a tu propio PC (puerto 8000)
  checkAiStatus(): Observable<any> {
    return this.http.get(`${AI_API_URL}/health`);
  }
}