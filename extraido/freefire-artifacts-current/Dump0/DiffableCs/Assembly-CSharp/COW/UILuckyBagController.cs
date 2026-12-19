// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILuckyBagController : UIPopupWindowController, IUIModelDataChangeObserver, IEasyList // TypeDefIndex: 22658
{

	// Fields
	private UILuckyBagView m_View; // 0xF0
	private UIModelClan m_ModelClan; // 0xF8
	private UIModelUser m_ModelUser; // 0x100
	private ulong m_SelectedBagID; // 0x108
	private uint GOLD_LEVEL; // 0x110
	private uint PURPLE_LEVEL; // 0x114
	private List<BaseItemInfo> m_GoldAwardList; // 0x118
	private List<BaseItemInfo> m_PurpleAwardList; // 0x120

	// Methods

	// RVA: 0x3BFFD30 Offset: 0x3BFFD30 VA: 0x3BFFD30
	public static ResourceID GetResourceID() { }

	// RVA: 0x3BFFDDC Offset: 0x3BFFDDC VA: 0x3BFFDDC Slot: 56
	public override string Rule() { }

	// RVA: 0x3BFFE64 Offset: 0x3BFFE64 VA: 0x3BFFE64 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3C00B00 Offset: 0x3C00B00 VA: 0x3C00B00
	private void RefreshViewData() { }

	// RVA: 0x3C00DF4 Offset: 0x3C00DF4 VA: 0x3C00DF4
	private void HighlightCurrent() { }

	// RVA: 0x3C00FBC Offset: 0x3C00FBC VA: 0x3C00FBC
	private void OnLuckyBagDrawed(ulong value) { }

	// RVA: 0x3C00C20 Offset: 0x3C00C20 VA: 0x3C00C20
	private void RefreshScrollViewData() { }

	// RVA: 0x3C01148 Offset: 0x3C01148 VA: 0x3C01148 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3C011B0 Offset: 0x3C011B0 VA: 0x3C011B0 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3C00B88 Offset: 0x3C00B88 VA: 0x3C00B88
	private void ShowClaimAllBtn() { }

	// RVA: 0x3C012AC Offset: 0x3C012AC VA: 0x3C012AC
	private void OnClaimAllBtnClick() { }

	// RVA: 0x3C01394 Offset: 0x3C01394 VA: 0x3C01394 Slot: 80
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x3C01474 Offset: 0x3C01474 VA: 0x3C01474 Slot: 81
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x3C014E4 Offset: 0x3C014E4 VA: 0x3C014E4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3C01650 Offset: 0x3C01650 VA: 0x3C01650 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3C0029C Offset: 0x3C0029C VA: 0x3C0029C
	private void RefreshLeftContainer() { }

	// RVA: 0x3C016F4 Offset: 0x3C016F4 VA: 0x3C016F4
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3C017B0 Offset: 0x3C017B0 VA: 0x3C017B0
	private bool <HighlightCurrent>b__12_0(ClanLuckyBag item) { }

	// RVA: 0x3C017D4 Offset: 0x3C017D4 VA: 0x3C017D4
	public string <>iFixBaseProxy_Rule() { }

	// RVA: 0x3C01820 Offset: 0x3C01820 VA: 0x3C01820
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3C01828 Offset: 0x3C01828 VA: 0x3C01828
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3C01830 Offset: 0x3C01830 VA: 0x3C01830
	public void <>iFixBaseProxy_OnUIClose() { }
}
