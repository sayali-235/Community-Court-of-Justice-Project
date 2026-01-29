import { TestBed } from '@angular/core/testing';

import { WelcomecontentService } from './welcomecontent.service';

describe('WelcomecontentService', () => {
  let service: WelcomecontentService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(WelcomecontentService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
