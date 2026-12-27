
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class Api {

  private http = inject(HttpClient);
  private apiUrl = environment.apiUrl;

  testConnection() {
    return this.http.get(`${this.apiUrl}/test`, {
      responseType: 'text'
    });
  }
}
