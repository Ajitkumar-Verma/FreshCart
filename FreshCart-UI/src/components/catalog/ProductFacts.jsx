import { translate } from "../../translations/index.js";
import { dateOnly } from "../../utils/format";

/** Sourcing and freshness facts supplied by the shop. Renders nothing when there are none. */
export function ProductFacts({ product }) {
  const facts = [
    [translate("store.facts.origin"), product.origin],
    [translate("store.facts.season"), product.season],
    [translate("store.facts.grade"), product.grade],
    [translate("store.facts.packedOn"), product.packedOn ? dateOnly(product.packedOn) : ""],
    [translate("store.facts.storage"), product.storageInstructions],
    [translate("store.facts.certification"), product.certificationName],
    [translate("store.facts.reference"), product.certificationReference],
  ].filter(([, value]) => Boolean(value));
  if (!facts.length) return null;

  return (
    <section className="detail-card product-freshness">
      <h2>{translate("store.facts.title")}</h2>
      <dl>
        {facts.map(([label, value]) => (
          <div key={label}>
            <dt>{label}</dt>
            <dd>{value}</dd>
          </div>
        ))}
      </dl>
      <p className="muted">{translate("store.facts.disclaimer")}</p>
    </section>
  );
}
