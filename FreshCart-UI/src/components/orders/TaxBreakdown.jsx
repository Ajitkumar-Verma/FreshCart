import { translate } from "../../translations";
import { money } from "../../utils/format";

export function TaxBreakdown({ tax, currency = "INR" }) {
  if (!tax) return <p className="muted">{translate("acct.tax.unavailable")}</p>;
  return (
    <div className="gst-breakdown">
      <h3>{translate("acct.tax.title")}</h3>
      <dl className="amount-breakdown">
        <div><dt>{translate("acct.tax.before")}</dt><dd>{money(tax.taxableAmount, currency)}</dd></div>
        <div><dt>CGST</dt><dd>{money(tax.cgstAmount, currency)}</dd></div>
        <div><dt>SGST</dt><dd>{money(tax.sgstAmount, currency)}</dd></div>
        {tax.utgstAmount > 0 && (
          <div><dt>UTGST</dt><dd>{money(tax.utgstAmount, currency)}</dd></div>
        )}
        <div><dt>IGST</dt><dd>{money(tax.igstAmount, currency)}</dd></div>
        <div><dt>{translate("acct.tax.total")}</dt><dd>{money(tax.taxAmount, currency)}</dd></div>
      </dl>
      <small>{translate("acct.tax.included")}</small>
      {!tax.isConfigured && (
        <p className="field__error" role="status">{translate("acct.tax.missing")}</p>
      )}
    </div>
  );
}

export function TaxShipmentDetails({ tax, currency }) {
  if (!tax) return null;
  const notConfigured = translate("acct.tax.notConfigured");
  return (
    <div className="gst-shipment">
      <p>
        <strong>{translate("acct.tax.gstin")}:</strong> {tax.gstin || notConfigured}
        <br />
        <strong>{translate("acct.tax.sellerState")}:</strong>{" "}
        {tax.sellerStateName ? `${tax.sellerStateName} (${tax.sellerStateCode})` : tax.sellerStateCode || notConfigured} ·{" "}
        <strong>{translate("acct.tax.supply")}:</strong>{" "}
        {tax.supplyStateName ? `${tax.supplyStateName} (${tax.supplyStateCode})` : tax.supplyStateCode || notConfigured}
      </p>
      <div className="table-scroll">
        <table className="invoice-table">
          <caption>{translate("acct.tax.byItem")}</caption>
          <thead>
            <tr>
              <th>{translate("acct.tax.itemHsn")}</th>
              <th>{translate("acct.tax.rate")}</th>
              <th>{translate("acct.tax.taxable")}</th>
              <th>CGST</th>
              <th>SGST / UTGST</th>
              <th>IGST</th>
              <th>{translate("acct.tax.includedGst")}</th>
            </tr>
          </thead>
          <tbody>
            {[...(tax.items || []), ...(tax.delivery?.grossAmount > 0 ? [tax.delivery] : [])].map((line, index) => (
              <tr key={line.productVariantId || `delivery-${index}`}>
                <td>
                  {line.productName}
                  <small>
                    {line.hsnCode || translate("acct.tax.noCode")}
                    {!line.isConfigured && " · " + translate("acct.tax.lineNotConfigured")}
                  </small>
                </td>
                <td>{line.isConfigured ? `${line.gstRate}%` : "—"}</td>
                <td>{money(line.taxableAmount, currency)}</td>
                <td>{money(line.cgstAmount, currency)}</td>
                <td>{money(Number(line.sgstAmount) + Number(line.utgstAmount), currency)}</td>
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
