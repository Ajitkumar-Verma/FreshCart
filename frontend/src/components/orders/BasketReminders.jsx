import { useState } from "react";
import { basketReminderApi } from "../../apis/basketReminderApi";
import { Button } from "../ui/Button";
import { Modal } from "../ui/Modal";
import { FormField, Select, TextInput } from "../ui/FormField";
import { dateOnly, localDate } from "../../utils/format";
import { routes } from "../../constants/routes";

export function BasketReminders({ lists, onChanged, onNavigate }) {
  const [open, setOpen] = useState(false),
    [listId, setListId] = useState(""),
    [date, setDate] = useState(""),
    [repeat, setRepeat] = useState("");
  const [busy, setBusy] = useState(false),
    [error, setError] = useState("");
  const due = lists.filter(
    (list) => list.reminderOn && list.reminderOn <= localDate(0),
  );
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
    <section>
      <div className="workflow-actions">
        <Button
          variant="secondary"
          disabled={!lists.length}
          onClick={() => {
            choose(lists[0]?.id);
            setOpen(true);
          }}
        >
          Shopping reminders
        </Button>
      </div>
      {due.map((list) => (
        <article className="card" key={list.id}>
          <strong>Shopping reminder: {list.name}</strong>
          <p>
            Due {dateOnly(list.reminderOn)}. Review current prices and
            availability before buying.
          </p>
          <div className="workflow-actions">
            <Button
              onClick={() => onNavigate(routes.wishlistDetailPrefix + list.id)}
            >
              Open saved basket
            </Button>
            <Button
              variant="secondary"
              disabled={busy}
              onClick={() =>
                act(() => basketReminderApi.complete(list.id, list.reminderOn))
              }
            >
              Done for now
            </Button>
          </div>
        </article>
      ))}
      {error && (
        <p className="field__error" role="alert">
          {error}
        </p>
      )}
      {open && (
        <Modal
          title="Saved-basket reminder"
          onClose={() => {
            if (!busy) setOpen(false);
          }}
        >
          <form
            className="form-card"
            onSubmit={(event) => {
              event.preventDefault();
              act(() =>
                basketReminderApi.set(listId, {
                  reminderOn: date,
                  repeatDays: repeat ? Number(repeat) : null,
                }),
              );
            }}
          >
            <FormField label="Saved basket">
              <Select
                required
                value={listId}
                disabled={busy}
                onChange={(event) => choose(event.target.value)}
                options={lists.map((list) => ({
                  value: list.id,
                  label: list.name,
                }))}
              />
            </FormField>
            <FormField label="Reminder date">
              <TextInput
                required
                disabled={busy}
                type="date"
                value={date}
                onChange={(event) => setDate(event.target.value)}
              />
            </FormField>
            <FormField
              label="Repeat after acknowledgement (days)"
              hint="Leave blank for a one-time reminder. A repeat interval can be 1–365 days."
            >
              <TextInput
                disabled={busy}
                type="number"
                min="1"
                max="365"
                value={repeat}
                onChange={(event) => setRepeat(event.target.value)}
              />
            </FormField>
            <p>
              Reminders appear in Saved items when you visit. They do not send
              emails or place orders.
            </p>
            <div className="workflow-actions">
              <Button disabled={busy || !listId}>Save reminder</Button>
              <Button
                variant="secondary"
                disabled={busy || !listId}
                onClick={() =>
                  act(() =>
                    basketReminderApi.set(listId, {
                      reminderOn: null,
                      repeatDays: null,
                    }),
                  )
                }
              >
                Turn off reminder
              </Button>
            </div>
          </form>
        </Modal>
      )}
    </section>
  );
}
