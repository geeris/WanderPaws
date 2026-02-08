import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { LayoutComponent } from '../../core/components/layout/layout.component';
import { UserProfileComponent } from './pages/user-profile/user-profile.component';
import { PetListingDetailComponent } from '../pet-listing/pet-listing-detail/pet-listing-detail.component';

const routes: Routes = [
  {
    path: '',
    component: LayoutComponent,
    children: [
      {
        path: '',
        component: UserProfileComponent,
      },
      {
        path: 'pet-listing/:id',
        component: PetListingDetailComponent
      }
    ]
  },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class UserProfileRoutingModule {
  
}
