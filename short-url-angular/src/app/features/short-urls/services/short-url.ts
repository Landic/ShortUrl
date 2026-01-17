import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, Observable, tap } from 'rxjs';
import { environment } from '../../../environments/environment';
import { 
  ShortUrl, 
  CreateShortUrlRequest, 
  CreateShortUrlResponse 
} from '../../../shared/models/short-url.model';

@Injectable({
  providedIn: 'root',
})
export class ShortUrlService {
  private readonly apiUrl = `${environment.apiUrl}/api/ShortUrls`; 

  private urlsSubject = new BehaviorSubject<ShortUrl[]>([]);
  public urls$ = this.urlsSubject.asObservable();

  private loadingSubject = new BehaviorSubject<boolean>(false);
  public loading$ = this.loadingSubject.asObservable();

  constructor(private http: HttpClient) {}

  getAll(): Observable<ShortUrl[]> {
    this.loadingSubject.next(true);
    return this.http.get<ShortUrl[]>(this.apiUrl)
      .pipe(
        tap(urls => {
          this.urlsSubject.next(urls);
          this.loadingSubject.next(false);
        })
      );
  }

  create(request: CreateShortUrlRequest): Observable<CreateShortUrlResponse> {
    return this.http.post<CreateShortUrlResponse>(this.apiUrl, request)
      .pipe(
        tap(newUrl => {
          const currentUrls = this.urlsSubject.value;
          this.urlsSubject.next([newUrl, ...currentUrls]);
        })
      );
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`)
      .pipe(
        tap(() => {
          const currentUrls = this.urlsSubject.value;
          this.urlsSubject.next(currentUrls.filter(url => url.id !== id));
        })
      );
  }

  resolve(shortCode: string): Observable<string> {
    return this.http.get(`${this.apiUrl}/${shortCode}`, { 
      responseType: 'text' 
    });
  }

  refresh(): void {
    this.getAll().subscribe();
  }

  clearState(): void {
    this.urlsSubject.next([]);
  }
}