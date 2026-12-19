import { useState } from "react";
import { allApi } from "../api/allApi";
import { translate } from "../translations";
import { toast } from "../utils/toast";
import { saveFile } from "../utils/fileContent";

/** Download (authenticated JSON with Base64 PDF, saved with its own file name) and print actions of an invoice. */
export function useInvoiceActions(orderId, documentNumber) {
  const [downloading, setDownloading] = useState(false);
  const download = async () => {
    setDownloading(true);
    try {
      const file = await allApi.orders.invoicePdf(orderId);
      saveFile(file, `${documentNumber}.pdf`);
    } catch (exception) {
      if (!exception?.status) toast.error(translate("inv.downloadFailed"));
    } finally {
      setDownloading(false);
    }
  };
  const print = () => window.print();
  return { download, print, downloading };
}
