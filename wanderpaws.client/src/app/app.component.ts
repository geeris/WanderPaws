import { Component, OnInit } from '@angular/core';
import { AuthService } from './features/auth/services/auth.service';
import { PrimeNG } from 'primeng/config';
import Lara from '@primeuix/themes/lara';

interface WeatherForecast {
  date: string;
  temperatureC: number;
  temperatureF: number;
  summary: string;
}

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrl: './app.component.scss'
})
export class AppComponent implements OnInit {
  public forecasts: WeatherForecast[] = [];
  constructor(private authService: AuthService, private primeng: PrimeNG) { 
  
  }

  
  setLight(){
    this.primeng.theme.set({
      preset: Lara,
      options: {dark:false}
    })
  }

  setDark(){
    this.primeng.theme.set({
      preset: LargestContentfulPaint,
      options: {dark:true}
    })
  }

  ngOnInit() { }

  logout() {
    this.authService.logout();
  }
}


function updatePrimaryPalette(arg0: { 50: string; 100: string; 200: string; 300: string; 400: string; 500: string; 600: string; 700: string; 800: string; 900: string; 950: string; }) {
  throw new Error('Function not implemented.');
}

function updatePreset(arg0: { semantic: { primary: { 50: string; 100: string; 200: string; 300: string; 400: string; 500: string; 600: string; 700: string; 800: string; 900: string; 950: string; }; }; }) {
  throw new Error('Function not implemented.');
}

function definePreset(Aura: any, arg1: { semantic: { primary: { 50: string; 100: string; 200: string; 300: string; 400: string; 500: string; 600: string; 700: string; 800: string; 900: string; 950: string; }; }; }) {
  throw new Error('Function not implemented.');
}
// getForecasts() {
//   this.http.get<WeatherForecast[]>('/weatherforecast').subscribe(
//     (result) => {
//       this.forecasts = result;
//     },
//     (error) => {
//       console.error(error);
//     }
//   );
// }

// title = 'wanderpaws.client';
// }
