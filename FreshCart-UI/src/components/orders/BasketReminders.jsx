import { useState } from "react";
import { basketReminderApi } from "../../api/basketReminderApi";
import { routes } from "../../config/routes";
import { translate } from "../../translations";
import { dateOnly, localDate } from "../../utils/format";
import { Alert } from "../Alert";
import { Button } from "../Button";
import { DatePicker, FormField, Select, TextInput } from "../FormField";
import { Icon } from "../Icon";
import { Modal } from "../Modal";
import { ModalFormActions } from "../ModalFormActions";
import { ValidatedForm } from "../ValidatedForm";

/** Due-reminder banners plus the modal where a saved basket's reminder date and repeat are set. */
export function BasketReminders({ lists, onChanged, onNavigate }) {
  const [open, setOpen] = useState(false),
    [listId, setListId] = useState(""),
    [date, setDate] = useState(""),
    [repeat, setRepeat] = useState("");
  const [busy, setBusy] = useState(false),
    [error, setError] = useState("");
  const due = lists.filter((list) => list.reminderOn && list.reminderOn <= localDate(0));
  const choose = (id) => {
    const list = lists.find((entry) => entry.id === id);
    setListId(id);
    setDate(list?.reminderOn || localDate(7));
    setRepeat(list?.repeatDays ? String(list.repeatDays) : "");
  };
  const act = async (operation) => {
    setBusy(true);
    setError("");
    try {
      await operation();
      await onChanged();
      setOpen(false);
    } catch (exception) {
      setError(exception.message);
    } finally {
      setBusy(false);
    }
  };
  return (
    <section className="acct-reminders">
      {due.map((list) => (
        <article className="card acct-reminder" key={list.id}>
          <span className="acct-panel__icon"><Icon name="bell" size={20} /></span>
          <div>
            <strong>{translate("acct.reminder.due", { name: list.name })}</strong>
            <p className="muted">{translate("acct.reminder.dueText", { date: dateOnly(list.reminderOn) })}</p>
          </div>
          <div className="workflow-actions">
            <Button onClick={() => onNavigate(routes.wishlistDetailPrefix + list.id)}>{translate("acct.reminder.open")}</Button>
            <Button variant="secondary" disabled={busy} onClick={() => act(() => basketReminderApi.complete(list.id, list.reminderOn))}>
              {translate("acct.reminder.done")}
            </Button>
          </div>
        </article>
      ))}
      {lists.length > 0 && (
        <div className="workflow-actions">
          <Button
            variant="secondary"
            icon="clock"
            onClick={() => {
              choose(lists[0]?.id);
              setOpen(true);
            }}
          >
            {translate("acct.reminder.manage")}
          </Button>
        </div>
      )}
      {error && !open && <Alert type="error">{error}</Alert>}
      {open && (
        <Modal title={translate("acct.reminder.title")} size="sm" busy={busy} onClose={() => setOpen(false)}>
          <ValidatedForm
            onSubmit={(event) => {
              event.preventDefault();
              act(() => basketReminderApi.set(listId, { reminderOn: date, repeatDays: repeat ? Number(repeat) : null }));
            }}
          >
            <fieldset className="dialog-fieldset" disabled={busy}>
              <FormField label={translate("acct.reminder.basket")}>
                <Select
                  name="listId"
                  required
                  value={listId}
                  onChange={(event) => choose(event.target.value)}
                  options={lists.map((list) => ({ value: list.id, label: list.name }))}
                />
              </FormField>
              <FormField label={translate("acct.reminder.date")}>
                <DatePicker name="reminderOn" required value={date} onChange={(event) => setDate(event.target.value)} />
              </FormField>
              <FormField label={translate("acct.reminder.repeat")} hint={translate("acct.reminder.repeatHint")}>
                <TextInput name="repeatDays" type="number" inputMode="numeric" min="1" max="365" value={repeat} onChange={(event) => setRepeat(event.target.value)} />
              </FormField>
              <p className="muted">{translate("acct.reminder.note")}</p>
            </fieldset>
            <ModalFormActions busy={busy} busyLabel={translate("acct.saving")} label={translate("acct.reminder.save")} error={error} disabled={!listId} onCancel={() => setOpen(false)} />
            <Button
              variant="ghost"
              className="danger-text"
              disabled={busy || !listId}
              onClick={() => act(() => basketReminderApi.set(listId, { reminderOn: null, repeatDays: null }))}
            >
              {translate("acct.reminder.off")}
            </Button>
          </ValidatedForm>
        </Modal>
      )}
    </section>
  );
}
