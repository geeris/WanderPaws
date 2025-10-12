import { Component } from '@angular/core';
import { AuthService } from '../../../features/auth/services/auth.service';
import { Router } from '@angular/router';

@Component({
  selector: 'app-nav',
  templateUrl: './nav.component.html',
  styleUrl: './nav.component.scss'
})
export class NavComponent {
  isActive = false;
  items: any[];

  constructor(private authService: AuthService, private router: Router) {
    this.items = [
      {
        label: 'Home',
        command: () => this.router.navigate(['/dashboard'])
      },
      {
        label: 'Profile',
        command: () => this.router.navigate(['/profile'])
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
