import { Component } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { PetService } from '../../../userProfile/services/pet.service';
import { PetDto } from '../../../userProfile/models/pet.module';
import { LoaderService } from '../../../../core/services/loader.service';

@Component({
  selector: 'app-pet-profile-qr-code',
  templateUrl: './pet-profile-qr-code.component.html',
  styleUrl: './pet-profile-qr-code.component.css'
})
export class PetProfileQrCodeComponent {
  petQrCodeId!: string;
  pet!: PetDto;

  constructor(private route: ActivatedRoute, private petService: PetService, private loaderService: LoaderService) { }

  ngOnInit() {
    this.route.paramMap.subscribe(params => {
      this.loaderService.loadingOn();
      this.petQrCodeId = params.get('petQrCodeId')!;

      this.petService.getPetByQrCode(this.petQrCodeId).subscribe({
        next: (data: PetDto) => {
          console.log(data);
          this.pet = data;
        },
        error: (error: any) => {
          console.log('Error loading pet profile:', error);
        },
        complete: () => {
          this.loaderService.loadingOff();
        }
      })
    });
  }
}
