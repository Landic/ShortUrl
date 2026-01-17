import { Injectable } from '@angular/core';
import { Router, CanActivate } from '@angular/router';
import { Auth } from '../services/auth';

@Injectable({
  providedIn: 'root'
})
export class AdminGuard implements CanActivate {
  constructor(
    private router: Router,
    private authService: Auth
  ) {}

  canActivate(): boolean {
    if (this.authService.isAuthenticated && this.authService.isAdmin) {
      return true;
    }

    this.router.navigate(['/urls']);
    return false;
  }
}