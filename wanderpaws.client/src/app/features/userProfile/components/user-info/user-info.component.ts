import { Component } from '@angular/core';
import { UserService } from '../../../auth/services/user.service';
import { NotificationService } from '../../../../core/services/notification.service';
import { LoaderService } from '../../../../core/services/loader.service';
import { FormControl, FormGroup } from '@angular/forms';
import { GetCurrentUserQuery, UserDto } from '../../../auth/models/user.model';

@Component({
  selector: 'app-user-info',
  templateUrl: './user-info.component.html',
  styleUrl: './user-info.component.scss'
})
export class UserInfoComponent {
  userForm: FormGroup;
  // initialFormValue: UserDto | null = null;
  private initialFormValue?: UserDto;

  visible: boolean = false;

  constructor(
    private userService: UserService,

    private loaderService: LoaderService,
    private notificationService: NotificationService
  ) {
    this.userForm = new FormGroup({
      fullName: new FormControl(''),
      email: new FormControl({ value: '', disabled: true }),
      phoneNumber: new FormControl('')
    });

    // this.userForm = new this.fb({
    //   fullName:'',
    //    email: { value: '', disabled: true },
    //   phoneNumber: ''
    // });
  }

  resetForm() {
    if (this.initialFormValue) {
      this.userForm.patchValue(this.initialFormValue);
    }
  }

  updateProfile() {
  
    }
  

  loadUser() {
    this.loaderService.loadingOn();
    const query: GetCurrentUserQuery = {};

    this.userService.getCurrentUser(query).subscribe({
      next: (data: UserDto) => {
        this.loaderService.loadingOff();

        this.userForm.patchValue(data); //setValue
        this.initialFormValue = data;
      },
      error: (error: any) => {
        this.loaderService.loadingOff();
        console.error('Error loading user:', error);
      }
    })
  }

  ngOnInit(): void {
    this.loadUser();

    // this.categoryService.getCategories(query).subscribe({
    //   next: (data: CategoryDto[]) => {
    //     console.log(data); // You can use this data to update the component state
    //     this.data = data; // Update the data array with the fetched categories
    //   }
    // });
  }
}
