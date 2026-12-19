import { useState } from "react";
import { assetUrl } from "../../utils/format";
import { translate } from "../../translations/index.js";
import { Icon } from "../Icon";

export function ProductImage({ src, name, className = "" }) {
  const [failed, setFailed] = useState(false);
  const url = assetUrl(src);
  return (
    <div className={"product-media " + className}>
      {url && !failed ? (
        <img
          src={url}
          alt={name || translate("store.product.image")}
          loading="lazy"
          onError={() => setFailed(true)}
        />
      ) : (
        <span className="product-media__placeholder">
          <Icon name="bag" size={48} />
          <small>{translate("store.product.image")}</small>
        </span>
      )}
    </div>
  );
}
