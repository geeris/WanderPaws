import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { LayoutComponent } from '../../core/components/layout/layout.component';
import { PetProfileQrCodeComponent } from './components/pet-profile-qr-code/pet-profile-qr-code.component';

// const routes: Routes = [
//     { path: '', component: DashboardOverviewComponent },
// ];

const routes: Routes = [
  {
    path: '',
    component: LayoutComponent,
    children: [
    //   {
    //     path: '',
    //     component: PetProfileQrCodeComponent,
    //   },
      {
        path: ':petQrCodeId',
        component: PetProfileQrCodeComponent,
      },
    ]
  },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class PetRoutingModule { }
