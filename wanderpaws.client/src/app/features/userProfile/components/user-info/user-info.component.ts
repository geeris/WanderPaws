import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { UserService } from '../../../auth/services/user.service';
import { ActivatedRoute } from '@angular/router';
import { NotificationService } from '../../../../core/services/notification.service';
import { GetCurrentUserQuery, UserDto } from '../../../auth/models/user.model';
import { LoaderService } from '../../../../core/services/loader.service';

interface UserProfile {
  fullName: string;
  email: string;
  phoneNumber: string;
  address: string;
  municipality: string;
  zipCode: string;
  imageUrl: string;
}

@Component({
  selector: 'app-user-info',
  templateUrl: './user-info.component.html',
  styleUrl: './user-info.component.scss'
})
export class UserInfoComponent implements OnInit {
  isEditing = false;

  userForm!: FormGroup;
  user?: UserDto;
  
  profile: UserProfile = {
    fullName: 'John Doe',
    email: 'john.doe@example.com',
    phoneNumber: '+381 64 123 4567',
    address: 'Bulevar Kralja Aleksandra 73',
    municipality: 'Vračar',
    zipCode: '11000',
    imageUrl: 'https://images.unsplash.com/photo-1472099645785-5658abf4ff4e?w=400&h=400&fit=crop'
  };

  constructor(
      private fb: FormBuilder,
      private notificationService: NotificationService,
      private petService: UserService,
      private route: ActivatedRoute,
      private loaderService: LoaderService,
      private userService: UserService
    ) {
    }

  editedProfile: UserProfile = { ...this.profile };

  ngOnInit(): void {
    this.initForm();
    this.loadUser();
  }

   initForm(): void {
      this.userForm = this.fb.nonNullable.group({
        fullName: ['', Validators.required],
        email: ['', [Validators.required, Validators.email]],
        phoneNumber: ['', Validators.required],
        addressInfo: this.fb.group({
          address: ['', Validators.required],
          municipality: ['', Validators.required],
          zipCode: ['', [Validators.required, Validators.pattern(/^\d{5}$/)]]
        }),
        imageUrl: ['']
      });
    }

    loadUser() {
    this.loaderService.loadingOn();
    const query: GetCurrentUserQuery = {};

    this.userService.getCurrentUser(query).subscribe({
      next: (data: UserDto) => {
        this.loaderService.loadingOff();

        this.userForm.patchValue(data); //setValue
        this.user = data;
      },
      error: (error: any) => {
        this.loaderService.loadingOff();
        console.error('Error loading user:', error);
      }
    })
  }

    submitUser() {
    }

  handleEdit(): void {
    this.editedProfile = { ...this.profile };
    this.isEditing = true;
  }

  handleSave(): void {
    this.profile = { ...this.editedProfile };
    this.isEditing = false;
    // Ovde možeš pozvati API za save
  }

  handleCancel(): void {
    this.editedProfile = { ...this.profile };
    this.isEditing = false;
  }

  getCurrentData(): UserProfile {
    return this.isEditing ? this.editedProfile : this.profile;
  }
}