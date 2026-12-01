# FreshCart UI components

The frontend uses a small, accessible component layer under `src/components/ui`. Components are deliberately presentation-focused: pages own API calls and business decisions, while fields own labels, input styling, and consistent interaction states.

## Form controls

`FormField` wraps a label, hint, and validation message. Use it for all fields. `TextInput` handles text, email, number, password, and date input through native input props. `TextArea` is for plain multiline text. `RichTextEditor` is the current lightweight editor backed by a textarea; it can be replaced by a storage-backed editor without changing page contracts. `DateTimePicker` uses the browser date-time control.

`Select` is a single dropdown. `MultiSelect` exposes a controlled array of selected values. `Checkbox` is a single boolean choice. `RadioGroup` exposes one selected value. Keep values controlled from the page so validation and API payloads are explicit.

## Visual language

FreshCart uses a light sky-gray canvas (`#f5f9fb`), pale sky surfaces, deep teal actions, white cards, rounded corners, and soft borders. This keeps produce photography and prices prominent and maintains contrast on smaller screens. The layout collapses from four-column product cards to two columns on phones, with navigation and filters wrapping naturally.

