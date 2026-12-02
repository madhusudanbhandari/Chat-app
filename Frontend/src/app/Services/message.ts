
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { SendMessageDto, ViewMessageDto } from '../Models/messages';

@Injectable({
  providedIn: 'root'
})
export class MessageService {

  private apiUrl = 'https://localhost:7250/api/Message';

  constructor(private http: HttpClient) {}

  sendMessage(dto: SendMessageDto): Observable<any> {
    return this.http.post(
      `${this.apiUrl}/send-message`,
      dto
    );
  }

  readMyMessages(): Observable<ViewMessageDto[]> {
    return this.http.get<ViewMessageDto[]>(
      `${this.apiUrl}/read-my-message`
    );
  }
}
