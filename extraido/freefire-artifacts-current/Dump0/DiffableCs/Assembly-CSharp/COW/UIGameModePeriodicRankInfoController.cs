// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIGameModePeriodicRankInfoController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 21007
{

	// Fields
	private UIGameModePeriodicRankInfoView m_View; // 0xB0
	private UIModelMapOpeningInfo m_ModelMap; // 0xB8
	private UIModelPeriodicLadderMatch m_ModelPeriodicLadderMatch; // 0xC0
	private List<GameObject> m_StarList; // 0xC8
	private List<GameObject> m_BlackStarList; // 0xD0
	private MapModeData m_SelectedMapModeData; // 0xD8
	private UINewDownloadInfoController m_DownloadCtrl; // 0xE0
	private bool m_IsDuoVersionNodeActive; // 0xE8
	private static Vector3 HOTFIXDOWNLOADBTN8POS; // 0x0
	private static Vector3 DOWNLOADICONPOS; // 0xC
	private static Vector3 DOWNLOADTXTPOS; // 0x18
	private UICountDownController m_BanMatchCDCtrl; // 0xF0

	// Methods

	// RVA: 0x336A1E8 Offset: 0x336A1E8 VA: 0x336A1E8
	public static ResourceID GetResourceID() { }

	// RVA: 0x336A294 Offset: 0x336A294 VA: 0x336A294 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x336AE10 Offset: 0x336AE10 VA: 0x336AE10 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x336AF2C Offset: 0x336AF2C VA: 0x336AF2C Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x336C1F4 Offset: 0x336C1F4 VA: 0x336C1F4
	public void SetViewData(List<MapModeData> data) { }

	// RVA: 0x336C2FC Offset: 0x336C2FC VA: 0x336C2FC
	private void OnBanMatchBtnClick() { }

	// RVA: 0x336BE34 Offset: 0x336BE34 VA: 0x336BE34
	private void RefreshBanMatchView() { }

	// RVA: 0x336C3E4 Offset: 0x336C3E4 VA: 0x336C3E4
	private void OnMapSelectConfirm(bool flag) { }

	// RVA: 0x336BAD8 Offset: 0x336BAD8 VA: 0x336BAD8
	private void RefreshSelectedMap(MapModeData data) { }

	// RVA: 0x336B4EC Offset: 0x336B4EC VA: 0x336B4EC
	private void RefreshSeasonInfo() { }

	// RVA: 0x336B214 Offset: 0x336B214 VA: 0x336B214
	private void RefreshRankInfo() { }

	// RVA: 0x336C720 Offset: 0x336C720 VA: 0x336C720
	private void RefreshRankIconAndStars(ResourceID id, int star) { }

	// RVA: 0x336CC5C Offset: 0x336CC5C VA: 0x336CC5C
	private void RefreshLockState() { }

	// RVA: 0x336CE70 Offset: 0x336CE70 VA: 0x336CE70
	private void RefreshDownloadState() { }

	// RVA: 0x336D3D8 Offset: 0x336D3D8 VA: 0x336D3D8
	private void OnMapChangeButtonClicked() { }

	// RVA: 0x336D660 Offset: 0x336D660 VA: 0x336D660
	private void OnClickBtnModelPick() { }

	// RVA: 0x336D87C Offset: 0x336D87C VA: 0x336D87C
	private void OnClickBtnRankIcon() { }

	// RVA: 0x336D260 Offset: 0x336D260 VA: 0x336D260
	private List<ResourceID> GetNeedDownloadMapResList() { }

	// RVA: 0x336DACC Offset: 0x336DACC VA: 0x336DACC
	private bool NeedNoticeDuoVersion() { }

	// RVA: 0x336B950 Offset: 0x336B950 VA: 0x336B950
	private void RefreshNoticeDuoVersion() { }

	// RVA: 0x336D4B4 Offset: 0x336D4B4 VA: 0x336D4B4
	private bool ClickDuringDuoVersion() { }

	// RVA: 0x336DC4C Offset: 0x336DC4C VA: 0x336DC4C
	public void .ctor() { }

	// RVA: 0x336DCD4 Offset: 0x336DCD4 VA: 0x336DCD4
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x336DD34 Offset: 0x336DD34 VA: 0x336DD34
	private void <RefreshBanMatchView>b__18_0() { }

	// RVA: 0x336DD38 Offset: 0x336DD38 VA: 0x336DD38
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass25_0 // TypeDefIndex: 21006
{

	// Fields
	public UIGameModePeriodicRankInfoController <>4__this; // 0x10
	public List<ResourceID> listNeedDownloadMapRes; // 0x18

	// Methods

	// RVA: 0x336D258 Offset: 0x336D258 VA: 0x336D258
	public void .ctor() { }

	// RVA: 0x336DD40 Offset: 0x336DD40 VA: 0x336DD40
	internal void <RefreshDownloadState>b__0() { }
}
