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
import { UserInfoComponent } from './components/user-info/user-info.component';
import { MyPetsComponent } from './components/my-pets/my-pets.component';
import { MyPostsComponent } from './components/my-posts/my-posts.component';
import { IconField } from 'primeng/iconfield';
import { InputIcon } from 'primeng/inputicon';
import { SelectButtonModule } from 'primeng/selectbutton';
import { RadioButtonModule } from 'primeng/radiobutton';
import { TextareaModule } from 'primeng/textarea';
import { FileUploadModule } from 'primeng/fileupload';
import { SelectModule } from 'primeng/select';
import { PaginatorModule } from 'primeng/paginator';
import { DataViewModule } from 'primeng/dataview';
import { PetService } from './services/pet.service';
import { CardModule } from 'primeng/card';
import { QrCodeUrlPipe } from '../../shared/pipes/qr-code-url.pipe';

@NgModule({
  declarations: [
    UserProfileComponent,
    UserInfoComponent,
    MyPetsComponent,
    MyPostsComponent,
    QrCodeUrlPipe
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
    IconField,
    InputIcon,
    SelectButtonModule,
    RadioButtonModule,
    TextareaModule,
    FileUploadModule,
    SelectModule,
    DataViewModule,
PaginatorModule,
    FormsModule, ReactiveFormsModule,
    ButtonModule,
    DialogModule,
    InputTextModule,
    DropdownModule,
    InputGroupModule, InputGroupAddonModule,

    
    CardModule,
    // IconField,
    // InputIcon
  ]
})
export class UserProfileModule { }
