import { Component } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { PetService } from '../../services/pet.service';
import { CreatePetCommand, PetDto, UpdatePetCommand } from '../../models/pet.module';
import { LoaderService } from '../../../../core/services/loader.service';
import { NotificationService } from '../../../../core/services/notification.service';
import { Breed, PetAge, PetGender, PetLookupDto, PetSize, PetType } from '../../models/lookup.module';
import { LookupService } from '../../services/lookup.service';

interface PetInfo {
  name: string;
  nickname: string;
  species: string;
  breed: string;
  sex: string;
  birthdate: string;
  weight: string;
}

@Component({
  selector: 'app-my-pets',
  templateUrl: './my-pets.component.html',
  styleUrl: './my-pets.component.scss'
})
export class MyPetsComponent {
  petForm: FormGroup;
  pets: PetDto[] = [];
  activePet?: PetDto;

  petTypeOptions: PetType[] = [];
  breedOptions: Breed[] = [];
  genderOptions: PetGender[] = [];
  ageOptions: PetAge[] = [];
  sizeOptions: PetSize[] = [];

  constructor(private loaderService: LoaderService, private notificationService: NotificationService, private petService: PetService, private lookupService: LookupService) {
    this.getPetsByOwner();
    this.getPetLookups();

    this.petForm = new FormGroup({});

    //this.getPetById();
    //this.createPet();
    //this.updatePet();
    //this.removePet();
  }

  getPetLookups(): void{
    this.loaderService.loadingOn();

    this.lookupService.getPetLookups().subscribe({
      next: (petLookups: PetLookupDto) => {
        this.petTypeOptions = petLookups.petTypes;
        this.breedOptions = petLookups.breeds;
        this.genderOptions = petLookups.genders;
        this.ageOptions = petLookups.ages;
        this.sizeOptions = petLookups.sizes;
      },
      error: (error: any) => {
        console.log('Error loading pet lookups:', error);
      },
      complete: () => {
        this.loaderService.loadingOff();
      }
    })
  }

  getPetById(petId: number): void {
    this.loaderService.loadingOn();

    this.petService.getPetById(petId).subscribe({
      next: (pet: PetDto) => {
        console.log(pet);
      },
      error: (error: any) => {
        console.error('Error loading pet:', error);
      },
      complete: () => {
        this.loaderService.loadingOff();
      }
    });
  }

  getPetsByOwner(): void {
    this.loaderService.loadingOn();

    const ownerId: number = 1;
    this.petService.getPetByOwnerId(ownerId).subscribe({
      next: (pets: PetDto[]) => {
        console.log(pets);
        this.pets = pets;
      },
      error: (error: any) => {
        console.error('Error loading owner pets:', error);
      },
      complete: () => {
        this.loaderService.loadingOff();
      }
    });
  }

  createPet(): void {
    this.loaderService.loadingOn();

    const createPet: CreatePetCommand = {
      name: "Kuci 2",
      petTypeId: 1,
      breedId: 1,
      genderId: 1,
      ageId: 1,
      sizeId: 1
    }

    this.petService.createPet(createPet).subscribe({
      next: (createdPet: PetDto) => {
        console.log(createdPet);
        this.notificationService.showSuccess('Pet has been created successfully');
      },
      error: (error: any) => {
        console.error('Error creating pet:', error);
        this.notificationService.showError('Failed to create pet');
      },
      complete: () => {
        this.loaderService.loadingOff();
      }
    });
  }

  updatePet(): void {
    this.loaderService.loadingOn();

    const updatePet: UpdatePetCommand = {
      id: 5,
      name: 'Novi Kuci Updated',
      petTypeId: 1,
      breedId: 2,
      genderId: 1,
      ageId: 1,
      sizeId: 1
    };

    this.petService.updatePet(updatePet).subscribe({
      next: (updatedPet: PetDto) => {
        console.log(updatedPet);
        this.notificationService.showSuccess('Pet has been updated successfully');
      },
      error: (error: any) => {
        console.log('Error updating pet');
      },
      complete: () => {
        this.loaderService.loadingOff();
      }
    });
  }

  removePet(): void {
    this.loaderService.loadingOn();

    const petId: number = 5;

    this.petService.deactivatePet(petId).subscribe({
      next: () => {
        console.log('Pet was deactivated');
        this.notificationService.showSuccess('Pet has been deactivated');
      },
      error: (error: any) => {
        console.log(`Error deactivating pet ${petId}`);
        this.notificationService.showError('Error deactivating pet');
      },
      complete: () => {
        this.loaderService.loadingOff();
      }
    });
  }

  downloadQrCode(): void {
    if (!this.pets[0].qrCodeBase64) return;

    const link = document.createElement('a');
    link.href = `data:image/png;base64,${this.pets[0].qrCodeBase64}`;
    link.download = `${this.pets[0].name}-qrcode.png`;
    link.click();
  }

  setActivePet(pet: PetDto): void {
    if (pet === this.activePet){
      this.activePet = undefined;
    }
    else{
    this.activePet = pet;
    }
  }

  addNewPet() {

  }

  selectPet(pet: any) {

  }













  isEditMode = false;
  
  petInfo: PetInfo = {
    name: 'Toby',
    nickname: 'Goofy',
    species: 'Dog',
    breed: 'Golden Retriever',
    sex: 'Male',
    birthdate: '10/23/2019',
    weight: '55 lbs'
  };

  // Backup for cancel
  originalPetInfo: PetInfo = { ...this.petInfo };

  toggleEditMode() {
    this.isEditMode = true;
    this.originalPetInfo = { ...this.petInfo };
  }

  saveChanges() {
    this.isEditMode = false;
    // Here you would typically save to backend
    console.log('Saved:', this.petInfo);
  }

  cancelEdit() {
    this.petInfo = { ...this.originalPetInfo };
    this.isEditMode = false;
  }
}
