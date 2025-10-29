import { Injectable } from '@angular/core'
import { Observable } from 'rxjs';
import { environment } from '../../../../environments/environment';
import { CreatePetCommand, PetDto, UpdatePetCommand } from '../models/pet.module';
import { Route } from '@angular/router';
import { HttpClient, HttpHeaders } from '@angular/common/http';

@Injectable({
    providedIn: 'root'
})
export class PetService {
    constructor(private http: HttpClient){

    }

    getPetById(petId: number): Observable<PetDto>{
        return this.http.get<PetDto>(`${environment.apiUrl}/api/Pet/${petId}`);
    }

    getPetByQrCode(petQrCode: string): Observable<PetDto>{
        return this.http.get<PetDto>(`${environment.apiUrl}/api/Pet/qr/${petQrCode}`)
    }

    getPetByOwnerId(ownerId: number): Observable<PetDto[]>{
        return this.http.get<PetDto[]>(`${environment.apiUrl}/api/Pet/owner/${ownerId}/pets`);
    }

    createPet(command: CreatePetCommand): Observable<PetDto>{
        return this.http.post<PetDto>(`${environment.apiUrl}/api/Pet/create`, command);
    }

    updatePet(command: UpdatePetCommand): Observable<PetDto>{
        return this.http.put<PetDto>(`${environment.apiUrl}/api/Pet/update`, command);
    }

    deactivatePet(petId: number): Observable<void>{
        return this.http.patch<void>(`${environment.apiUrl}/api/Pet/deactivate/${petId}`, null);
    }
}