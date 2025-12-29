import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { LoaderService } from '../../../../core/services/loader.service';
import { NotificationService } from '../../../../core/services/notification.service';
import { UserService } from '../../../auth/services/user.service';
import { GetCurrentUserQuery, UpdateUserCommand, UserDto } from '../../../auth/models/user.model';

@Component({
  selector: 'app-user-info',
  templateUrl: './user-info.component.html',
  styleUrl: './user-info.component.scss'
})
export class UserInfoComponent implements OnInit {
  userForm!: FormGroup;
  user?: UserDto;
  mode: 'view' | 'edit' = 'view';

  constructor(
    private fb: FormBuilder,
    private loaderService: LoaderService,
    private notificationService: NotificationService,
    private userService: UserService
  ) { }

  ngOnInit(): void {
    this.initForm();
    this.getuser();
  }

  initForm(): void {
    this.userForm = this.fb.nonNullable.group({
      fullName: ['', Validators.required],
      email: ['', [Validators.required, Validators.email]],
      phoneNumber: ['', Validators.required],
      addressInfo: this.fb.group({
        address: [''],
        municipality: [''],
        zipCode: ['', [Validators.pattern(/^\d{5}$/)]]
      }),
      imageUrl: ['']
    });
  }

  getuser(): void {
    this.loaderService.loadingOn();
    const query: GetCurrentUserQuery = {};

    this.userService.getCurrentUser(query).subscribe({
      next: (profile: UserDto) => {
        console.log(profile);
        this.user = profile;
        this.populateForm();
      },
      error: (error: any) => {
        console.error('Error loading user profile:', error);
        this.notificationService.showError('Failed to load profile');
      },
      complete: () => {
        this.loaderService.loadingOff();
      }
    });
  }

  populateForm(): void {
    if (this.user) {
      this.userForm.patchValue({
        fullName: this.user.fullName,
        email: this.user.email,
        phoneNumber: this.user.phoneNumber,
        addressInfo: {
          address: this.user.address,
          municipality: this.user.municipality,
          zipCode: this.user.zipCode
        },
        // imageUrl: this.user.
      });
    }
  }

  submitUser(): void {
    if (!this.userForm.get('fullName')?.valid ||
      !this.userForm.get('email')?.valid ||
      !this.userForm.get('phoneNumber')?.valid) {
      this.userForm.markAllAsTouched();
      this.notificationService.showError('Please fill in all required fields');
      return;
    }

    this.updateuser();
  }

  updateuser(): void {
    if (!this.user) {
      this.notificationService.showError('No profile loaded');
      return;
    }

    this.loaderService.loadingOn();

    const formValue = this.userForm.value;
    const updateUserCommand: UpdateUserCommand = {
      id: this.user.id,
      fullName: formValue.fullName,
      email: formValue.email,
      phoneNumber: formValue.phoneNumber,
      address: formValue.addressInfo.address,
      municipality: formValue.addressInfo.municipality,
      zipCode: formValue.addressInfo.zipCode
    };

    this.userService.updateUser(updateUserCommand).subscribe({
      next: (updatedProfile: UserDto) => {
        console.log(updatedProfile);
        this.user = updatedProfile;
        this.mode = 'view';
        this.notificationService.showSuccess('Profile updated successfully');
      },
      error: (error: any) => {
        console.error('Error updating profile:', error);
        this.notificationService.showError('Failed to update profile');
      },
      complete: () => {
        this.loaderService.loadingOff();
      }
    });
  }

  handleEdit(): void {
    this.mode = 'edit';
    this.populateForm();
  }

  handleCancel(): void {
    this.mode = 'view';

    this.populateForm();
  }

  get isEditing(): boolean {
    return this.mode === 'edit';
  }

  get addressInfo(): FormGroup {
    return this.userForm.get('addressInfo') as FormGroup;
  }
}