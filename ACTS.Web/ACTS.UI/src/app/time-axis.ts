import { addDays, toTime } from './dates';

export interface Span {
  left: number;
  width: number;
}

// Places dates on one shared scale, so every career can be compared.
export class TimeAxis {
  private readonly start: number;
  private readonly end: number;
  readonly ticks: { year: number; left: number }[];

  constructor(dates: string[], private readonly todayDay: string) {
    const times = [...dates, todayDay].map(toTime);
    const firstYear = new Date(Math.min(...times)).getUTCFullYear();
    this.start = Date.UTC(firstYear, 0, 1);

    const last = Math.max(...times);
    this.end = last + Math.max((last - this.start) * 0.03, 30 * 86_400_000);

    const lastYear = new Date(this.end).getUTCFullYear();
    const years = lastYear - firstYear + 1;
    const step = [1, 2, 5, 10, 20].find((s) => years / s <= 8) ?? 25;
    this.ticks = [];
    for (let year = Math.ceil(firstYear / step) * step; year <= lastYear; year += step) {
      const left = this.position(Date.UTC(year, 0, 1));
      if (Math.abs(this.todayLeft - left) > 8) this.ticks.push({ year, left }); // room for "Today"
    }
  }

  get todayLeft(): number {
    return this.position(toTime(this.todayDay));
  }

  // A null end means "still going", so the bar runs to today.
  span(from: string, to: string | null): Span {
    const left = this.position(toTime(from));
    const endDay = to ? addDays(to, 1) : this.todayDay;
    const right = this.position(toTime(endDay));
    return { left, width: Math.max(right - left, 0.6) };
  }

  private position(time: number): number {
    return ((time - this.start) / (this.end - this.start)) * 100;
  }
}
