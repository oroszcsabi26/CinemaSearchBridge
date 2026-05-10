/// <reference types="jasmine" />
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { HttpErrorResponse } from '@angular/common/http';
import { of, throwError } from 'rxjs';
import { TitleLookupPanelComponent } from './title-lookup-panel.component';
import { FilmLookupService } from '../services/film-lookup.service';
import { FilmSearchResponse } from '../models/film-search.models';

describe('TitleLookupPanelComponent', () => {
  let component: TitleLookupPanelComponent;
  let fixture: ComponentFixture<TitleLookupPanelComponent>;
  let filmLookupSpy: jasmine.SpyObj<FilmLookupService>;

  beforeEach(async () => {
    filmLookupSpy = jasmine.createSpyObj<FilmLookupService>('FilmLookupService', [
      'searchFilms'
    ]);

    await TestBed.configureTestingModule({
      imports: [TitleLookupPanelComponent],
      providers: [
        {
          provide: FilmLookupService,
          useValue: filmLookupSpy
        }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(TitleLookupPanelComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create the title lookup panel', () => {
    expect(component).toBeTruthy();
  });

  it('should not call the backend when the movie title is empty', () => {
    component.searchTitle = '   ';

    component.search();

    expect(component.errorMessage).toBe('Please enter a movie title.');
    expect(component.films.length).toBe(0);
    expect(component.hasSearched).toBeFalse();
    expect(filmLookupSpy.searchFilms).not.toHaveBeenCalled();
  });

  it('should display movies when the lookup service returns results', () => {
    const response: FilmSearchResponse = {
      movies: [
        {
          Title: 'Harbor of Glass',
          Year: '2011',
          Director: ['Mara Veldt']
        }
      ]
    };

    filmLookupSpy.searchFilms.and.returnValue(of(response));

    component.searchTitle = 'Harbor of Glass';
    component.selectedSource = 'tmdb';

    component.search();

    expect(filmLookupSpy.searchFilms).toHaveBeenCalledOnceWith('Harbor of Glass', 'tmdb');
    expect(component.isLoading).toBeFalse();
    expect(component.errorMessage).toBe('');
    expect(component.hasSearched).toBeTrue();
    expect(component.films.length).toBe(1);
    expect(component.films[0].Title).toBe('Harbor of Glass');
    expect(component.films[0].Director).toContain('Mara Veldt');
  });

  it('should show an error message when the backend returns a text error', () => {
    const error = new HttpErrorResponse({
      status: 400,
      error: 'API name is required. Supported values: omdb, tmdb.'
    });

    filmLookupSpy.searchFilms.and.returnValue(
      throwError(() => error)
    );

    component.searchTitle = 'Northern Signal';
    component.selectedSource = 'omdb';

    component.search();

    expect(component.isLoading).toBeFalse();
    expect(component.films.length).toBe(0);
    expect(component.errorMessage).toBe('API name is required. Supported values: omdb, tmdb.');
  });

  it('should reset the form state when clear is called', () => {
    component.searchTitle = 'Silent Meridian';
    component.selectedSource = 'tmdb';
    component.films = [
      {
        Title: 'Silent Meridian',
        Year: '2020',
        Director: ['Elena Kovács', 'Jonas Rhee']
      }
    ];
    component.errorMessage = 'Some error';
    component.hasSearched = true;

    component.clear();

    expect(component.searchTitle).toBe('');
    expect(component.selectedSource).toBe('omdb');
    expect(component.films.length).toBe(0);
    expect(component.errorMessage).toBe('');
    expect(component.hasSearched).toBeFalse();
  });
});