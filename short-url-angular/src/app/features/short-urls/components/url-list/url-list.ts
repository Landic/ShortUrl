import { Component, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Subject, takeUntil } from 'rxjs';
import { ShortUrlService } from '../../services/short-url';
import { Auth } from '../../../../core/services/auth';
import { ShortUrl, CreateShortUrlRequest } from '../../../../shared/models/short-url.model';
import { UrlTable } from '../url-table/url-table';
import { UrlForm } from '../url-form/url-form';

@Component({
  selector: 'app-url-list',
  standalone: true,
  imports: [CommonModule, UrlTable, UrlForm],
  templateUrl: './url-list.html',
  styleUrls: ['./url-list.scss']
})
export class UrlList implements OnInit, OnDestroy {
  urls: ShortUrl[] = [];
  loading = false;
  errorMessage = '';
  successMessage = '';
  
  isAuthenticated = false;
  isAdmin = false;
  currentUsername = '';

  private destroy$ = new Subject<void>();

  constructor(
    private urlService: ShortUrlService,
    private authService: Auth
  ) {}

  ngOnInit(): void {
    this.authService.currentUser$
      .pipe(takeUntil(this.destroy$))
      .subscribe(user => {
        this.isAuthenticated = !!user;
        this.isAdmin = user?.role === 'Admin';
        this.currentUsername = user?.name || '';
      });

    this.urlService.urls$
      .pipe(takeUntil(this.destroy$))
      .subscribe(urls => {
        this.urls = urls;
      });

    this.urlService.loading$
      .pipe(takeUntil(this.destroy$))
      .subscribe(loading => {
        this.loading = loading;
      });

    this.loadUrls();
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  loadUrls(): void {
    this.errorMessage = '';
    this.urlService.getAll()
      .subscribe({
        error: (error) => {
          this.errorMessage = 'Failed to load URLs. Please try again.';
          console.error('Error loading URLs:', error);
        }
      });
  }

  onCreateUrl(originalUrl: string): void {
    this.errorMessage = '';
    this.successMessage = '';

    const request: CreateShortUrlRequest = { originalUrl };

    this.urlService.create(request)
      .subscribe({
        next: (response) => {
          this.successMessage = `Short URL created: ${response.shortUrl}`;
          setTimeout(() => this.successMessage = '', 5000);
        },
        error: (error) => {
          this.errorMessage = error.message || 'Failed to create short URL';
        }
      });
  }

  onDeleteUrl(url: ShortUrl): void {
    if (!this.canDelete(url)) {
      this.errorMessage = 'You do not have permission to delete this URL';
      return;
    }

    if (!confirm(`Are you sure you want to delete this URL?\n${url.shortUrl}`)) {
      return;
    }

    this.errorMessage = '';
    this.urlService.delete(url.id)
      .subscribe({
        next: () => {
          this.successMessage = 'URL deleted successfully';
          setTimeout(() => this.successMessage = '', 3000);
        },
        error: (error) => {
          this.errorMessage = error.message || 'Failed to delete URL';
        }
      });
  }

  canDelete(url: ShortUrl): boolean {
    return this.isAdmin || url.createdBy === this.currentUsername;
  }

  onCopyUrl(shortUrl: string): void {
    navigator.clipboard.writeText(shortUrl).then(() => {
      this.successMessage = 'URL copied to clipboard!';
      setTimeout(() => this.successMessage = '', 2000);
    });
  }

  refresh(): void {
    this.loadUrls();
  }
}