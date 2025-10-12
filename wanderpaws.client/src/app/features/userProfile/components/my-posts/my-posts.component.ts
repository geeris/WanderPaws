import { Component } from '@angular/core';

@Component({
  selector: 'app-my-posts',
  templateUrl: './my-posts.component.html',
  styleUrl: './my-posts.component.scss'
})
export class MyPostsComponent {
  missingPets:any = [];

  constructor(){
    
  }

  ngOnInit() {
    this.missingPets = [
    {
      id: 1,
      name: "Rex",
      breed: "German Shepherd",
      location: "Novi Beograd",
      date: "15. sep 2024",
      gender: "male",
      age: "Adult",
      size: "Large",
      photo: "https://images.unsplash.com/photo-1551717743-49959800b1f6?w=300&h=200&fit=crop",
      reward: true
    },
    {
      id: 2,
      name: "Mila",
      breed: "Persian Cat",
      location: "Zemun",
      date: "18. sep 2024",
      gender: "female",
      age: "Young",
      size: "Medium",
      photo: "https://images.unsplash.com/photo-1574158622682-e40e69881006?w=300&h=200&fit=crop",
      reward: false
    },
    {
      id: 3,
      name: "Buddy",
      breed: "Golden Retriever",
      location: "Vračar",
      date: "12. sep 2024",
      gender: "male",
      age: "Senior",
      size: "Large",
      photo: "https://images.unsplash.com/photo-1552053831-71594a27632d?w=300&h=200&fit=crop",
      reward: true
    },
    {
      id: 4,
      name: "Luna",
      breed: "Mixed breed",
      location: "Stari grad",
      date: "20. sep 2024",
      gender: "female",
      age: "Young",
      size: "Small",
      photo: "https://images.unsplash.com/photo-1583337130417-3346a1be7dee?w=300&h=200&fit=crop",
      reward: false
    }
  ];
  console.log('Missing pets:', this.missingPets);
  console.log('Array length:', this.missingPets.length);
}

  openDetails(petId: number): void {
    console.log(`Opening details for pet ID: ${petId}`);
    // Ovde bi se otvorila detail komponenta ili modal
  };
}

