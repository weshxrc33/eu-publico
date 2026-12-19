// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIMysteryShopBigAwardItemController : UIBaseController // TypeDefIndex: 18067
{

	// Fields
	private const string BUY_BUTTON_SPRITE = "UI_MysteryShop_bt01";
	private const string BUY_BUTTON_SPRITE_DISABLED = "UI_MysteryShop_bt02";
	private const string LOC_KEY_OWNED = "T_52_Y_RELAYMART_STORETIP";
	private UIMysteryShopBigAwardItemView m_View; // 0xB0
	private UIModelMysteryShop m_Model; // 0xB8
	private MysteryPoolStoreItemNew m_Data; // 0xC0
	private Action<MysteryPoolStoreItemNew> m_OnBuy; // 0xC8
	private Action<MysteryPoolStoreItemNew> m_OnSelect; // 0xD0
	private UILabel m_OwnedLabel; // 0xD8

	// Methods

	// RVA: 0x260FAE4 Offset: 0x260FAE4 VA: 0x260FAE4
	public static ResourceID GetResourceID() { }

	// RVA: 0x260FB98 Offset: 0x260FB98 VA: 0x260FB98 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x260FF18 Offset: 0x260FF18 VA: 0x260FF18 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x260FFBC Offset: 0x260FFBC VA: 0x260FFBC
	public void SetBuyCallback(Action<MysteryPoolStoreItemNew> callback) { }

	// RVA: 0x261002C Offset: 0x261002C VA: 0x261002C
	public void SetSelectCallback(Action<MysteryPoolStoreItemNew> callback) { }

	// RVA: 0x261009C Offset: 0x261009C VA: 0x261009C
	public uint GetStoreId() { }

	// RVA: 0x2610114 Offset: 0x2610114 VA: 0x2610114
	public void SetSelected(bool selected) { }

	// RVA: 0x26101D8 Offset: 0x26101D8 VA: 0x26101D8
	public void SetViewData(MysteryPoolStoreItemNew data, MysteryShopBgSubType iconSubType) { }

	// RVA: 0x2610D28 Offset: 0x2610D28 VA: 0x2610D28
	public void PlayDiscountVFX() { }

	// RVA: 0x2610CB4 Offset: 0x2610CB4 VA: 0x2610CB4
	private void ResetDiscountVFX() { }

	// RVA: 0x2610E3C Offset: 0x2610E3C VA: 0x2610E3C
	private void RefreshBgVFX(uint quality) { }

	// RVA: 0x261029C Offset: 0x261029C VA: 0x261029C
	private void RefreshItem(MysteryShopBgSubType iconSubType) { }

	// RVA: 0x2610EEC Offset: 0x2610EEC VA: 0x2610EEC
	private MysteryShopBgSubType GetGrandPrizeBGSubType(uint quality) { }

	// RVA: 0x2610F78 Offset: 0x2610F78 VA: 0x2610F78
	private void SetIPTag(BaseItemInfo info) { }

	// RVA: 0x2610624 Offset: 0x2610624 VA: 0x2610624
	private void RefreshPrice() { }

	// RVA: 0x2610784 Offset: 0x2610784 VA: 0x2610784
	private void RefreshState() { }

	// RVA: 0x2610A28 Offset: 0x2610A28 VA: 0x2610A28
	private void RefreshPreview() { }

	// RVA: 0x26110F4 Offset: 0x26110F4 VA: 0x26110F4
	private void OnBuyBtnClick() { }

	// RVA: 0x2611194 Offset: 0x2611194 VA: 0x2611194
	private void OnSoldOutBtnClick() { }

	// RVA: 0x26111F0 Offset: 0x26111F0 VA: 0x26111F0
	private void OnItemBtnClick() { }

	// RVA: 0x2611274 Offset: 0x2611274 VA: 0x2611274
	public void .ctor() { }

	// RVA: 0x26112FC Offset: 0x26112FC VA: 0x26112FC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2611304 Offset: 0x2611304 VA: 0x2611304
	public void <>iFixBaseProxy_OnUIDestory() { }
}
