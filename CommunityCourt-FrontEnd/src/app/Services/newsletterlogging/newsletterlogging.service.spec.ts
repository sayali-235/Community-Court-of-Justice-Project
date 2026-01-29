import { TestBed } from '@angular/core/testing';

import { NewsletterloggingService } from './newsletterlogging.service';

describe('NewsletterloggingService', () => {
  let service: NewsletterloggingService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(NewsletterloggingService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
