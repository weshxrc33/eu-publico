// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudAskPurchaseListController : UIBaseController, IUIModelDataChangeObserver, IEasyList // TypeDefIndex: 21113
{

	// Fields
	private UIHudAskPurchaseListView m_View; // 0xB0
	private List<AskCSPurchaseInfo> m_PurchaseInfoList; // 0xB8
	private Transform m_scrollviewTrans; // 0xC0
	private Vector3 m_scrollviewPos; // 0xC8

	// Methods

	// RVA: 0x33F0BCC Offset: 0x33F0BCC VA: 0x33F0BCC
	public static bool KillCamDontDestroy() { }

	// RVA: 0x33F0C18 Offset: 0x33F0C18 VA: 0x33F0C18 Slot: 11
	public override bool KillCamRecyleDontDestroy() { }

	// RVA: 0x33F0C78 Offset: 0x33F0C78 VA: 0x33F0C78 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x33F0E64 Offset: 0x33F0E64 VA: 0x33F0E64 Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x33F1014 Offset: 0x33F1014 VA: 0x33F1014
	public static ResourceID GetResourceID() { }

	// RVA: 0x33F10C0 Offset: 0x33F10C0 VA: 0x33F10C0 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x33F1264 Offset: 0x33F1264 VA: 0x33F1264 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x33F12E4 Offset: 0x33F12E4 VA: 0x33F12E4 Slot: 56
	private void GCommon.IUIModelDataChangeObserver.OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x33F18F0 Offset: 0x33F18F0 VA: 0x33F18F0
	private void ResortAndRefresh() { }

	// RVA: 0x33F1BE4 Offset: 0x33F1BE4 VA: 0x33F1BE4
	private static int GetSortRank(AskCSPurchaseInfo info, int curCoin, MPKABAPEAHG financialMgr) { }

	// RVA: 0x33F1D94 Offset: 0x33F1D94 VA: 0x33F1D94
	private void OnLocalCoinChanged() { }

	// RVA: 0x33F1E30 Offset: 0x33F1E30 VA: 0x33F1E30 Slot: 57
	private uint GCommon.IUIModelDataChangeObserver.GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x33F1EBC Offset: 0x33F1EBC VA: 0x33F1EBC Slot: 58
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x33F1F9C Offset: 0x33F1F9C VA: 0x33F1F9C Slot: 59
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x33F200C Offset: 0x33F200C VA: 0x33F200C
	public void .ctor() { }

	// RVA: 0x33F20C4 Offset: 0x33F20C4 VA: 0x33F20C4
	public bool <>iFixBaseProxy_KillCamRecyleDontDestroy() { }

	// RVA: 0x33F20CC Offset: 0x33F20CC VA: 0x33F20CC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x33F20D4 Offset: 0x33F20D4 VA: 0x33F20D4
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x33F20DC Offset: 0x33F20DC VA: 0x33F20DC
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x33F20E4 Offset: 0x33F20E4 VA: 0x33F20E4
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass11_0 // TypeDefIndex: 21111
{

	// Fields
	public AskCSPurchaseInfo info; // 0x10

	// Methods

	// RVA: 0x33F18E8 Offset: 0x33F18E8 VA: 0x33F18E8
	public void .ctor() { }

	// RVA: 0x33F20EC Offset: 0x33F20EC VA: 0x33F20EC
	internal bool <GCommon.IUIModelDataChangeObserver.OnDataChanged>b__0(AskCSPurchaseInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass12_0 // TypeDefIndex: 21112
{

	// Fields
	public int curCoin; // 0x10
	public MPKABAPEAHG financialMgr; // 0x18

	// Methods

	// RVA: 0x33F1BDC Offset: 0x33F1BDC VA: 0x33F1BDC
	public void .ctor() { }

	// RVA: 0x33F21B4 Offset: 0x33F21B4 VA: 0x33F21B4
	internal int <ResortAndRefresh>b__0(AskCSPurchaseInfo a, AskCSPurchaseInfo b) { }
}
