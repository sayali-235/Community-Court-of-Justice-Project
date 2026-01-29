import { TestBed } from '@angular/core/testing';

import { NoticeregistrationserviceService } from './noticeregistrationservice.service';

describe('NoticeregistrationserviceService', () => {
  let service: NoticeregistrationserviceService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(NoticeregistrationserviceService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
