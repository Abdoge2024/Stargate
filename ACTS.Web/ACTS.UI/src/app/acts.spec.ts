import { provideHttpClient, HttpErrorResponse } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { ActsApi, errorMessage } from './acts-api';
import { addDays, formatDay } from './dates';
import { Person, statusOf } from './models';
import { TimeAxis } from './time-axis';

const person = (values: Partial<Person>): Person => ({
  personId: 1, name: 'Test', currentRank: null, currentDutyTitle: null,
  careerStartDate: null, careerEndDate: null, ...values,
});

describe('ActsApi', () => {
  let api: ActsApi;
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({ providers: [provideHttpClient(), provideHttpClientTesting()] });
    api = TestBed.inject(ActsApi);
    http = TestBed.inject(HttpTestingController);
  });
  afterEach(() => http.verify());

  it('unwraps the list of people', async () => {
    const result = api.getPeople();
    http.expectOne('/Person').flush({ people: [person({ name: 'Jane Doe' })] });
    expect((await result)[0].name).toBe('Jane Doe');
  });

  it('encodes spaces in names', async () => {
    const result = api.getCareer('David Chen');
    http.expectOne('/AstronautDuty/David%20Chen').flush({ person: person({}), astronautDuties: [] });
    expect((await result).astronautDuties).toEqual([]);
  });

  it('sends a new person as an object', async () => {
    const result = api.addPerson('Tom Reed');
    const request = http.expectOne({ method: 'POST', url: '/Person' });
    expect(request.request.body).toEqual({ name: 'Tom Reed' });
    request.flush({ person: person({ name: 'Tom Reed' }) });
    expect((await result).name).toBe('Tom Reed');
  });

  it('renames a person at their current name', async () => {
    const result = api.renamePerson('Tom Reed', 'Thomas Reed');
    const request = http.expectOne({ method: 'PUT', url: '/Person/Tom%20Reed' });
    expect(request.request.body).toEqual({ name: 'Thomas Reed' });
    request.flush({ person: person({ name: 'Thomas Reed' }) });
    expect((await result).name).toBe('Thomas Reed');
  });

  it('sends a new duty', async () => {
    const duty = { name: 'Tom Reed', rank: 'CPT', dutyTitle: 'Pilot', dutyStartDate: '2024-01-15' };
    const result = api.addDuty(duty);
    const request = http.expectOne({ method: 'POST', url: '/AstronautDuty' });
    expect(request.request.body).toEqual(duty);
    request.flush({ id: 11 });
    expect(await result).toBe(11);
  });
});

describe('errorMessage', () => {
  it('shows the message from the API', () => {
    const error = new HttpErrorResponse({ status: 409, error: { message: "'Tom Reed' already exists." } });
    expect(errorMessage(error)).toBe("'Tom Reed' already exists.");
  });

  it('explains when the API is not running', () => {
    expect(errorMessage(new HttpErrorResponse({ status: 0 }))).toContain('not responding');
  });
});

describe('dates', () => {
  it('does not move a day because of the time zone', () => {
    expect(formatDay('2025-06-01T00:00:00')).toBe('Jun 1, 2025');
  });

  it('counts back across a leap day', () => {
    expect(addDays('2024-03-01', -1)).toBe('2024-02-29');
  });
});

describe('statusOf', () => {
  it('tells active, retired and unassigned people apart', () => {
    expect(statusOf(person({}))).toBe('none');
    expect(statusOf(person({ careerStartDate: '2020-01-01', currentDutyTitle: 'Pilot' }))).toBe('active');
    expect(statusOf(person({ careerStartDate: '2020-01-01', currentDutyTitle: 'RETIRED' }))).toBe('retired');
  });
});

describe('TimeAxis', () => {
  const axis = new TimeAxis(['2008-02-01', '2022-12-31'], '2026-12-25');

  it('draws an open duty up to today', () => {
    const span = axis.span('2020-01-01', null);
    expect(span.left + span.width).toBeCloseTo(axis.todayLeft);
  });

  it('puts the next duty directly after the previous one', () => {
    const first = axis.span('2020-01-01', '2022-12-31');
    expect(first.left + first.width).toBeCloseTo(axis.span('2023-01-01', null).left);
  });
});
