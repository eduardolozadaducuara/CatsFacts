export interface CatFact {
  fact: string;
  length: number;
}

export interface GifSearchResult {
  query: string;
  firstThreeWords: string;
  gifUrl: string;
  searchTimestamp: string;
  success: boolean;
}

export interface SearchHistory {
  id: number;
  searchDate: string;
  completeFact: string;
  searchQuery: string;
  gifUrl: string;
}

export interface ApiResponse<T> {
  success: boolean;
  message: string;
  data: T;
} 