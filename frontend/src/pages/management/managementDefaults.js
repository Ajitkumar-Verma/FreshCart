export const today = () => new Date().toISOString().slice(0, 10);
export const initial = {
  shop: {
    name: "",
    slug: "",
    description: ""
  },
  branch: {
    name: "",
    addressLine: "",
    city: "",
    postalCode: "",
    latitude: "",
    longitude: "",
    isActive: true
  },
  product: {
    shopId: "",
    categoryId: "",
    name: "",
    description: "",
    origin: "",
    season: "",
    grade: "",
    packedOn: "",
    storageInstructions: "",
    certificationName: "",
    certificationReference: "",
    sku: "",
    unitName: "kg",
    unitQuantity: 1,
    unitPrice: 0,
    currencyCode: "INR"
  },
  variant: {
    SKU: "",
    unitName: "kg",
    unitQuantity: 1,
    unitPrice: 0,
    currencyCode: "INR",
    isDefault: false,
    isActive: true
  },
  zone: {
    name: "",
    postalCode: "",
    deliveryFee: 0,
    minimumOrder: 0,
    isActive: true
  },
  slot: {
    startsAt: "09:00",
    endsAt: "10:00",
    capacity: 10,
    isActive: true
  }
};
