// The API sends whole days, such as "2025-06-01T00:00:00". They are handled as
// UTC days here, so a time zone can never move a date to the day before.
const DAY = 86_400_000;

export function toTime(value: string): number {
  return Date.parse(value.slice(0, 10) + 'T00:00:00Z');
}

export function addDays(value: string, days: number): string {
  return new Date(toTime(value) + days * DAY).toISOString().slice(0, 10);
}

export function today(): string {
  const now = new Date();
  const month = String(now.getMonth() + 1).padStart(2, '0');
  const day = String(now.getDate()).padStart(2, '0');
  return `${now.getFullYear()}-${month}-${day}`;
}

const formatter = new Intl.DateTimeFormat('en-US', {
  year: 'numeric', month: 'short', day: 'numeric', timeZone: 'UTC',
});

export function formatDay(value: string): string {
  return formatter.format(toTime(value));
}
