import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ShortUrl } from '../../../../shared/models/short-url.model';

@Component({
  selector: 'app-url-table',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './url-table.html',
  styleUrls: ['./url-table.scss']
})
export class UrlTable {
  @Input() urls: ShortUrl[] = [];
  @Input() isAuthenticated = false;
  @Input() isAdmin = false;
  @Input() currentUsername = '';
  
  @Output() deleteUrl = new EventEmitter<ShortUrl>();
  @Output() copyUrl = new EventEmitter<string>();

  canDelete(url: ShortUrl): boolean {
    return this.isAdmin || url.createdBy === this.currentUsername;
  }

  onDelete(url: ShortUrl): void {
    this.deleteUrl.emit(url);
  }

  onCopy(shortUrl: string): void {
    this.copyUrl.emit(shortUrl);
  }

  openUrl(url: string): void {
    window.open(url, '_blank');
  }
}