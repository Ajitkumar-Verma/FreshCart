import { Button } from "../../../components/ui/Button";
import { FormField, TextInput } from "../../../components/ui/FormField";
export function ProductUploadForm({
  alt,
  saveImage,
  setAlt,
  setUpload,
  upload,
}) {
  return (
    <form className="form-grid" onSubmit={saveImage}>
      <FormField label="Image file">
        <TextInput
          type="file"
          accept="image/png,image/jpeg,image/gif,image/webp"
          required
          onChange={(e) => setUpload(e.target.files?.[0])}
        />
      </FormField>
      <FormField label="Alt text">
        <TextInput value={alt} onChange={(e) => setAlt(e.target.value)} />
      </FormField>
      <Button type="submit" disabled={!upload}>
        Upload image
      </Button>
    </form>
  );
}
