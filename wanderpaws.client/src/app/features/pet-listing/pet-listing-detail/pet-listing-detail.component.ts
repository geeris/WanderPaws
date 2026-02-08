import { Component, OnInit } from '@angular/core';
import { PetListingDto } from '../../userProfile/models/pet-listing.module';
import { ActivatedRoute, Router } from '@angular/router';
import { PetListingService } from '../../userProfile/services/pet-listing.service';
import { LoaderService } from '../../../core/services/loader.service';

@Component({
  selector: 'app-pet-listing-detail',
  templateUrl: './pet-listing-detail.component.html',
  styleUrl: './pet-listing-detail.component.css'
})
export class PetListingDetailComponent implements OnInit {
  petListing!: PetListingDto;

  constructor(
    private router: ActivatedRoute,
    private petListingService: PetListingService,
    private loaderService: LoaderService
  ) { }

  ngOnInit() {
    const id = Number(this.router.snapshot.paramMap.get('id'));
    this.loadPetListingDetail(id);
  }

  loadPetListingDetail(id: number) {
    this.loaderService.loadingOn();
    this.petListingService.getPetListingById(id).subscribe({
      next: (data) => {
        this.petListing = data;
        console.log(data)
        this.loaderService.loadingOff();
      },
      error: (err) => {
        this.loaderService.loadingOff();
        console.error('Failed to load listings', err);
      }
    });
  }
}
