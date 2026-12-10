import { Button } from "../../../components/ui/Button";
import { FormField, TextInput } from "../../../components/ui/FormField";
import { initial } from ".././managementDefaults";
export function BranchEditorForm({
  branch,
  branchEdit,
  saveBranch,
  setBranch,
  setBranchEdit,
}) {
  return (
    <form className="form-grid" onSubmit={saveBranch}>
      <FormField label="Branch name">
        <TextInput
          required
          value={branch.name}
          onChange={(e) =>
            setBranch({
              ...branch,
              name: e.target.value,
            })
          }
        />
      </FormField>
      <FormField label="Address">
        <TextInput
          required
          value={branch.addressLine}
          onChange={(e) =>
            setBranch({
              ...branch,
              addressLine: e.target.value,
            })
          }
        />
      </FormField>
      <FormField label="City">
        <TextInput
          required
          value={branch.city}
          onChange={(e) =>
            setBranch({
              ...branch,
              city: e.target.value,
            })
          }
        />
      </FormField>
      <FormField label="Postal code">
        <TextInput
          required
          value={branch.postalCode}
          onChange={(e) =>
            setBranch({
              ...branch,
              postalCode: e.target.value,
            })
          }
        />
      </FormField>
      <FormField label="Latitude">
        <TextInput
          type="number"
          step="any"
          value={branch.latitude}
          onChange={(e) =>
            setBranch({
              ...branch,
              latitude: e.target.value,
            })
          }
        />
      </FormField>
      <FormField label="Longitude">
        <TextInput
          type="number"
          step="any"
          value={branch.longitude}
          onChange={(e) =>
            setBranch({
              ...branch,
              longitude: e.target.value,
            })
          }
        />
      </FormField>
      <div className="workflow-actions">
        <Button type="submit">
          {branchEdit ? "Save branch" : "Add branch"}
        </Button>
        {branchEdit && (
          <button
            type="button"
            className="text-button"
            onClick={() => {
              setBranchEdit("");
              setBranch(initial.branch);
            }}
          >
            Cancel
          </button>
        )}
      </div>
    </form>
  );
}
