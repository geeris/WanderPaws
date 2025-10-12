import { Component } from '@angular/core';
import { FormGroup } from '@angular/forms';

@Component({
  selector: 'app-my-pets',
  templateUrl: './my-pets.component.html',
  styleUrl: './my-pets.component.scss'
})
export class MyPetsComponent {
  petForm: FormGroup;
  genderOptions:any[]=[];
  petTypes:any[]=[];
  date:any;
  pets: any = [{
    name: "Dzeki",
    //image
  },
  {
    name: "Kuci",
    //image
  }]
  constructor(){
    this.genderOptions= [{ label: 'Male', value: 'male' },
    { label: 'Female', value: 'female' }];

    this.petForm = new FormGroup({});

    this.petTypes = [
      {
        label: 'Dog',
        value: 'dog'
      }
    ]
  }

  addNewPet() {

  }

  selectPet(pet: any) {

  }
}
