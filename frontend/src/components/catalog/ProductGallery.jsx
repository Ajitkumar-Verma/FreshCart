import { useState } from "react";
import { ProductImage } from "./ProductImage";
import { dateOnly } from "../../utils/format";

export function ProductGallery({ images, product }) {
  const [selected, setSelected] = useState(0);
  const current = images[selected] || images[0];
  const facts = [
    ["Origin", product.origin],
    ["Season", product.season],
    ["Grade or size", product.grade],
    ["Packed on", product.packedOn ? dateOnly(product.packedOn) : ""],
    ["Storage", product.storageInstructions],
    ["Certification (seller provided)", product.certificationName],
    ["Certification reference", product.certificationReference],
  ].filter(([, value]) => Boolean(value));

  return (
    <div className="detail-gallery">
      <div className="detail-gallery__thumbnails">
        {images.map((image, index) => (
          <button
            key={image.id}
            className={selected === index ? "selected" : ""}
            onClick={() => setSelected(index)}
            aria-label={"View product image " + (index + 1)}
            aria-pressed={selected === index}
          >
            <ProductImage
              src={image.imageUrl}
              name={image.altText || product.name}
            />
          </button>
        ))}
      </div>
      <ProductImage
        src={current?.imageUrl || product.imageUrl}
        name={current?.altText || product.name}
        className="detail-gallery__main"
      />
      {Boolean(facts.length) && (
        <section className="management-panel product-freshness">
          <h2>Product and sourcing details</h2>
          <dl>
            {facts.map(([label, value]) => (
              <div key={label}>
                <dt>{label}</dt>
                <dd>{value}</dd>
              </div>
            ))}
          </dl>
          <p className="muted">
            Sourcing and certification details are provided by the local shop.
            FreshCart does not independently verify certification claims.
          </p>
        </section>
      )}
    </div>
  );
}
