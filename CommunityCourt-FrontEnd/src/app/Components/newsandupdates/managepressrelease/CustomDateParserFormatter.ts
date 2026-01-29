import { Injectable } from "@angular/core";
import { NgbDateParserFormatter, NgbDateStruct } from "@ng-bootstrap/ng-bootstrap";

@Injectable()
export class CustomDateParserFormatter extends NgbDateParserFormatter {
  readonly DELIMITER = "/";

  parse(value: string): NgbDateStruct | null {
    if (!value) return null;
    const parts = value.split(this.DELIMITER);
    if (parts.length === 3) {
      return {
        day: +parts[0],
        month: +parts[1],
        year: +parts[2],
      };
    }
    return null;
  }

  format(date: NgbDateStruct | null): string {
    return date
      ? `${this.pad(date.day)}${this.DELIMITER}${this.pad(date.month)}${this.DELIMITER}${date.year}`
      : "";
  }

  private pad(n: number): string {
    return n < 10 ? `0${n}` : `${n}`;
  }
}
