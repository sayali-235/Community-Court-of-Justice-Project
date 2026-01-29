import { TestBed } from '@angular/core/testing';

import { CommonSearchService } from './common-search.service';

describe('CommonSearchService', () => {
  let service: CommonSearchService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(CommonSearchService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
