import { Injectable } from '@angular/core'
import { Observable } from 'rxjs';
import { environment } from '../../../../environments/environment';
import { HttpClient } from '@angular/common/http';
import { BreedDto, PetLookupDto } from '../models/lookup.module';

@Injectable({
    providedIn: 'root'
})
export class LookupService {
    constructor(private http: HttpClient){

    }

    getPetLookups(): Observable<PetLookupDto>{
        return this.http.get<PetLookupDto>(`${environment.apiUrl}/api/Lookup/pet-lookups`);
    }

    getBreedsByPetTypeIdAsync(petTypeId: number): Observable<BreedDto[]>{
        return this.http.get<BreedDto[]>(`${environment.apiUrl}/api/Lookup/pet-breeds/${petTypeId}`)
    }
}