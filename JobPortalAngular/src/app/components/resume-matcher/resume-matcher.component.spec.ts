import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ResumeMatcherComponent } from './resume-matcher.component';

describe('ResumeMatcherComponent', () => {
  let component: ResumeMatcherComponent;
  let fixture: ComponentFixture<ResumeMatcherComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ ResumeMatcherComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(ResumeMatcherComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
