/** Pure helpers that turn a stored order document into the rows the invoice page shows. Amounts come from the snapshot and are never recomputed. */

/** True when a seller GSTIN was recorded for at least one shop order, which makes the document a GST tax invoice. */
export function isTaxInvoice(document) {
  return (document?.shipments || []).some((shipment) => Boolean(shipment.tax?.gstin));
}

/** Finds the recorded tax line of an ordered item: same position and variant first, then the first unused line of that variant. */
function findTaxLine(tax, item, position, used) {
  if (!tax) return null;
  const items = tax.items || [];
  const byPosition = items[position];
  const match =
    byPosition && byPosition.productVariantId === item.productVariantId && !used.has(byPosition)
      ? byPosition
      : items.find((line) => line.productVariantId === item.productVariantId && !used.has(line));
  if (match) used.add(match);
  return match || null;
}

/** Builds one row: the amount before discount, the discount and the recorded GST split, when there is one. */
function buildRow(key, name, detail, quantity, rate, amount, line) {
  const discount = Number(line?.discountAmount || 0);
  const configured = Boolean(line?.isConfigured);
  return {
    key,
    name,
    detail,
    quantity,
    rate,
    amount: Number(amount),
    discount,
    taxable: configured ? Number(line.taxableAmount) : null,
    gstRate: configured ? Number(line.gstRate) : null,
    gst: configured ? Number(line.taxAmount) : null,
    total: Number(amount) - discount,
  };
}

/** Rows of a shop order: its items followed by the delivery charge. */
export function shipmentRows(shipment, deliveryLabel) {
  const tax = shipment.tax;
  const used = new Set();
  const rows = (shipment.items || []).map((item, index) => {
    const line = findTaxLine(tax, item, index, used);
    const detail = [item.unitName, line?.hsnCode && `HSN/SAC ${line.hsnCode}`].filter(Boolean).join(" · ");
    return buildRow(item.id || `item-${index}`, item.productName, detail, item.quantity, item.unitPrice, item.lineTotal, line);
  });
  if (Number(shipment.deliveryFee) > 0) {
    const line = tax?.delivery;
    rows.push(buildRow("delivery", deliveryLabel, line?.hsnCode ? `HSN/SAC ${line.hsnCode}` : "", null, null, shipment.deliveryFee, line));
  }
  return rows;
}

/** Which optional columns a shop order's table needs. */
export function shipmentColumns(shipment, rows) {
  return {
    tax: Boolean(shipment.tax),
    discount: Boolean(shipment.tax) && rows.some((row) => row.discount > 0),
  };
}

/** GST summary of a shop order: taxable value and tax per rate. Empty when no configured line recorded tax. */
export function gstSummary(shipment) {
  const tax = shipment.tax;
  if (!tax) return null;
  const lines = [...(tax.items || []), ...(tax.delivery ? [tax.delivery] : [])].filter((line) => line.isConfigured && Number(line.grossAmount) > 0);
  if (!lines.length) return null;
  const sum = (list, pick) => list.reduce((total, line) => total + Number(pick(line) || 0), 0);
  const row = (label, list) => ({
    label,
    taxable: sum(list, (line) => line.taxableAmount),
    cgst: sum(list, (line) => line.cgstAmount),
    sgst: sum(list, (line) => Number(line.sgstAmount || 0) + Number(line.utgstAmount || 0)),
    igst: sum(list, (line) => line.igstAmount),
    tax: sum(list, (line) => line.taxAmount),
  });
  const rates = [...new Set(lines.map((line) => Number(line.gstRate)))].sort((a, b) => a - b);
  return {
    rows: rates.map((rate) => ({ ...row(`${rate}%`, lines.filter((line) => Number(line.gstRate) === rate)), rate })),
    total: row("", lines),
    showCentral: lines.some((line) => Number(line.cgstAmount) + Number(line.sgstAmount) + Number(line.utgstAmount) > 0),
    showIgst: lines.some((line) => Number(line.igstAmount) > 0),
    complete: Boolean(tax.isConfigured),
  };
}

/** Splits the order discount into the part given by reward points and the coupon or promotion part. */
export function discountParts(document) {
  const totals = document.totals;
  const rewards = Number(totals.rewardsRedeemed || 0) > 0 ? Math.min(Number(totals.rewardsRedeemed), Number(totals.discountAmount)) : 0;
  return { rewards, coupon: Number(totals.discountAmount) - rewards };
}
