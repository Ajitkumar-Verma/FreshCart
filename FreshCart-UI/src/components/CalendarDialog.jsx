import { useMemo, useState } from "react";
import { formatLocale, translate } from "../translations";
import { Button } from "./Button";
import { DatePicker } from "./DatePicker";
import { Icon } from "./Icon";
import { Modal } from "./Modal";

const pad = (number) => String(number).padStart(2, "0");
const toIso = (year, month, day) => `${year}-${pad(month + 1)}-${pad(day)}`;
const YEARS_PER_PAGE = 12;

function parseDate(value) {
  const match = /^(\d{4})-(\d{2})-(\d{2})/.exec(value || "");
  return match ? { year: Number(match[1]), month: Number(match[2]) - 1, day: Number(match[3]) } : null;
}

function todayIso() {
  const now = new Date();
  return toIso(now.getFullYear(), now.getMonth(), now.getDate());
}

/** First weekday of the locale as 0 (Sunday) to 6 (Saturday); Sunday when the browser cannot say. */
function weekStart(locale) {
  try {
    const info = new Intl.Locale(locale);
    const first = (info.getWeekInfo ? info.getWeekInfo() : info.weekInfo)?.firstDay;
    return first ? first % 7 : 0;
  } catch {
    return 0;
  }
}

/**
 * A calendar in a centred dialog that works at every width: month grid with 44 px day buttons, month and
 * year views, Today and Clear. With includeTime it also asks for a time and commits on Done.
 * value, min and max are yyyy-MM-dd (a datetime-local value is cut to its date part).
 */
export function CalendarDialog({ value, min, max, includeTime = false, clearable = true, onPick, onClose }) {
  const locale = formatLocale();
  const current = parseDate(value);
  const minDate = (min || "").slice(0, 10);
  const maxDate = (max || "").slice(0, 10);
  const today = todayIso();
  const start = current || parseDate(maxDate && maxDate < today ? maxDate : minDate && minDate > today ? minDate : today);
  const [view, setView] = useState("days");
  const [cursor, setCursor] = useState({ year: start.year, month: start.month });
  const [draft, setDraft] = useState(current ? toIso(current.year, current.month, current.day) : "");
  const [time, setTime] = useState(includeTime && value && value.length >= 16 ? value.slice(11, 16) : "09:00");
  const [yearPage, setYearPage] = useState(Math.floor(start.year / YEARS_PER_PAGE));

  const number = useMemo(() => new Intl.NumberFormat(locale, { useGrouping: false }), [locale]);
  const monthName = useMemo(() => new Intl.DateTimeFormat(locale, { month: "long" }), [locale]);
  const monthShort = useMemo(() => new Intl.DateTimeFormat(locale, { month: "short" }), [locale]);
  const dayLong = useMemo(() => new Intl.DateTimeFormat(locale, { dateStyle: "full" }), [locale]);
  const first = weekStart(locale);
  const weekdays = useMemo(() => {
    const names = new Intl.DateTimeFormat(locale, { weekday: "short" });
    return Array.from({ length: 7 }, (_, index) => names.format(new Date(2023, 0, 1 + ((first + index) % 7))));
  }, [locale, first]);

  const outOfRange = (iso) => (minDate && iso < minDate) || (maxDate && iso > maxDate);
  const lead = (new Date(cursor.year, cursor.month, 1).getDay() - first + 7) % 7;
  const daysInMonth = new Date(cursor.year, cursor.month + 1, 0).getDate();
  const cells = [...Array(lead).fill(null), ...Array.from({ length: daysInMonth }, (_, index) => index + 1)];

  const commit = (iso) => onPick(includeTime ? `${iso}T${time || "00:00"}` : iso);
  const choose = (iso) => {
    if (includeTime) setDraft(iso);
    else commit(iso);
  };
  const shiftMonth = (step) => {
    const date = new Date(cursor.year, cursor.month + step, 1);
    setCursor({ year: date.getFullYear(), month: date.getMonth() });
  };
  const today_ = parseDate(today);

  const title = translate(includeTime ? "picker.selectDateTime" : "picker.selectDate");
  const footer = (
    <>
      {clearable && value && (
        <Button variant="ghost" onClick={() => onPick("")}>
          {translate("picker.clearShort")}
        </Button>
      )}
      <Button
        variant="secondary"
        disabled={Boolean(outOfRange(today))}
        onClick={() => {
          setCursor({ year: today_.year, month: today_.month });
          setView("days");
          choose(today);
        }}
      >
        {translate("picker.today")}
      </Button>
      {includeTime && (
        <Button disabled={!draft} onClick={() => commit(draft)}>
          {translate("common.done")}
        </Button>
      )}
    </>
  );

  return (
    <Modal title={title} size="sm" onClose={onClose} footer={footer}>
      <div className="calendar">
        <div className="calendar__bar">
          <button
            type="button"
            className="icon-button"
            aria-label={translate(view === "years" ? "picker.previousYears" : "picker.previousMonth")}
            onClick={() => (view === "years" ? setYearPage(yearPage - 1) : view === "months" ? setCursor({ ...cursor, year: cursor.year - 1 }) : shiftMonth(-1))}
          >
            <Icon name="chevronLeft" size={20} />
          </button>
          <button
            type="button"
            className="calendar__title"
            aria-label={translate("picker.chooseMonthYear")}
            aria-expanded={view !== "days"}
            onClick={() => {
              setYearPage(Math.floor(cursor.year / YEARS_PER_PAGE));
              setView(view === "days" ? "months" : "days");
            }}
          >
            {view === "years"
              ? `${number.format(yearPage * YEARS_PER_PAGE)} – ${number.format(yearPage * YEARS_PER_PAGE + YEARS_PER_PAGE - 1)}`
              : view === "months"
                ? number.format(cursor.year)
                : `${monthName.format(new Date(cursor.year, cursor.month, 1))} ${number.format(cursor.year)}`}
          </button>
          <button
            type="button"
            className="icon-button"
            aria-label={translate(view === "years" ? "picker.nextYears" : "picker.nextMonth")}
            onClick={() => (view === "years" ? setYearPage(yearPage + 1) : view === "months" ? setCursor({ ...cursor, year: cursor.year + 1 }) : shiftMonth(1))}
          >
            <Icon name="chevronRight" size={20} />
          </button>
        </div>

        {view === "days" && (
          <div className="calendar__grid" role="grid">
            {weekdays.map((name, index) => (
              <span key={index} className="calendar__weekday" aria-hidden="true">
                {name}
              </span>
            ))}
            {cells.map((day, index) => {
              if (!day) return <span key={"blank" + index} />;
              const iso = toIso(cursor.year, cursor.month, day);
              const selected = (includeTime ? draft : current && toIso(current.year, current.month, current.day)) === iso;
              return (
                <button
                  key={iso}
                  type="button"
                  className={"calendar__day" + (selected ? " is-selected" : "") + (iso === today ? " is-today" : "")}
                  disabled={Boolean(outOfRange(iso))}
                  aria-pressed={selected}
                  aria-label={dayLong.format(new Date(cursor.year, cursor.month, day))}
                  onClick={() => choose(iso)}
                >
                  {number.format(day)}
                </button>
              );
            })}
          </div>
        )}

        {view === "months" && (
          <div className="calendar__choices">
            {Array.from({ length: 12 }, (_, month) => (
              <button
                key={month}
                type="button"
                className={"calendar__choice" + (month === cursor.month ? " is-selected" : "")}
                onClick={() => {
                  setCursor({ ...cursor, month });
                  setView("days");
                }}
              >
                {monthShort.format(new Date(cursor.year, month, 1))}
              </button>
            ))}
            <button type="button" className="calendar__choice calendar__choice--wide" onClick={() => setView("years")}>
              {translate("picker.chooseYear")}
            </button>
          </div>
        )}

        {view === "years" && (
          <div className="calendar__choices">
            {Array.from({ length: YEARS_PER_PAGE }, (_, index) => {
              const year = yearPage * YEARS_PER_PAGE + index;
              return (
                <button
                  key={year}
                  type="button"
                  className={"calendar__choice" + (year === cursor.year ? " is-selected" : "")}
                  onClick={() => {
                    setCursor({ ...cursor, year });
                    setView("months");
                  }}
                >
                  {number.format(year)}
                </button>
              );
            })}
          </div>
        )}

        {includeTime && (
          <label className="calendar__time">
            <span>{translate("picker.time")}</span>
            <DatePicker type="time" icon="clock" clearable={false} value={time} onChange={(event) => setTime(event.target.value)} />
          </label>
        )}
      </div>
    </Modal>
  );
}
