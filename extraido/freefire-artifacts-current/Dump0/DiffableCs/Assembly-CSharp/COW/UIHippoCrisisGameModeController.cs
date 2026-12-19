// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHippoCrisisGameModeController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 16920
{

	// Fields
	private UIHippoCrisisGameModeView m_View; // 0xB0
	private UIModelMapOpeningInfo m_ModelMap; // 0xB8
	private UIModelHippoCrisis m_ModelHippoCrisis; // 0xC0
	private UIModelHippoCrisisLadderMatch m_ModelHippoCrisisLadderMatch; // 0xC8
	private MapModeData m_SelectedMapModeData; // 0xD0
	private UINewDownloadInfoController m_DownloadCtrl; // 0xD8
	private UIHippoCrisisRankIconController m_RankCtrl; // 0xE0
	private bool m_IsDuoVersionNodeActive; // 0xE8
	private static Vector3 HOTFIXDOWNLOADBTN8POS; // 0x0
	private static Vector3 DOWNLOADICONPOS; // 0xC
	private static Vector3 DOWNLOADTXTPOS; // 0x18

	// Methods

	// RVA: 0x1FB8A08 Offset: 0x1FB8A08 VA: 0x1FB8A08
	public static ResourceID GetResourceID() { }

	// RVA: 0x1FB8AB4 Offset: 0x1FB8AB4 VA: 0x1FB8AB4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1FB8F78 Offset: 0x1FB8F78 VA: 0x1FB8F78 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1FB8FDC Offset: 0x1FB8FDC VA: 0x1FB8FDC
	private void OnClickBtnModelPick() { }

	// RVA: 0x1FB979C Offset: 0x1FB979C VA: 0x1FB979C
	private void OnClickBtnRankIcon() { }

	// RVA: 0x1FB99EC Offset: 0x1FB99EC VA: 0x1FB99EC
	private void OnClickRuleBtn() { }

	// RVA: 0x1FB9B80 Offset: 0x1FB9B80 VA: 0x1FB9B80
	public void SetViewData(List<MapModeData> data) { }

	// RVA: 0x1FBA454 Offset: 0x1FBA454 VA: 0x1FBA454
	public void StartGuide(int fixDepth) { }

	// RVA: 0x1FB9C80 Offset: 0x1FB9C80 VA: 0x1FB9C80
	private void RefreshSelectedMap(MapModeData data) { }

	// RVA: 0x1FBA080 Offset: 0x1FBA080 VA: 0x1FBA080
	private void RefreshSeasonInfo() { }

	// RVA: 0x1FB9DC4 Offset: 0x1FB9DC4 VA: 0x1FB9DC4
	private void RefreshRankInfo() { }

	// RVA: 0x1FB95F0 Offset: 0x1FB95F0 VA: 0x1FB95F0
	private bool ClickDuringDuoVersion() { }

	// RVA: 0x1FBA5E8 Offset: 0x1FBA5E8 VA: 0x1FBA5E8
	private bool NeedNoticeDuoVersion() { }

	// RVA: 0x1FBA2CC Offset: 0x1FBA2CC VA: 0x1FBA2CC
	private void RefreshNoticeDuoVersion() { }

	// RVA: 0x1FBA768 Offset: 0x1FBA768 VA: 0x1FBA768
	private void RefreshLockState() { }

	// RVA: 0x1FBA95C Offset: 0x1FBA95C VA: 0x1FBA95C
	private void RefreshDownloadState() { }

	// RVA: 0x1FBAF28 Offset: 0x1FBAF28 VA: 0x1FBAF28 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1FBB014 Offset: 0x1FBB014 VA: 0x1FBB014 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1FBB178 Offset: 0x1FBB178 VA: 0x1FBB178
	public void .ctor() { }

	// RVA: 0x1FBB200 Offset: 0x1FBB200 VA: 0x1FBB200
	private static void .cctor() { }

	// RVA: 0x1FBB260 Offset: 0x1FBB260 VA: 0x1FBB260
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1FBB268 Offset: 0x1FBB268 VA: 0x1FBB268
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass26_0 // TypeDefIndex: 16919
{

	// Fields
	public UIHippoCrisisGameModeController <>4__this; // 0x10
	public uint reDefID; // 0x18

	// Methods

	// RVA: 0x1FBAF20 Offset: 0x1FBAF20 VA: 0x1FBAF20
	public void .ctor() { }

	// RVA: 0x1FBB270 Offset: 0x1FBB270 VA: 0x1FBB270
	internal void <RefreshDownloadState>b__0() { }
}
