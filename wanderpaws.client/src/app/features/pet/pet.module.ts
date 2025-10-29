import { NgModule } from '@angular/core';
import { CommonModule, formatCurrency } from '@angular/common';
import { PetProfileQrCodeComponent } from './components/pet-profile-qr-code/pet-profile-qr-code.component';
import { PetRoutingModule } from './pet-routing-module';

@NgModule({
  declarations: [
    PetProfileQrCodeComponent
  ],
  imports: [
    CommonModule,
    PetRoutingModule
  ]
})
export class PetModule { }
