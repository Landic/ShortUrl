export interface ShortUrl {
  id: number;
  originalUrl: string;
  shortCode: string;
  shortUrl: string;
  redirectCount: number;
  createdBy: string;
  createdAt: Date;
}

export interface CreateShortUrlRequest {
  originalUrl: string;
}

export interface CreateShortUrlResponse {
  id: number;
  originalUrl: string;
  shortCode: string;
  shortUrl: string;
  redirectCount: number;
  createdBy: string;
  createdAt: Date;
}