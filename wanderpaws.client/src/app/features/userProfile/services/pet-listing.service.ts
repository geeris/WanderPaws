import { Injectable } from '@angular/core'
import { Observable } from 'rxjs';
import { environment } from '../../../../environments/environment';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { CreatePetListingCommand, PetListingDto, UpdatePetListingCommand } from '../models/pet-listing.module';

@Injectable({
    providedIn: 'root'
})
export class PetListingService {
    constructor(private http: HttpClient){

    }

    getPetListings(): Observable<PetListingDto[]>{
        return this.http.get<PetListingDto[]>(`${environment.apiUrl}/api/PetListing`);
    }

    getPetListingById(petListingId: number): Observable<PetListingDto>{
        return this.http.get<PetListingDto>(`${environment.apiUrl}/api/PetListing/${petListingId}`);
    }

    getPetListingsByPetId(petId: number): Observable<PetListingDto[]>{
        return this.http.get<PetListingDto[]>(`${environment.apiUrl}/api/PetListing/pet/${petId}`)
    }

    getPetListingsByUserId(userId: number): Observable<PetListingDto[]>{
        return this.http.get<PetListingDto[]>(`${environment.apiUrl}/api/PetListing/user/${userId}`);
    }

    createPetListing(command: CreatePetListingCommand): Observable<PetListingDto>{
        return this.http.post<PetListingDto>(`${environment.apiUrl}/api/PetListing/create`, command);
    }

    updatePetListing(command: UpdatePetListingCommand): Observable<PetListingDto>{
        return this.http.put<PetListingDto>(`${environment.apiUrl}/api/PetListing/update`, command);
    }

    resolvePetListing(petListingId: number): Observable<void>{
        return this.http.patch<void>(`${environment.apiUrl}/api/PetListing/resolve/${petListingId}`, null);
    }

    closePetListing(petListingId: number): Observable<void>{
        return this.http.patch<void>(`${environment.apiUrl}/api/PetListing/close/${petListingId}`, null);
    }

    deactivatePetListing(petListingId: number): Observable<void>{
        return this.http.patch<void>(`${environment.apiUrl}/api/PetListing/deactivate/${petListingId}`, null);
    }
}