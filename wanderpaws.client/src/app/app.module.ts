import { HttpClientModule } from '@angular/common/http';
import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';

import { AppRoutingModule } from './app-routing.module';
import { AppComponent } from './app.component';
import { CoreModule } from './core/core.module';
import { AuthModule } from './features/auth/auth.module';
import { DashboardComponent } from './features/dashboard/components/dashboard/dashboard.component';
import { UserProfileModule } from './features/userProfile/user-profile.module';
import { DashboardModule } from './features/dashboard/dashboard.module';
import { SharedModule } from './shared/shared.module';
import { provideAnimationsAsync } from '@angular/platform-browser/animations/async';
import { providePrimeNG } from 'primeng/config';
import Lara from '@primeuix/themes/lara';
import { ButtonModule } from 'primeng/button';
import { PetListingDetailComponent } from './features/pet-listing/pet-listing-detail/pet-listing-detail.component';

@NgModule({
  declarations: [
    AppComponent,
    DashboardComponent,
    PetListingDetailComponent,
    // CategoriesModule ??
  ],
  imports: [
    BrowserModule, HttpClientModule,
    AppRoutingModule,
    BrowserAnimationsModule,
    CoreModule,
    AuthModule,
    UserProfileModule,
    DashboardModule,
    SharedModule,
    ButtonModule
  ],
  providers: [
    provideAnimationsAsync(),
    providePrimeNG({
      theme: {
        preset: Lara,
        options: {
          darkModeSelector: false || 'none'
        },
      }
    })],
  bootstrap: [AppComponent],
})
export class AppModule { }
