import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { API_BASE_URL } from '../../config'; 

@Injectable({
  providedIn: 'root'
})
export class ChatService {
  // 🟢 Concatenamos URL base con el endpoint específico del chat
  private apiUrl = `${API_BASE_URL}/api/chat`; 

  constructor(private http: HttpClient) { }

  sendMessage(message: string): Observable<any> {
    return this.http.post(this.apiUrl, { message: message });
  }

  getHistory(): Observable<any[]> {
  return this.http.get<any[]>(`${this.apiUrl}/history`);
}
}