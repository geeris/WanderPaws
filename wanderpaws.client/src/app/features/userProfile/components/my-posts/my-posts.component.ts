import { Component } from '@angular/core';

@Component({
  selector: 'app-my-posts',
  templateUrl: './my-posts.component.html',
  styleUrl: './my-posts.component.scss'
})
export class MyPostsComponent {
  missingPets: any = [];

  constructor() {

  }

  ngOnInit() {
    console.log('Missing pets:', this.missingPets);
    console.log('Array length:', this.missingPets.length);
  }

  openDetails(petId: number): void {
    console.log(`Opening details for pet ID: ${petId}`);
  };
}