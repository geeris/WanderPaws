import { NgModule } from '@angular/core';
import { CommonModule, NgIf } from '@angular/common';

import { UserProfileRoutingModule } from './user-profile-routing.module';
import { UserProfileComponent } from './pages/user-profile/user-profile.component';
import { MessageModule } from 'primeng/message';
import { BadgeModule } from 'primeng/badge';
import { TieredMenuModule } from 'primeng/tieredmenu';
import { TagModule } from 'primeng/tag';
import { ToolbarModule } from 'primeng/toolbar';
import { TabViewModule } from 'primeng/tabview';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { ButtonModule } from 'primeng/button';
import { DialogModule } from 'primeng/dialog';
import { InputTextModule } from 'primeng/inputtext';
import { DropdownModule } from 'primeng/dropdown';
import { InputGroupModule } from 'primeng/inputgroup';
import { InputGroupAddonModule } from 'primeng/inputgroupaddon';


@NgModule({
  declarations: [
    UserProfileComponent
  ],
  imports: [
     UserProfileRoutingModule,
        CommonModule,
        MessageModule,
        NgIf,
        BadgeModule,
        TieredMenuModule,
        TagModule,
        ToolbarModule,
        TabViewModule,
    
        
        FormsModule, ReactiveFormsModule,
        ButtonModule,
        DialogModule,
        InputTextModule,
        DropdownModule,
         InputGroupModule, InputGroupAddonModule,
        // IconField,
        // InputIcon
  ]
})
export class UserProfileModule { }
