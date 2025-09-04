import { Component } from '@angular/core';
import { AuthService } from '../../../features/auth/services/auth.service';

@Component({
  selector: 'app-nav',
  templateUrl: './nav.component.html',
  styleUrl: './nav.component.scss'
})
export class NavComponent {
  isActive = false;
  items: any[];

  constructor(private authService: AuthService) {
    this.items = [
      {
        label: 'Home',
        routerLink: ['/dashboard'],
      },
      {
        label: 'Profile',
        routerLink: ['/profile'],
      },
      {
        label: 'Logout',
        command: () => authService.logout()
      }
    ];
  }

  setAsActive(selectedItem: any) {
    this.items.forEach(item => (item.isActive = false));

    selectedItem.isActive = true;
  }
}
