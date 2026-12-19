// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIMallPurchaseView : UIBaseView // TypeDefIndex: 30694
{

	// Fields
	public UILabel ItemNameLabel; // 0x88
	public UILabel limitedPurchaseLabel; // 0x90
	public UILabel purchaseDescLabel; // 0x98
	public Transform ItemContainer; // 0xA0
	public UIButton GoldPurchaseBtn; // 0xA8
	public UILabel GoldPrice; // 0xB0
	public UILabel GoldBefore; // 0xB8
	public GameObject GoldVoucherEffect; // 0xC0
	public UIButton GemsPurchaseBtn; // 0xC8
	public UILabel GemsPrice; // 0xD0
	public UILabel GemsBefore; // 0xD8
	public GameObject DiamondVoucherEffect; // 0xE0
	public UIButton ExchangeBtn; // 0xE8
	public UISprite ExchangeIcon; // 0xF0
	public UILabel ExchagneLabel; // 0xF8
	public UIButton ClanExchangeBtn; // 0x100
	public UISprite ClanExchangeIcon; // 0x108
	public UILabel ClanExchagneLabel; // 0x110
	public UILabel ClanDiamondLabel; // 0x118
	public GameObject GoldAndGems; // 0x120
	public UIButton DualCurrencyGoldPurchaseBtn; // 0x128
	public UIWidget DualCurrencyGoldPurchaseWidget; // 0x130
	public UILabel DualCurrencyGoldPrice; // 0x138
	public GameObject DualCurrencyGoldVoucherEffect; // 0x140
	public UILabel DualCurrencyGoldPriceBefore; // 0x148
	public UIButton DualCurrencyGemsPurchaseBtn; // 0x150
	public UILabel DualCurrencyGemsPrice; // 0x158
	public GameObject DualCurrencyDiamondVoucherEffect; // 0x160
	public UILabel DualCurrencyGemsPriceBefore; // 0x168
	public UIButton ForgeExchangeBtn; // 0x170
	public UISprite Material2Icon; // 0x178
	public UISprite Material1Icon; // 0x180
	public UILabel Material2Cnt; // 0x188
	public UILabel Material1Cnt; // 0x190
	public GameObject Add; // 0x198
	public UIVoucher Voucher; // 0x1A0
	public GameObject ModifyNumContainer; // 0x1A8
	public UIButton PlusBtn; // 0x1B0
	public UIInput CountInput; // 0x1B8
	public UILabel CountLabel; // 0x1C0
	public UIButton MinusBtn; // 0x1C8
	public UIButton MaxBtn; // 0x1D0
	public GameObject VoucherBound; // 0x1D8
	public GameObject GoldWithDiscount; // 0x1E0
	public GameObject GoldWithoutDiscount; // 0x1E8
	public UILabel GoldDiscountPrice; // 0x1F0
	public GameObject GemWithoutDiscount; // 0x1F8
	public UILabel GemsDiscountPrice; // 0x200
	public GameObject GemWithDiscount; // 0x208
	public UILabel DualCurrencyGoldDiscountPrice; // 0x210
	public GameObject DualCurrencyGoldWithoutDiscount; // 0x218
	public GameObject DualCurrencyGoldWithDiscount; // 0x220
	public GameObject DualCurrencyGemsWithDiscount; // 0x228
	public GameObject DualCurrencyGemsWithoutDiscount; // 0x230
	public UILabel DualCurrencyGemsDiscountPrice; // 0x238
	public UIButton TailorUnlockBtn; // 0x240
	public UISprite TailorUnlockIcon; // 0x248
	public UILabel TailorUnlockLabel; // 0x250
	public GameObject SpecialConfirm; // 0x258
	public UILabel SpecialConfirmGemsLabel; // 0x260
	public UILabel SpecialConfirmGoldLabel; // 0x268
	public GameObject SpecialConfirmGems; // 0x270
	public GameObject SpecialConfirmGold; // 0x278
	public UIButton SpecialConfirmGemsBtn; // 0x280
	public UIButton SpecialConfirmGoldBtn; // 0x288
	public GameObject MultItemNode; // 0x290
	public GameObject UnLockMixTokenContainer; // 0x298
	public UIGrid UnLockMixTokenContainerGrid; // 0x2A0
	public UISprite UnLockUniqueTokenIcon; // 0x2A8
	public UISprite UnLockUniversalTokenIcon; // 0x2B0
	public GameObject FakeVoucher; // 0x2B8
	public UILabel GemTipsLabel; // 0x2C0
	public GameObject DiscountContainer; // 0x2C8
	public UIButton GoToDiscountBtn; // 0x2D0
	public UILabel GoToDiscountLabel; // 0x2D8
	public UILabel LabelDiscount; // 0x2E0
	public UILabel LabelDiscountWithoutNum; // 0x2E8
	public GameObject GemsAndIAPBtn; // 0x2F0
	public UIButton DualIAPGemsPurchaseBtn; // 0x2F8
	public GameObject DualIAPGemsWithDiscount; // 0x300
	public UILabel DualIAPGemsDiscountPrice; // 0x308
	public UILabel DualIAPGemsPriceBefore; // 0x310
	public GameObject DualIAPGemsWithoutDiscount; // 0x318
	public UILabel DualIAPGemsPrice; // 0x320
	public UIButton DualIAPCurrencyPurchaseBtn; // 0x328
	public GameObject DualIAPCurrencyWithDiscount; // 0x330
	public GameObject DualIAPCurrencyWithoutDiscount; // 0x338
	public UILabel DualIAPCurrencyDiscountPrice; // 0x340
	public UILabel DualIAPCurrencyBefore; // 0x348
	public UILabel DualIAPCurrencyPrice; // 0x350
	public GameObject IAPBtn; // 0x358
	public UIButton IAPPurchaseBtn; // 0x360
	public GameObject IAPWithDiscount; // 0x368
	public UILabel IAPDiscountPrice; // 0x370
	public UILabel IAPBefore; // 0x378
	public GameObject IAPWithoutDiscount; // 0x380
	public UILabel IAPCurrencyPrice; // 0x388
	public GameObject ExchangeWithGemsGameObject; // 0x390
	public UIButton ExchangeWithGemsBtn; // 0x398
	public UISprite TokenIcon; // 0x3A0
	public UILabel TokenNumberLabel; // 0x3A8
	public UISprite DiamondIcon; // 0x3B0
	public UILabel DiamondNumberLabel; // 0x3B8
	public UICenterTargetHelper ExchangeDiamondBtnCenterHelper; // 0x3C0
	public UILabel DescLabel; // 0x3C8
	public GameObject SpecialConfirmUGCToken; // 0x3D0
	public UILabel SpecialConfirmUGCTokenLabel; // 0x3D8
	public UIButton SpecialConfirmUGCTokenBtn; // 0x3E0
	public GameObject MessageWindow; // 0x3E8
	public GameObject Empty; // 0x3F0
	public GameObject ConfirmEnableBg; // 0x3F8
	public GameObject ConfirmDisableBg; // 0x400
	public UILabel ConfirmLabel; // 0x408
	public UIButton PlusTenBtn; // 0x410
	public UIButton DiamondMixedBtn; // 0x418
	public UILabel PrimeDiamondLabel; // 0x420
	public UILabel DiamondLabel; // 0x428
	public UISprite Mixed3TokenIcon; // 0x430
	public UIButton DiamondMixed3Btn; // 0x438
	public UILabel Mixed3TokenNumberLabel; // 0x440
	public UILabel Mixed3PrimeDiamondLabel; // 0x448
	public UILabel Mixed3DiamondLabel; // 0x450
	public UICenterTargetHelper DiamondMixedBtnCenterHelper; // 0x458
	public UICenterTargetHelper DiamondMixed3BtnCenterHelper; // 0x460

	// Methods

	// RVA: 0x5306828 Offset: 0x5306828 VA: 0x5306828 Slot: 4
	protected override void OnInit(Transform holder) { }

	// RVA: 0x5308344 Offset: 0x5308344 VA: 0x5308344
	public void .ctor() { }

	// RVA: 0x530834C Offset: 0x530834C VA: 0x530834C
	public void <>iFixBaseProxy_OnInit(Transform P0) { }
}
