import { CommonModule } from '@angular/common';
import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { HttpErrorResponse } from '@angular/common/http';
import { FilmLookupService } from '../services/film-lookup.service';
import { FilmApiSource, FilmMatchItem } from '../models/film-search.models';

@Component({
  selector: 'app-title-lookup-panel',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './title-lookup-panel.component.html',
  styleUrl: './title-lookup-panel.component.css'
})
export class TitleLookupPanelComponent {
  private readonly filmLookupService = inject(FilmLookupService);

  searchTitle = '';
  selectedSource: FilmApiSource = 'omdb';
  films: FilmMatchItem[] = [];
  isLoading = false;
  errorMessage = '';
  hasSearched = false;

  search(): void {
    const trimmedTitle = this.searchTitle.trim();

    if (!trimmedTitle) {
      this.errorMessage = 'Please enter a movie title.';
      this.films = [];
      this.hasSearched = false;
      return;
    }

    this.isLoading = true;
    this.errorMessage = '';
    this.hasSearched = true;

    this.filmLookupService.searchFilms(trimmedTitle, this.selectedSource)
      .subscribe({
        next: response => {
          this.films = response.movies;
          this.isLoading = false;
        },
        error: error => {
          this.errorMessage = this.buildErrorMessage(error);
          this.films = [];
          this.isLoading = false;
        }
      });
  }

  clear(): void {
    this.searchTitle = '';
    this.selectedSource = 'omdb';
    this.films = [];
    this.errorMessage = '';
    this.hasSearched = false;
  }

  private buildErrorMessage(error: unknown): string {
    if (error instanceof HttpErrorResponse) {
      if (typeof error.error === 'string' && error.error.trim()) {
        return error.error;
      }

      if (error.error?.detail) {
        return error.error.detail;
      }

      return `Request failed with status code ${error.status}.`;
    }

    return 'Unexpected error occurred during the search.';
  }
}