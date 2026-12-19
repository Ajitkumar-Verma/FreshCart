namespace FreshCart.Common.Constants;

/// <summary>Named validation bounds shared by request and application contracts.</summary>
public static class ValidationLimits
{
    // Auth validation
    public const int AuthCreateManagedUserDisplayNameMaximumLength = 160;
    public const int AuthCreateManagedUserEmailMaximumLength = 256;
    public const int AuthCreateManagedUserPhoneNumberMaximumLength = 30;
    public const int AuthCreateManagedUserRoleNameMaximumLength = 256;
    public const int AuthCreateSuperUserDisplayNameMaximumLength = 160;
    public const int AuthCreateSuperUserEmailMaximumLength = 256;
    public const int AuthForgotPasswordEmailMaximumLength = 256;
    public const int AuthLoginEmailMaximumLength = 256;
    public const int AuthRegisterDisplayNameMaximumLength = 160;
    public const int AuthRegisterEmailMaximumLength = 256;
    public const int AuthRegisterPhoneNumberMaximumLength = 30;
    public const int AuthResetPasswordEmailMaximumLength = 256;
    public const int AuthResetPasswordTokenMaximumLength = 4096;
    public const int AuthUpdateManagedUserDisplayNameMaximumLength = 160;
    public const int AuthUpdateManagedUserEmailMaximumLength = 256;
    public const int AuthUpdateManagedUserPhoneNumberMaximumLength = 30;
    public const int AuthUserProfileDisplayNameMaximumLength = 160;
    public const int AuthUserProfileEmailMaximumLength = 256;
    public const int AuthUserProfilePhoneNumberMaximumLength = 30;
    public const int AuthVerifyEmailEmailMaximumLength = 256;
    public const int AuthVerifyEmailTokenMaximumLength = 8000;

    // Audit validation
    public const int AuditLogFilterMaximumLength = 120;

    // Catalog validation
    public const int CatalogCategoryNameMaximumLength = 100;
    public const int CatalogCategorySlugMaximumLength = 120;
    public const int CatalogCategorySortOrderMinimum = 0;
    public const int CatalogProductCreateCertificationNameMaximumLength = 120;
    public const int CatalogProductCreateCertificationReferenceMaximumLength = 160;
    public const int CatalogProductCreateCurrencyCodeMaximumLength = 3;
    public const int CatalogProductCreateCurrencyCodeMinimumLength = 3;
    public const int CatalogProductCreateDescriptionMaximumLength = 2000;
    public const int CatalogProductCreateGradeMaximumLength = 80;
    public const int CatalogProductCreateNameMaximumLength = 180;
    public const int CatalogProductCreateOriginMaximumLength = 120;
    public const int CatalogProductCreateSeasonMaximumLength = 80;
    public const int CatalogProductCreateSKUMaximumLength = 80;
    public const int CatalogProductCreateStorageInstructionsMaximumLength = 500;
    public const int CatalogProductCreateUnitNameMaximumLength = 40;
    public const string CatalogProductCreateUnitPriceMaximum = "9999999";
    public const string CatalogProductCreateUnitPriceMinimum = "0";
    public const string CatalogProductCreateUnitQuantityMaximum = "9999999";
    public const string CatalogProductCreateUnitQuantityMinimum = "0.001";
    public const int CatalogProductImageAltTextMaximumLength = 250;
    public const int CatalogProductImageImageUrlMaximumLength = 2048;
    public const int CatalogProductImageSortOrderMinimum = 0;
    public const string CatalogProductPageMaximumPriceMaximum = "99999999.99";
    public const string CatalogProductPageMaximumPriceMinimum = "0";
    public const string CatalogProductPageMinimumPriceMaximum = "99999999.99";
    public const string CatalogProductPageMinimumPriceMinimum = "0";
    public const int CatalogProductPagePageMinimum = 1;
    public const int CatalogProductPagePageSizeMinimum = 1;
    public const int CatalogProductUpdateCertificationNameMaximumLength = 120;
    public const int CatalogProductUpdateCertificationReferenceMaximumLength = 160;
    public const int CatalogProductUpdateDescriptionMaximumLength = 2000;
    public const int CatalogProductUpdateGradeMaximumLength = 80;
    public const int CatalogProductUpdateNameMaximumLength = 180;
    public const int CatalogProductUpdateOriginMaximumLength = 120;
    public const int CatalogProductUpdateSeasonMaximumLength = 80;
    public const int CatalogProductUpdateStorageInstructionsMaximumLength = 500;
    public const int CatalogProductVariantCurrencyCodeMaximumLength = 3;
    public const int CatalogProductVariantCurrencyCodeMinimumLength = 3;
    public const int CatalogProductVariantSKUMaximumLength = 80;
    public const int CatalogProductVariantUnitNameMaximumLength = 40;
    public const string CatalogProductVariantUnitPriceMaximum = "9999999";
    public const string CatalogProductVariantUnitPriceMinimum = "0";
    public const string CatalogProductVariantUnitQuantityMaximum = "9999999";
    public const string CatalogProductVariantUnitQuantityMinimum = "0.001";

    // Contracts validation
    public const int ContractsPagePageMinimum = 1;
    public const int ContractsPagePageSizeMinimum = 1;

    // Inventory validation
    public const int InventoryInventoryAdjustmentNotesMaximumLength = 500;
    public const string InventoryInventoryAdjustmentQuantityMaximum = "999999999";
    public const string InventoryInventoryAdjustmentQuantityMinimum = "-999999999";
    public const int InventoryInventoryAdjustmentReasonMaximumLength = 40;
    public const string InventoryReorderLevelReorderLevelMaximum = "999999999";
    public const string InventoryReorderLevelReorderLevelMinimum = "0";

    // Marketplace validation
    public const int MarketplaceDeliverySlotCapacityMinimum = 1;
    public const string MarketplaceDeliveryZoneDeliveryFeeMaximum = "999999999";
    public const string MarketplaceDeliveryZoneDeliveryFeeMinimum = "0";
    public const string MarketplaceDeliveryZoneMinimumOrderMaximum = "999999999";
    public const string MarketplaceDeliveryZoneMinimumOrderMinimum = "0";
    public const int MarketplaceDeliveryZoneNameMaximumLength = 120;
    public const int MarketplaceDeliveryZonePostalCodeMaximumLength = 20;
    public const int MarketplaceShopBranchAddressLineMaximumLength = 250;
    public const int MarketplaceShopBranchCityMaximumLength = 100;
    public const string MarketplaceShopBranchLatitudeMaximum = "90";
    public const string MarketplaceShopBranchLatitudeMinimum = "-90";
    public const string MarketplaceShopBranchLongitudeMaximum = "180";
    public const string MarketplaceShopBranchLongitudeMinimum = "-180";
    public const int MarketplaceShopBranchNameMaximumLength = 120;
    public const int MarketplaceShopBranchPostalCodeMaximumLength = 20;
    public const int MarketplaceShopDescriptionMaximumLength = 1000;
    public const int MarketplaceShopMembershipRoleNameMaximumLength = 40;
    public const int MarketplaceShopNameMaximumLength = 160;
    public const int MarketplaceShopSlugMaximumLength = 180;

    // Orders validation
    public const int OrdersCashPaymentConfirmationReceiptReferenceMaximumLength = 200;
    public const int OrdersCheckoutCouponCodeMaximumLength = 40;
    public const int OrdersCheckoutItemSubstitutionPreferencePreferenceMaximum = 2;
    public const int OrdersCheckoutItemSubstitutionPreferencePreferenceMinimum = 0;
    public const int OrdersCheckoutRewardPointsMaximum = 1000000000;
    public const int OrdersCheckoutRewardPointsMinimum = 0;
    public const int OrdersDirectCheckoutCouponCodeMaximumLength = 40;
    public const int OrdersDirectCheckoutRewardPointsMaximum = 1000000000;
    public const int OrdersDirectCheckoutRewardPointsMinimum = 0;
    public const int OrdersOrderPagePageMinimum = 1;
    public const int OrdersOrderPagePageSizeMinimum = 1;
    public const int OrdersOrderPageStatusMaximum = 6;
    public const int OrdersOrderPageStatusMinimum = 0;
    public const int OrdersOrderEmailPageStatusMaximum = 3;
    public const int OrdersOrderEmailPageStatusMinimum = 0;
    public const int OrdersReturnPageStatusMaximum = 4;
    public const int OrdersReturnPageStatusMinimum = 0;
    public const int OrdersOrderStatusCustomerNoteMaximumLength = 300;
    public const int OrdersOrderStatusNoteMaximumLength = 500;
    public const int OrdersRazorpayVerificationRazorpayOrderIdMaximumLength = 80;
    public const int OrdersRazorpayVerificationRazorpayPaymentIdMaximumLength = 80;
    public const int OrdersRazorpayVerificationRazorpaySignatureMaximumLength = 256;
    public const string OrdersRefundAmountMaximum = "999999999";
    public const string OrdersRefundAmountMinimum = "0.01";
    public const int OrdersRefundReasonMaximumLength = 500;
    public const int OrdersRefundSettlementGatewayReferenceMaximumLength = 200;
    public const string OrdersReturnCreateQuantityMaximum = "9999999";
    public const string OrdersReturnCreateQuantityMinimum = "0.001";
    public const int OrdersReturnCreateReasonMaximumLength = 500;
    public const int OrdersReturnPolicyInstructionsMaximumLength = 1000;
    public const int OrdersReturnPolicyRulesMaximumLength = 1000;
    public const int OrdersReturnPolicyWindowDaysMaximum = 365;
    public const int OrdersReturnPolicyWindowDaysMinimum = 0;
    public const int OrdersReturnUpdateNoteMaximumLength = 500;
    public const string OrdersRevisionBalanceAmountMaximum = "9999999999.99";
    public const string OrdersRevisionBalanceAmountMinimum = "0.01";
    public const int OrdersRevisionBalanceReceiptReferenceMaximumLength = 200;
    public const int OrdersShipmentTrackingCarrierNameMaximumLength = 120;
    public const int OrdersShipmentTrackingDeliveryConfirmationMaximumLength = 250;
    public const int OrdersShipmentTrackingDeliveryExceptionMaximumLength = 1000;
    public const int OrdersShipmentTrackingRequestCarrierNameMaximumLength = 120;
    public const int OrdersShipmentTrackingRequestDeliveryConfirmationMaximumLength = 250;
    public const int OrdersShipmentTrackingRequestDeliveryExceptionMaximumLength = 1000;
    public const int OrdersShipmentTrackingRequestTrackingReferenceMaximumLength = 160;
    public const int OrdersShipmentTrackingRequestTrackingUrlMaximumLength = 1500;
    public const int OrdersShipmentTrackingTrackingReferenceMaximumLength = 160;
    public const int OrdersShipmentTrackingTrackingUrlMaximumLength = 1500;
    public const string OrdersSubstitutionProposalQuantityMaximum = "9999999";
    public const string OrdersSubstitutionProposalQuantityMinimum = "0.001";
    public const int OrdersSubstitutionProposalReasonMaximumLength = 500;

    // Reviews validation
    public const int ReviewsProductReviewCommentMaximumLength = 1000;
    public const int ReviewsProductReviewRatingMaximum = 5;
    public const int ReviewsProductReviewRatingMinimum = 1;

    // Shopping validation
    public const int ShoppingAddressAddressLineMaximumLength = 300;
    public const int ShoppingAddressCityMaximumLength = 100;
    public const int ShoppingAddressDeliveryInstructionsMaximumLength = 500;
    public const int ShoppingAddressLabelMaximumLength = 60;
    public const int ShoppingAddressPhoneMaximumLength = 30;
    public const int ShoppingAddressPostalCodeMaximumLength = 20;
    public const int ShoppingAddressRecipientNameMaximumLength = 160;
    public const int ShoppingCouponCodeMaximumLength = 40;
    public const int ShoppingCouponDiscountTypeMaximum = 1;
    public const int ShoppingCouponDiscountTypeMinimum = 0;
    public const string ShoppingCouponDiscountValueMaximum = "999999999";
    public const string ShoppingCouponDiscountValueMinimum = "0.01";
    public const string ShoppingCouponMinimumOrderMaximum = "999999999";
    public const string ShoppingCouponMinimumOrderMinimum = "0";
    public const int ShoppingCouponUsageLimitMinimum = 1;
    public const string ShoppingProductAlertTargetPriceMaximum = "99999999.99";
    public const string ShoppingProductAlertTargetPriceMinimum = "0";
    public const int ShoppingWishlistNameMaximumLength = 100;
    public const int ShoppingWishlistReminderRepeatDaysMaximum = 365;
    public const int ShoppingWishlistReminderRepeatDaysMinimum = 1;

    // File upload validation
    public const int FilesFileNameMaximumLength = 255;
    public const int FilesContentTypeMaximumLength = 100;
    public const int FilesContentBase64MaximumLength = FileTransferPolicy.MaximumBase64Length;

    // Support validation
    public const int SupportQualityResolutionNoteMaximumLength = 1000;
    public const int SupportQualityResolutionNoteMinimumLength = 5;
    public const int SupportQualityResolutionResolutionMaximum = 3;
    public const int SupportQualityResolutionResolutionMinimum = 1;
    public const string SupportSupportCreateAffectedQuantityMaximum = "9999999";
    public const string SupportSupportCreateAffectedQuantityMinimum = "0.001";
    public const int SupportSupportCreateIssueTypeMaximum = 4;
    public const int SupportSupportCreateIssueTypeMinimum = 1;
    public const int SupportSupportCreateMessageMaximumLength = 2000;
    public const int SupportSupportCreateMessageMinimumLength = 5;
    public const int SupportSupportCreateSubjectMaximumLength = 200;
    public const int SupportSupportCreateSubjectMinimumLength = 3;
    public const int SupportSupportMessageBodyMaximumLength = 2000;
    public const int SupportSupportMessageBodyMinimumLength = 1;
    public const int SupportSupportStatusStatusMaximum = 1;
    public const int SupportSupportStatusStatusMinimum = 0;

    // Tax validation
    public const string TaxBranchTaxDeliveryGstRateMaximum = "100";
    public const string TaxBranchTaxDeliveryGstRateMinimum = "0";
    public const string TaxBranchTaxRequestDeliveryGstRateMaximum = "100";
    public const string TaxBranchTaxRequestDeliveryGstRateMinimum = "0";
    public const string TaxBranchTaxSettingsDeliveryGstRateMaximum = "100";
    public const string TaxBranchTaxSettingsDeliveryGstRateMinimum = "0";
    public const string TaxProductTaxGstRateMaximum = "100";
    public const string TaxProductTaxGstRateMinimum = "0";
    public const string TaxProductTaxRequestGstRateMaximum = "100";
    public const string TaxProductTaxRequestGstRateMinimum = "0";
    public const string TaxProductTaxSettingsGstRateMaximum = "100";
    public const string TaxProductTaxSettingsGstRateMinimum = "0";
}
