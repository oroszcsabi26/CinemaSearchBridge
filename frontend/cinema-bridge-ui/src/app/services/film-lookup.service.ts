import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CINEMA_API_CONFIG } from '../cinema-api.config';
import { FilmApiSource, FilmSearchResponse } from '../models/film-search.models';

@Injectable({
  providedIn: 'root'
})
export class FilmLookupService {
  constructor(private readonly http: HttpClient) {}

  searchFilms(title: string, apiSource: FilmApiSource): Observable<FilmSearchResponse> {
    const encodedTitle = encodeURIComponent(title.trim());

    return this.http.get<FilmSearchResponse>(
      `${CINEMA_API_CONFIG.baseUrl}/movies/${encodedTitle}?api=${apiSource}`
    );
  }
}