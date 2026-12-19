// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIShoppingMallItemBaseController : UIBaseController, UITable2.IUITable2Item // TypeDefIndex: 23478
{

	// Fields
	protected CSSharedItemData m_ItemData; // 0xB0
	protected UIModelShoppingMall m_ModelShoppingMall; // 0xB8
	private UIModelVeteran m_ModelVeteran; // 0xC0
	private int m_Index; // 0xC8
	private ShoppingMallScreenDesc m_ShoppingMallItemData; // 0xD0
	protected GameObject Loading; // 0xD8
	protected GameObject CDNBGGameObject; // 0xE0
	protected UINetworkTexture CDNBG; // 0xE8
	protected GameObject Tag; // 0xF0
	protected GameObject WellSell; // 0xF8
	protected UISprite WellSellSprite; // 0x100
	protected GameObject Limited; // 0x108
	protected UISprite LimitedSprite; // 0x110
	protected GameObject Discount; // 0x118
	protected UISprite DiscountSprite; // 0x120
	protected UILabel DiscountLabel; // 0x128
	protected GameObject Channel; // 0x130
	protected UISprite ChannelIcon; // 0x138
	protected GameObject RareDegree; // 0x140
	protected UISprite RareIcon; // 0x148
	protected GameObject OpenTime; // 0x150
	protected UILabel OpenTimeLabel; // 0x158
	protected UIButton ClickBtn; // 0x160
	protected GameObject New; // 0x168
	protected Animation ShoppingMallItemAnimator; // 0x170
	protected GameObject Remind; // 0x178
	protected GameObject VeteranDiscountGameObject; // 0x180
	protected UILabel VeteranDiscountLabel; // 0x188

	// Methods

	// RVA: 0x3FDEDF0 Offset: 0x3FDEDF0 VA: 0x3FDEDF0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3FDEFD8 Offset: 0x3FDEFD8 VA: 0x3FDEFD8
	private void OnBtnClick() { }

	// RVA: 0x3FDF37C Offset: 0x3FDF37C VA: 0x3FDF37C
	public void SetViewData(object data) { }

	// RVA: 0x3FDF5D8 Offset: 0x3FDF5D8 VA: 0x3FDF5D8
	private void ShowCDNBG(string URL) { }

	// RVA: 0x3FDF6DC Offset: 0x3FDF6DC VA: 0x3FDF6DC
	private void ShowTag(uint TagType, uint DiscountNumber) { }

	// RVA: 0x3FDF8E0 Offset: 0x3FDF8E0 VA: 0x3FDF8E0
	private void ShowChannelIcon(uint ChannelType) { }

	// RVA: 0x3FDFA30 Offset: 0x3FDFA30 VA: 0x3FDFA30
	private void ShowCDNTime(string beginTime, string endTime, bool IsShow) { }

	// RVA: 0x3FDFB88 Offset: 0x3FDFB88 VA: 0x3FDFB88
	private void ShowRareIcon(uint id, bool isShow = true) { }

	// RVA: 0x3FDFE58 Offset: 0x3FDFE58 VA: 0x3FDFE58
	private void ShowVeteranDiscount(uint sortid) { }

	// RVA: 0x3FDFFD4 Offset: 0x3FDFFD4 VA: 0x3FDFFD4
	private void PlayAnimation() { }

	// RVA: 0x3FE003C Offset: 0x3FE003C VA: 0x3FE003C Slot: 57
	public void SetPosition(Vector2 position) { }

	// RVA: 0x3FE00D4 Offset: 0x3FE00D4 VA: 0x3FE00D4 Slot: 56
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x3FE0168 Offset: 0x3FE0168 VA: 0x3FE0168 Slot: 58
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x3FE0200 Offset: 0x3FE0200 VA: 0x3FE0200
	public void .ctor() { }

	// RVA: 0x3FE0288 Offset: 0x3FE0288 VA: 0x3FE0288
	public void <>iFixBaseProxy_OnUIInit() { }
}
