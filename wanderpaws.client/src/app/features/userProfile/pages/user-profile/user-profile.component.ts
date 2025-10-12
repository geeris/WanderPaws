import { Component } from '@angular/core';
import { GetCurrentUserQuery, UserDto } from '../../../auth/models/user.model';
import { FormControl, FormGroup } from '@angular/forms';
import { NotificationService } from '../../../../core/services/notification.service';
import { LoaderService } from '../../../../core/services/loader.service';
import { UserService } from '../../../auth/services/user.service';

@Component({
  selector: 'app-user-profile',
  templateUrl: './user-profile.component.html',
  styleUrl: './user-profile.component.scss'
})
export class UserProfileComponent {
    createCategory(): void {
      //this.visible = false
  
      // this.categoryService.createCategory(new createcategorycommand).subscribe(
      //   (response) => {
      //     this.notificationService.showSuccess(response)
  
      // let command: createautidevent = this.form.getrawvalue();
  
      // Ažuriranje UI-a sa novim podacima (ako je potrebno)
      // this.categories.push(response.category); // Dodajte novi element u listu
      //   }
      // )
      console.log("dodavanje")
    }
  
    // deleteCategory(): void {
  
    //   if (this.selectedCategory?.id !== undefined) {
    //     let command: DeleteCategoryCommand = {
    //       id: this.selectedCategory.id
    //     };
  
    //     // this.categoryService.deleteCategory(command).subscribe(
    //     //   (response) => {
    //     //     this.notificationService.showSuccess(response)
  
    //         //Ažuriranje UI-a (npr. uklanjanje obrisanog elementa iz liste)
    //         //this.categories = this.categories.filter((category) => category.id !== response.deletedId);
    //       }
    //     )
    //   }
    // }
}
