import { Injectable } from '@angular/core'
import { HttpClient } from '@angular/common/http'
import { CreateUser, GetCurrentUserQuery, UpdateUserCommand, UserDto } from '../models/user.model';
import { Observable } from 'rxjs';
import { environment } from '../../../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class UserService {
  constructor(private http: HttpClient) { }

  // registerUser(command: CreateUser): Observable<string> { ///, authToken: string)
  //   return this.http.post<string>(`${environment.apiUrl}/api/auth/register`, command);
  // }

   getCurrentUser(query: GetCurrentUserQuery): Observable<UserDto> {
        return this.http.get<UserDto>(`${environment.apiUrl}/api/user`)
    }

    updateUser(command: UpdateUserCommand): Observable<UserDto> {
        return this.http.put<UserDto>(`${environment.apiUrl}/api/user`, command)
    }
}
