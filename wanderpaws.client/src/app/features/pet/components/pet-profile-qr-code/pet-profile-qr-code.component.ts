import { Component } from '@angular/core';
import { ActivatedRoute } from '@angular/router';

@Component({
  selector: 'app-pet-profile-qr-code',
  templateUrl: './pet-profile-qr-code.component.html',
  styleUrl: './pet-profile-qr-code.component.css'
})
export class PetProfileQrCodeComponent {
  petQrCodeId!: string;

  constructor(private route: ActivatedRoute) { }

  ngOnInit() {
    this.route.paramMap.subscribe(params => {
      this.petQrCodeId = params.get('petQrCodeId')!;
    });
  }
}
