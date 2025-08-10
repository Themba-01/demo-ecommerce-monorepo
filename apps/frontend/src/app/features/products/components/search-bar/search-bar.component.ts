import { Component, inject } from '@angular/core';
import { Router } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { CUSTOM_ELEMENTS_SCHEMA } from '@angular/core';
import { SearchService } from '../../services/search.service';

@Component({
  selector: 'app-search-bar',
  templateUrl: './search-bar.component.html',
  styleUrl: './search-bar.component.scss',
  standalone: true,
  imports: [CommonModule, FormsModule],
  schemas: [CUSTOM_ELEMENTS_SCHEMA]
})
export class SearchBarComponent {
  searchService: SearchService = inject(SearchService);
  router: Router = inject(Router);
  query: string = '';

  onSearch() {
    if (this.query.trim()) {
      this.searchService.search(this.query);
      this.router.navigate(['/products/search'], { queryParams: { query: this.query } });
    }
  }

  clearSearch() {
    this.query = '';
    this.searchService.results.set([]);
    this.searchService.totalItems.set(0);
    this.searchService.error.set(null);
  }
}