import { money } from "../utils/format";

export function TaxBreakdown({ tax, currency = "INR" }) {
  if (!tax)
    return (
      <p className="muted">
        A GST breakdown is unavailable for this recorded purchase.
      </p>
    );
  return (
    <div className="gst-breakdown">
      <h3>GST included in the total</h3>
      <dl className="amount-breakdown">
        <div>
          <dt>Value before GST</dt>
          <dd>{money(tax.taxableAmount, currency)}</dd>
        </div>
        <div>
          <dt>CGST</dt>
          <dd>{money(tax.cgstAmount, currency)}</dd>
        </div>
        <div>
          <dt>SGST</dt>
          <dd>{money(tax.sgstAmount, currency)}</dd>
        </div>
        {tax.utgstAmount > 0 && (
          <div>
            <dt>UTGST</dt>
            <dd>{money(tax.utgstAmount, currency)}</dd>
          </div>
        )}
        <div>
          <dt>IGST</dt>
          <dd>{money(tax.igstAmount, currency)}</dd>
        </div>
        <div>
          <dt>Total included GST</dt>
          <dd>{money(tax.taxAmount, currency)}</dd>
        </div>
      </dl>
      <small>
        Already included in prices after discounts. GST is not added again.
      </small>
      {!tax.isConfigured && (
        <p className="field__error" role="status">
          GST settings are missing for some items or delivery fees. Those lines
          have no recorded GST breakdown.
        </p>
      )}
    </div>
  );
}

export function TaxShipmentDetails({ tax, currency }) {
  if (!tax) return null;
  return (
    <div className="gst-shipment">
      <p>
        <strong>Seller GSTIN:</strong> {tax.gstin || "Not configured"}
        <br />
        <strong>Seller state:</strong>{" "}
        {tax.sellerStateName
          ? `${tax.sellerStateName} (${tax.sellerStateCode})`
          : tax.sellerStateCode || "Not configured"}{" "}
        · <strong>Place of supply:</strong>{" "}
        {tax.supplyStateName
          ? `${tax.supplyStateName} (${tax.supplyStateCode})`
          : tax.supplyStateCode || "Not configured"}
      </p>
      <div className="table-scroll">
        <table className="invoice-table">
          <caption>Included GST by item, after discount</caption>
          <thead>
            <tr>
              <th>Item / HSN or SAC</th>
              <th>GST rate</th>
              <th>Taxable value</th>
              <th>CGST</th>
              <th>SGST / UTGST</th>
              <th>IGST</th>
              <th>Included GST</th>
            </tr>
          </thead>
          <tbody>
            {[
              ...(tax.items || []),
              ...(tax.delivery?.grossAmount > 0 ? [tax.delivery] : []),
            ].map((line, index) => (
              <tr key={line.productVariantId || `delivery-${index}`}>
                <td>
                  {line.productName}
                  <small>
                    {line.hsnCode || "No code recorded"}
                    {!line.isConfigured && " · GST not configured"}
                  </small>
                </td>
                <td>{line.isConfigured ? `${line.gstRate}%` : "—"}</td>
                <td>{money(line.taxableAmount, currency)}</td>
                <td>{money(line.cgstAmount, currency)}</td>
                <td>
                  {money(
                    Number(line.sgstAmount) + Number(line.utgstAmount),
                    currency,
                  )}
                </td>
                <td>{money(line.igstAmount, currency)}</td>
                <td>{money(line.taxAmount, currency)}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </div>
  );
}
