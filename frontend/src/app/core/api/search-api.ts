import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

import { SearchRequest, SearchResponse } from '../models';

/** Calls SearchController. */
@Injectable({ providedIn: 'root' })
export class SearchApi {
  private readonly http = inject(HttpClient);

  search(request: SearchRequest): Observable<SearchResponse> {
    // HttpParams encodes special characters, e.g. "Home & Kitchen" -> "Home%20%26%20Kitchen".
    let params = new HttpParams().set('q', request.q).set('mode', request.mode);
    if (request.category) {
      params = params.set('category', request.category);
    }
    if (request.maxPrice !== null) {
      params = params.set('maxPrice', request.maxPrice);
    }
    return this.http.get<SearchResponse>('/api/search', { params });
  }
}
