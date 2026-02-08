import { Component, OnInit } from '@angular/core';
import { PetListingDto } from '../../models/pet-listing.module';
import { PetListingService } from '../../services/pet-listing.service';
import { PetListingStatus, PetListingType } from '../../../../core/enums';
import { LoaderService } from '../../../../core/services/loader.service';

@Component({
  selector: 'app-my-posts',
  templateUrl: './my-posts.component.html',
  styleUrl: './my-posts.component.scss'
})
export class MyPostsComponent implements OnInit {
  // Enums for template
  ListingType = PetListingType;
  ListingStatus = PetListingStatus;

  allListings: PetListingDto[] = [];
  currentPageListings: PetListingDto[] = [];

  // Pagination
  pageIndex = 0;
  pageSize = 1;

  onPageChange(event: any) {
    this.pageIndex = event.page;
    this.pageSize = event.rows;
    this.paginate();
  }

  paginate() {
    const start = this.pageIndex * this.pageSize;
    const end = start + this.pageSize;
    this.currentPageListings = this.allListings.slice(start, end);
  }

  constructor(
    private petListingService: PetListingService,
    private loaderService: LoaderService,
  ) { }

  ngOnInit(): void {
    this.loadListings();
  }

  loadListings(): void {
    this.loaderService.loadingOn();
    this.petListingService.getPetListings().subscribe({
      next: (data) => {
        this.allListings = data;
        this.paginate();
        console.log(data)
        this.loaderService.loadingOff();
      },
      error: (err) => {
        this.loaderService.loadingOff();
        console.error('Failed to load listings', err);
      }
    });
  }

  getRelativeTime(dateString: string): string {
    const date = new Date(dateString);
    const now = new Date();
    const diffMs = now.getTime() - date.getTime();
    const diffMins = Math.floor(diffMs / 60000);
    const diffHours = Math.floor(diffMins / 60);
    const diffDays = Math.floor(diffHours / 24);

    if (diffMins < 60) return `${diffMins}m ago`;
    if (diffHours < 24) return `${diffHours}h ago`;
    if (diffDays < 7) return `${diffDays}d ago`;
    return date.toLocaleDateString();
  }
}