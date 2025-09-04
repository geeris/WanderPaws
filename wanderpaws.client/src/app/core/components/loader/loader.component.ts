import { Component, ContentChild, Input, TemplateRef } from '@angular/core';
import { Observable, tap } from 'rxjs';
import { LoaderService } from '../../services/loader.service';
import { RouteConfigLoadEnd, RouteConfigLoadStart, Router } from '@angular/router';

@Component({
  selector: 'app-loader',
  templateUrl: './loader.component.html',
  styleUrl: './loader.component.scss'
})
export class LoaderComponent {
  loading$: Observable<boolean>;

  @Input()
  detectRouteTransitions = false;

  @ContentChild("loading")
  customLoadingIndicator: TemplateRef<any> | null = null;

  constructor(
  private loaderService: LoaderService, 
  private router: Router) {
    this.loading$ = this.loaderService.loading$;
  }

  ngOnInit() {
    if (this.detectRouteTransitions) {
      this.router.events
        .pipe(
          tap((event) => {
            if (event instanceof RouteConfigLoadStart) {
              this.loaderService.loadingOn();
            } else if (event instanceof RouteConfigLoadEnd) {
              this.loaderService.loadingOff();
            }
          })
        )
        .subscribe();
    }
  }
}
