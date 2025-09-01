import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ToastComponent } from './components/toast/toast.component';
import { ToastModule } from 'primeng/toast';
import { FooterLinkListComponent } from './components/footer-link-list/footer-link-list.component';
import { MapComponent } from './components/map/map.component';

@NgModule({
  declarations: [
    ToastComponent,
    FooterLinkListComponent,
    MapComponent
  ],
  imports: [
    CommonModule,
    ToastModule
  ],
  exports: [
    ToastModule,
    ToastComponent,
    FooterLinkListComponent,
    MapComponent
  ]
})
export class SharedModule { }
