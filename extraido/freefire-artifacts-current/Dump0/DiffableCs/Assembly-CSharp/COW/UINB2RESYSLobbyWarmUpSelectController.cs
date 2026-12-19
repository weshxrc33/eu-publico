// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UINB2RESYSLobbyWarmUpSelectController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 15085
{

	// Fields
	private const string SelectAnimInName = "UIFX_UINB2RESYS_LobbyWarmUp_SelectAnimIn";
	private const string SelectAnimSpecialName = "UIFX_UINB2RESYS_LobbyWarmUp_Select_Special";
	private UINB2RESYSLobbyWarmUpSelectView m_View; // 0xF0
	private UIModelNB2RESYS m_ModelNB2RESYS; // 0xF8
	private UIModelBigEvent m_ModelBigEvent; // 0x100
	private BaseItemInfo m_OldBundleItem; // 0x108
	private BaseItemInfo m_NewBundleItem; // 0x110
	private ENB2RESYSBundleChoice m_SelectingBundle; // 0x118
	private UINB2RESYSLobbyWarmUpSelectController.BundleSlot m_OldBundleSlot; // 0x120
	private UINB2RESYSLobbyWarmUpSelectController.BundleSlot m_NewBundleSlot; // 0x128
	private bool m_IsSelectRequestSent; // 0x130
	private bool m_IsInAnimPlaying; // 0x131
	private uint m_InAnimDelayCall; // 0x134
	private readonly HashSet<UINetworkTexture> m_LoadedTextures; // 0x138

	// Properties
	private bool OldBundleOwned { get; }

	// Methods

	// RVA: 0x185DC44 Offset: 0x185DC44 VA: 0x185DC44
	public static ResourceID GetResourceID() { }

	// RVA: 0x185DCF0 Offset: 0x185DCF0 VA: 0x185DCF0 Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x185DD48 Offset: 0x185DD48 VA: 0x185DD48 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x185E62C Offset: 0x185E62C VA: 0x185E62C Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x185EB4C Offset: 0x185EB4C VA: 0x185EB4C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x185EC68 Offset: 0x185EC68 VA: 0x185EC68 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x185D91C Offset: 0x185D91C VA: 0x185D91C
	public void SetBundleItems(BaseItemInfo oldBundleItem, BaseItemInfo newBundleItem) { }

	// RVA: 0x185EE6C Offset: 0x185EE6C VA: 0x185EE6C
	private bool get_OldBundleOwned() { }

	// RVA: 0x185EECC Offset: 0x185EECC VA: 0x185EECC
	private ENB2RESYSBundleChoice GetConfirmedBundleChoice(ENB2RESYSBundleChoice choice) { }

	// RVA: 0x185E6A0 Offset: 0x185E6A0 VA: 0x185E6A0
	private void ResetSelectingBundle() { }

	// RVA: 0x185EF88 Offset: 0x185EF88 VA: 0x185EF88
	private void SelectBundle(ENB2RESYSBundleChoice choice) { }

	// RVA: 0x185F008 Offset: 0x185F008 VA: 0x185F008
	private void ReplaySelectBgUIFX(UINB2RESYSLobbyWarmUpSelectController.BundleSlot slot) { }

	// RVA: 0x185F104 Offset: 0x185F104 VA: 0x185F104
	private void ConfirmSelectBundle() { }

	// RVA: 0x185F1DC Offset: 0x185F1DC VA: 0x185F1DC
	private void LogBundleSelect(ENB2RESYSBundleChoice choice) { }

	[IDTag(1)]
	// RVA: 0x185E474 Offset: 0x185E474 VA: 0x185E474
	private void LoadCdn() { }

	[IDTag(0)]
	// RVA: 0x185F400 Offset: 0x185F400 VA: 0x185F400
	private void LoadCdn(UINetworkTexture texture, int cdnType) { }

	// RVA: 0x185ECCC Offset: 0x185ECCC VA: 0x185ECCC
	private void StopDownloadTextures() { }

	// RVA: 0x185F6B0 Offset: 0x185F6B0 VA: 0x185F6B0 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x185F734 Offset: 0x185F734 VA: 0x185F734 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x185F878 Offset: 0x185F878 VA: 0x185F878
	private void OnWarmUpBundleChoiceCallback() { }

	// RVA: 0x185E220 Offset: 0x185E220 VA: 0x185E220
	private void InitBundleSlots() { }

	// RVA: 0x185E71C Offset: 0x185E71C VA: 0x185E71C
	private void PlaySelectInAnim() { }

	// RVA: 0x185F90C Offset: 0x185F90C VA: 0x185F90C
	private void OnInAnimFinished() { }

	// RVA: 0x185EBB0 Offset: 0x185EBB0 VA: 0x185EBB0
	private void CancelInAnimDelayCall() { }

	// RVA: 0x185E934 Offset: 0x185E934 VA: 0x185E934
	private void RefreshUI() { }

	// RVA: 0x185F96C Offset: 0x185F96C VA: 0x185F96C
	private void RefreshBundleSlot(UINB2RESYSLobbyWarmUpSelectController.BundleSlot slot, bool selected, bool owned) { }

	// RVA: 0x185FBAC Offset: 0x185FBAC VA: 0x185FBAC
	private string GetDiscountTag(uint originalPrice, uint currentPrice) { }

	// RVA: 0x185FDDC Offset: 0x185FDDC VA: 0x185FDDC
	private void OnClickOldBundle() { }

	// RVA: 0x185FFC4 Offset: 0x185FFC4 VA: 0x185FFC4
	private void OnClickNewBundle() { }

	// RVA: 0x1860068 Offset: 0x1860068 VA: 0x1860068
	private void OnClickConfirmSelect() { }

	// RVA: 0x18600C0 Offset: 0x18600C0 VA: 0x18600C0
	private void OnClickOldBundlePreview() { }

	// RVA: 0x18602A0 Offset: 0x18602A0 VA: 0x18602A0
	private void OnClickNewBundlePreview() { }

	// RVA: 0x186011C Offset: 0x186011C VA: 0x186011C
	private void OpenItemPreview(BaseItemInfo itemInfo) { }

	// RVA: 0x18602FC Offset: 0x18602FC VA: 0x18602FC
	public void .ctor() { }

	// RVA: 0x1860388 Offset: 0x1860388 VA: 0x1860388
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }

	// RVA: 0x1860390 Offset: 0x1860390 VA: 0x1860390
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1860398 Offset: 0x1860398 VA: 0x1860398
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x18603A0 Offset: 0x18603A0 VA: 0x18603A0
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x18603A8 Offset: 0x18603A8 VA: 0x18603A8
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class BundleSlot // TypeDefIndex: 15084
{

	// Fields
	public UINetworkTexture SelectBgTex; // 0x10
	public GameObject Choose; // 0x18
	public UILabel Free; // 0x20
	public GameObject Discount; // 0x28
	public UILabel DiscountTagLabel; // 0x30
	public UILabel OriginalPriceLabel; // 0x38
	public UILabel DiscountPriceLabel; // 0x40
	public UINetworkTexture PriceMaskTex; // 0x48

	// Methods

	// RVA: 0x185F904 Offset: 0x185F904 VA: 0x185F904
	public void .ctor() { }
}
