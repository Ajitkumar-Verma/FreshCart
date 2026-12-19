import { useState } from "react";
import { translate } from "../../translations/index.js";
import { Icon } from "../Icon";
import { ProductImage } from "./ProductImage";

/** Large image with previous / next buttons and a thumbnail strip. */
export function ProductGallery({ images = [], product }) {
  const [selected, setSelected] = useState(0);
  const count = images.length;
  const index = Math.min(selected, Math.max(count - 1, 0));
  const current = images[index] || images[0];
  const go = (step) => setSelected((index + step + count) % count);

  return (
    <div className="detail-gallery">
      <div className="detail-gallery__stage">
        <ProductImage
          src={current?.imageUrl || product.imageUrl}
          name={current?.altText || product.name}
          className="detail-gallery__main"
        />
        {count > 1 && (
          <>
            <button type="button" className="detail-gallery__nav detail-gallery__nav--prev" aria-label={translate("store.gallery.previous")} onClick={() => go(-1)}>
              <Icon name="chevronLeft" size={20} />
            </button>
            <button type="button" className="detail-gallery__nav detail-gallery__nav--next" aria-label={translate("store.gallery.next")} onClick={() => go(1)}>
              <Icon name="chevronRight" size={20} />
            </button>
            <span className="detail-gallery__count" aria-live="polite">{index + 1} / {count}</span>
          </>
        )}
      </div>
      {count > 1 && (
        <div className="detail-gallery__thumbnails">
          {images.map((image, position) => (
            <button
              type="button"
              key={image.id}
              className={position === index ? "selected" : ""}
              onClick={() => setSelected(position)}
              aria-label={translate("store.gallery.view", { number: position + 1 })}
              aria-pressed={position === index}
            >
              <ProductImage src={image.imageUrl} name={image.altText || product.name} />
            </button>
          ))}
        </div>
      )}
    </div>
  );
}
