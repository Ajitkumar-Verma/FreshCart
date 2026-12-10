import { allApi } from "../../../apis/allApi";
import { Button } from "../../../components/ui/Button";
import { FormField, TextInput } from "../../../components/ui/FormField";
export function ProductImageUrlForm({
  action,
  alt,
  imageUrl,
  images,
  selectProduct,
  selected,
  setImageUrl,
}) {
  return (
    <form
      className="form-grid"
      onSubmit={async (e) => {
        e.preventDefault();
        await action.run(
          () =>
            allApi.images.create(selected.productId || selected.id, {
              imageUrl: imageUrl,
              altText: alt,
              sortOrder: images.length,
            }),
          "Image URL added.",
        );
        setImageUrl("");
        selectProduct(selected);
      }}
    >
      <FormField label="Or add an image URL">
        <TextInput
          required
          type="url"
          value={imageUrl}
          onChange={(e) => setImageUrl(e.target.value)}
        />
      </FormField>
      <Button type="submit">Add URL</Button>
    </form>
  );
}
