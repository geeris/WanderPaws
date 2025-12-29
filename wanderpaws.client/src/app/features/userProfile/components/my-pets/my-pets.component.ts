import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { PetService } from '../../services/pet.service';
import { CreatePetCommand, PetDto, UpdatePetCommand } from '../../models/pet.module';
import { LoaderService } from '../../../../core/services/loader.service';
import { NotificationService } from '../../../../core/services/notification.service';
import { Breed, BreedDto, PetAge, PetGender, PetLookupDto, PetSize, PetType } from '../../models/lookup.module';
import { LookupService } from '../../services/lookup.service';
import { ActivatedRoute } from '@angular/router';
import { distinctUntilChanged, filter } from 'rxjs';

// TO DO: Load breed select options based on the selected Pet Type

@Component({
  selector: 'app-my-pets',
  templateUrl: './my-pets.component.html',
  styleUrl: './my-pets.component.scss'
})
export class MyPetsComponent implements OnInit {
  petForm!: FormGroup;

  pets: PetDto[] = [];
  activePet?: PetDto;

  mode: 'view' | 'edit' | 'add' = 'view';

  petTypeOptions: PetType[] = [];
  breedOptions: Breed[] = [];
  genderOptions: PetGender[] = [];
  ageOptions: PetAge[] = [];
  sizeOptions: PetSize[] = [];

  constructor(
    private fb: FormBuilder,
    private loaderService: LoaderService,
    private notificationService: NotificationService,
    private petService: PetService,
    private lookupService: LookupService,
    private route: ActivatedRoute
  ) {
    //this.getPetById();
    //this.createPet();
    //this.updatePet();
    //this.removePet();
  }

  ngOnInit(): void {
    //const contactId = this.route.snapshot.params['id'];
    this.getPetsByOwner();
    this.getPetLookups();
    this.initForm();
  }

  initForm(): void {
    this.petForm = this.fb.nonNullable.group({
      name: ['', Validators.required],
      petTypeId: [<number | null>null, Validators.required],
      breedId: [<number | null>null, Validators.required],
      sizeId: [null, Validators.required],
      genderId: [null, Validators.required],
      ageId: [null, Validators.required],
      imageUrl: ['']
    });

    this.petForm.controls['petTypeId'].valueChanges
      .pipe(
        filter(value => value !== null && value !== undefined)
      )
      .subscribe(selectedValue => {
        this.lookupService.getBreedsByPetTypeIdAsync(selectedValue).subscribe({
          next: (breeds: BreedDto[]) => {
            this.breedOptions = breeds;
          },
          error: (error: any) => {
            console.log('Error loading breeds:', error)
          }
        })
      })
  }

  getPetLookups(): void {
    this.loaderService.loadingOn();

    this.lookupService.getPetLookups().subscribe({
      next: (petLookups: PetLookupDto) => {
        this.petTypeOptions = petLookups.petTypes;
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

  submitPet() {
    if (this.petForm.invalid) {
      this.petForm.markAllAsTouched();
      this.notificationService.showError('Please fill in all required fields');
      return;
    }

    if (this.mode === 'edit') {
      this.updatePet();
    } else if (this.mode === 'add') {
      this.createPet();
    }
  }

  createPet(): void {
    this.loaderService.loadingOn();

    // const createPet: CreatePetCommand = {
    //   name: "Kuci 2",
    //   petTypeId: 1,
    //   breedId: 1,
    //   genderId: 1,
    //   ageId: 1,
    //   sizeId: 1
    // }

    const petData = this.petForm.value;
    const createPet: CreatePetCommand = {
      name: petData.name,
      petTypeId: petData.petTypeId,
      breedId: petData.breedId,
      genderId: petData.genderId,
      ageId: petData.ageId,
      sizeId: petData.sizeId
    };

    this.petService.createPet(createPet).subscribe({
      next: (createdPet: PetDto) => {
        this.pets = [...this.pets, createdPet];
        this.activePet = createdPet;
        this.mode = 'view';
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
    if (!this.activePet) {
      this.notificationService.showError('No pet selected');
      return;
    }

    this.loaderService.loadingOn();

    // const updatePet: UpdatePetCommand = {
    //   id: 5,
    //   name: 'Novi Kuci Updated',
    //   petTypeId: 1,
    //   breedId: 2,
    //   genderId: 1,
    //   ageId: 1,
    //   sizeId: 1
    // };

    const petData = this.petForm.value;
    const updatePet: UpdatePetCommand = {
      id: this.activePet.id,
      name: petData.name,
      petTypeId: petData.petTypeId,
      breedId: petData.breedId,
      genderId: petData.genderId,
      ageId: petData.ageId,
      sizeId: petData.sizeId
    };

    this.petService.updatePet(updatePet).subscribe({
      next: (updatedPet: PetDto) => {
        console.log(updatedPet);

        // Update pet in the list
        const index = this.pets.findIndex(p => p.id === updatedPet.id);
        if (index !== -1) {
          this.pets[index] = updatedPet;
        }

        this.activePet = updatedPet;
        this.mode = 'view';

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

  setActivePet(pet: PetDto): void {
    this.activePet = this.activePet === pet ? undefined : pet;
    this.mode = this.activePet ? 'view' : 'view';
  }

  addNewPet() {
    this.mode = 'add';

    this.activePet = {
      id: 0,
      name: '',
      petType: '',
      breed: '',
      gender: '',
      age: '',
      size: '',
      imageUrl: '',
      qrCodeBase64: ''
    } as PetDto;

    this.petForm.reset();
  }

  cancelAdd(): void {
    this.activePet = undefined;
    this.mode = 'view';
    this.petForm.reset();
  }

  toggleEditMode(): void {
    this.mode = 'edit';

    if (this.activePet) {
      this.petForm.patchValue({
        name: this.activePet.name,
        petTypeId: this.activePet.petTypeId,
        breedId: Number(this.activePet.breedId),
        sizeId: this.activePet.sizeId,
        genderId: this.activePet.genderId,
        ageId: this.activePet.ageId,
        imageUrl: this.activePet.imageUrl
      });
    }
  }

  cancelEdit(): void {
    this.mode = 'view';
    // Display previous pet and return previous form values
    if (this.activePet) {
      this.petForm.patchValue({
        name: this.activePet.name,
        petTypeId: this.activePet.petTypeId,
        breedId: Number(this.activePet.breedId),
        sizeId: this.activePet.sizeId,
        genderId: this.activePet.genderId,
        ageId: this.activePet.ageId,
        imageUrl: this.activePet.imageUrl
      });
    }
  }

  downloadQrCode(): void {
    if (!this.pets[0].qrCodeBase64) return;

    const link = document.createElement('a');
    link.href = `data:image/png;base64,${this.pets[0].qrCodeBase64}`;
    link.download = `${this.pets[0].name}-qrcode.png`;
    link.click();
  }

  trackByPetId(index: number, pet: PetDto): number {
    return pet.id;
  }

  // Remove pet

  confirmRemovePet(): void {
    if (!this.activePet) return;

    if (confirm(`Are you sure you want to remove ${this.activePet.name}?`)) {
      this.removePet();
    }
  }

  removePet(): void {
    if (!this.activePet) return;

    this.loaderService.loadingOn();

    // const petId: number = 5;

    this.petService.deactivatePet(this.activePet.id).subscribe({
      next: () => {
        this.pets = this.pets.filter(p => p.id !== this.activePet!.id);
        this.activePet = undefined;
        this.mode = 'view';
        this.notificationService.showSuccess('Pet removed successfully');
      },
      error: (error) => {
        console.error('Error removing pet:', error);
        this.notificationService.showError('Failed to remove pet');
      },
      complete: () => {
        this.loaderService.loadingOff();
      }
    });
  }
}

