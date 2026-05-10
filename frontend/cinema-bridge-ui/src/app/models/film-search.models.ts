export interface FilmSearchResponse {
  movies: FilmMatchItem[];
}

export interface FilmMatchItem {
  Title: string;
  Year: string;
  Director: string[];
}

export type FilmApiSource = 'omdb' | 'tmdb';