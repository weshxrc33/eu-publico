// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIMysteryShopAwardItemController : UIBaseController // TypeDefIndex: 18066
{

	// Fields
	private const string BUY_BUTTON_SPRITE = "UI_MysteryShop_bt04";
	private const string BUY_BUTTON_SPRITE_DISABLED = "UI_MysteryShop_bt05";
	private const string LOC_KEY_OWNED = "T_52_Y_RELAYMART_STORETIP";
	private UIMysteryShopAwardItemView m_View; // 0xB0
	private UIModelMysteryShop m_Model; // 0xB8
	private BaseItemInfo m_BaseItemInfo; // 0xC0
	private MysteryPoolStoreItemNew m_Data; // 0xC8
	private ResourceID m_CurBgVFXResID; // 0xD0
	private Action<MysteryPoolStoreItemNew> m_OnSelect; // 0xD8
	private Action<MysteryPoolStoreItemNew> m_OnBuy; // 0xE0
	private Func<uint> m_SelectedStoreIdGetter; // 0xE8
	private UILabel m_OwnedLabel; // 0xF0

	// Methods

	// RVA: 0x260E108 Offset: 0x260E108 VA: 0x260E108
	public static ResourceID GetResourceID() { }

	// RVA: 0x260E1BC Offset: 0x260E1BC VA: 0x260E1BC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x260E58C Offset: 0x260E58C VA: 0x260E58C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x260E5F0 Offset: 0x260E5F0 VA: 0x260E5F0
	public void SetSelectCallback(Action<MysteryPoolStoreItemNew> callback) { }

	// RVA: 0x260E660 Offset: 0x260E660 VA: 0x260E660
	public void SetBuyCallback(Action<MysteryPoolStoreItemNew> callback) { }

	// RVA: 0x260E6D0 Offset: 0x260E6D0 VA: 0x260E6D0
	public void SetSelectedStoreIdGetter(Func<uint> getter) { }

	// RVA: 0x260E740 Offset: 0x260E740 VA: 0x260E740
	public uint GetStoreId() { }

	// RVA: 0x260E7B8 Offset: 0x260E7B8 VA: 0x260E7B8
	public void SetSelected(bool selected) { }

	// RVA: 0x260CA08 Offset: 0x260CA08 VA: 0x260CA08
	public void SetViewData(MysteryPoolStoreItemNew data) { }

	// RVA: 0x260F160 Offset: 0x260F160 VA: 0x260F160
	public void PlayDiscountVFX() { }

	// RVA: 0x260F0EC Offset: 0x260F0EC VA: 0x260F0EC
	private void ResetDiscountVFX() { }

	// RVA: 0x260F25C Offset: 0x260F25C VA: 0x260F25C
	private void RefreshBgVFX() { }

	// RVA: 0x260E87C Offset: 0x260E87C VA: 0x260E87C
	private void RefreshItem() { }

	// RVA: 0x260F480 Offset: 0x260F480 VA: 0x260F480
	private void SetQualityBG() { }

	// RVA: 0x260F708 Offset: 0x260F708 VA: 0x260F708
	private void SetIPTag() { }

	// RVA: 0x260E99C Offset: 0x260E99C VA: 0x260E99C
	private void RefreshPrice() { }

	// RVA: 0x260EAFC Offset: 0x260EAFC VA: 0x260EAFC
	private void RefreshState() { }

	// RVA: 0x260EFDC Offset: 0x260EFDC VA: 0x260EFDC
	private void RefreshSelected() { }

	// RVA: 0x260EDA0 Offset: 0x260EDA0 VA: 0x260EDA0
	private void RefreshPreview() { }

	// RVA: 0x260F878 Offset: 0x260F878 VA: 0x260F878
	private void OnItemClick() { }

	// RVA: 0x260F8FC Offset: 0x260F8FC VA: 0x260F8FC
	private void OnBuyBtnClick() { }

	// RVA: 0x260F99C Offset: 0x260F99C VA: 0x260F99C
	private void OnSoldOutBtnClick() { }

	// RVA: 0x260F9F8 Offset: 0x260F9F8 VA: 0x260F9F8
	public void .ctor() { }

	// RVA: 0x260FAD4 Offset: 0x260FAD4 VA: 0x260FAD4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x260FADC Offset: 0x260FADC VA: 0x260FADC
	public void <>iFixBaseProxy_OnUIDestory() { }
}
