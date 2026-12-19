// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIDrawShopBuyBtnBaseViewSetting : MonoBehaviour // TypeDefIndex: 16495
{

	// Fields
	public bool SupportSingleBuyButton; // 0x20
	public bool SupportMultiBuyButton; // 0x21
	public bool SupportMixedBuy; // 0x22
	public bool SupportSingleBuyFree; // 0x23
	public bool SupportDiscountBuy; // 0x24
	public bool SupportCoupon; // 0x25
	public bool SupportLimitBuy; // 0x26
	public bool SupportChangeSkin; // 0x27
	[Header("Single Draw Button")]
	public UIButton SingleBuyBtn; // 0x28
	public UILabel SingleBuyLabel; // 0x30
	public UISprite SingleBuyBg; // 0x38
	public UINetworkTexture SingleBuyBgCDN; // 0x40
	public UILabel SingleBuyFree; // 0x48
	public UISprite SingleConsumeTypeIcon; // 0x50
	public UISprite SingleCurrencyIcon; // 0x58
	public UILabel SinglePriceLabel; // 0x60
	public GameObject SingleLimitContainer; // 0x68
	public UILabel SingleLimitPercentLabel; // 0x70
	public GameObject SingleDiscountContainer; // 0x78
	public UILabel SinglePercentLabel; // 0x80
	public UISprite SingleDiscountIcon; // 0x88
	public UILabel SingleOriginalPriceLabel; // 0x90
	public UISprite SingleOriginalPriceUnderline; // 0x98
	public UILabel SingleDiscountPriceLabel; // 0xA0
	public UILabel SingleDiscountFreeLabel; // 0xA8
	public GameObject SingleDiscountTag; // 0xB0
	public Animation SingleDiscountTagAnimation; // 0xB8
	public UISprite SingleDiscountTagBg; // 0xC0
	public UINetworkTexture SingleDiscountTagBgCDN; // 0xC8
	public UICountDownLabel FreeCountdownLabel; // 0xD0
	public Transform StandardLabelPos; // 0xD8
	public Transform SingleDefaultVFX; // 0xE0
	public Transform SingleConfigVFX; // 0xE8
	public UIButton MultiBuyBtn; // 0xF0
	public UILabel MultiBuyLabel; // 0xF8
	public UISprite MultiBuyBg; // 0x100
	public UINetworkTexture MultiBuyBgCDN; // 0x108
	public GameObject MultiNormalSingle; // 0x110
	public UILabel MultiPriceLabel; // 0x118
	public UISprite MultiConsumeTypeIcon; // 0x120
	public UISprite MultiCurrencyIcon; // 0x128
	public GameObject MultiNormalMixed; // 0x130
	public UISprite MultiNormalMixedConsumeTypeIcon; // 0x138
	public UILabel MultiNormalMixedConsumeLabel; // 0x140
	public UILabel MultiNormalMixedOriginalPricePlusLabel; // 0x148
	public UISprite MultiNormalMixedCurrencyIcon; // 0x150
	public UILabel MultiNormalMixedCurrencyLabel; // 0x158
	public GameObject MultiLimitContainer; // 0x160
	public UILabel MultiLimitPercentLabel; // 0x168
	public GameObject MultiDiscountContainer; // 0x170
	public UILabel MultiPercentLabel; // 0x178
	public GameObject MultiDiscountSingle; // 0x180
	public UISprite MultiDiscountIcon; // 0x188
	public UILabel MultiOriginalPriceLabel; // 0x190
	public UISprite MultiOriginalPriceUnderline; // 0x198
	public UILabel MultiDiscountPriceLabel; // 0x1A0
	public UILabel MultiDiscountFreeLabel; // 0x1A8
	public GameObject MultiDiscountMixed; // 0x1B0
	public UISprite MultiDiscountMixedConsumeTypeIcon; // 0x1B8
	public UILabel MultiDiscountMixedConsumeLabel; // 0x1C0
	public UISprite MultiDiscountMixedCurrencyIcon; // 0x1C8
	public UILabel MultiDiscountMixedOriginalCurrencyLabel; // 0x1D0
	public UILabel MultiDiscountMixedDiscountCurrencyLabel; // 0x1D8
	public UISprite MultiDiscountMixedOriginalPriceUnderline; // 0x1E0
	public UILabel MultiDiscountMixedOriginalPricePlusLabel; // 0x1E8
	public GameObject MultiDiscountTag; // 0x1F0
	public Animation MultiDiscountTagAnimation; // 0x1F8
	public UISprite MultiDiscountTagBg; // 0x200
	public UINetworkTexture MultiDiscountTagBgCDN; // 0x208
	public Transform MultiDefaultVFX; // 0x210
	public Transform MultiConfigVFX; // 0x218

	// Methods

	// RVA: 0x1DE832C Offset: 0x1DE832C VA: 0x1DE832C
	public void .ctor() { }
}
