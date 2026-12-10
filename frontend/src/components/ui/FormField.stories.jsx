import { useState } from "react";
import {
  Checkbox,
  DateTimePicker,
  FormField,
  MultiSelect,
  RadioGroup,
  RichTextEditor,
  Select,
  TextArea,
  TextInput,
} from "./FormField";

export default { title: "Forms/Common fields", tags: ["autodocs"] };

export function TextAndTextArea() {
  return (
    <div style={{ width: 360, display: "grid", gap: 16 }}>
      <FormField label="Product name">
        <TextInput placeholder="e.g. Alphonso mangoes" />
      </FormField>
      <FormField label="Description">
        <TextArea placeholder="Tell customers about this product" />
      </FormField>
      <FormField label="Rich text description">
        <RichTextEditor value="" onChange={() => {}} />
      </FormField>
    </div>
  );
}

export function SelectionControls() {
  const [values, setValues] = useState([]);
  const [radio, setRadio] = useState("customer");
  return (
    <div style={{ width: 360, display: "grid", gap: 16 }}>
      <FormField label="Delivery date">
        <DateTimePicker />
      </FormField>
      <FormField label="Role">
        <Select
          options={[
            { value: "customer", label: "Customer" },
            { value: "owner", label: "Shop owner" },
          ]}
        />
      </FormField>
      <FormField label="Permissions">
        <MultiSelect
          value={values}
          onChange={setValues}
          options={[
            { value: "orders", label: "Orders" },
            { value: "inventory", label: "Inventory" },
          ]}
        />
      </FormField>
      <Checkbox label="Send me stock alerts" />
      <RadioGroup
        name="accountType"
        value={radio}
        onChange={setRadio}
        options={[
          { value: "customer", label: "Customer" },
          { value: "shop", label: "Shop account" },
        ]}
      />
    </div>
  );
}
