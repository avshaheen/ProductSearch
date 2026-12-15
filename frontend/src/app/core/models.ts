// The shapes of the JSON the API sends back (they match the ...VM classes in C#).

export interface Product {
  id: string;
  name: string;
  category: string;
  brand: string;
  description: string;
  price: number;
  createdAt: string;
  updatedAt: string;
}

/** Body of POST /api/products and PUT /api/products/{id} */
export interface SaveProduct {
  name: string;
  category: string;
  brand: string;
  description: string;
  price: number;
}

export type SearchMode = 'Semantic' | 'Keyword';

export interface SearchRequest {
  q: string;
  mode: SearchMode;
  category: string | null;
  maxPrice: number | null;
}

export interface SearchResult {
  product: Product;
  /** 0..1, 1 = same meaning. Null for keyword search. */
  score: number | null;
}

/** Returned by GET /api/search */
export interface SearchResponse {
  query: string;
  mode: SearchMode;
  results: SearchResult[];
  elapsedMs: number;
}

/** RFC 9457 problem details returned by the API. */
export interface ProblemDetails {
  title?: string;
  detail?: string;
  status?: number;
  errors?: Record<string, string[]>;
}
