import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class LoadingService {
  // BehaviorSubject mantiene el estado actual (true/false)
  public isLoading = new BehaviorSubject<boolean>(false);
}