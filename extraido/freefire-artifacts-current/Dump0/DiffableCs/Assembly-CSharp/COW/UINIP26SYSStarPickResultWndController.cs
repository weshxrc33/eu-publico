// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UINIP26SYSStarPickResultWndController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 15192
{

	// Fields
	private UINIP26SYSStarPickResultWndView m_View; // 0xF0
	private UIModelNIP26SYS m_ModelNIP26SYS; // 0xF8
	private UINIP26SYSStaLuckScoreItemController m_LuckyScoreItem; // 0x100

	// Methods

	// RVA: 0x18CA7FC Offset: 0x18CA7FC VA: 0x18CA7FC
	public static ResourceID GetResourceID() { }

	// RVA: 0x18CA8A8 Offset: 0x18CA8A8 VA: 0x18CA8A8 Slot: 66
	protected override ResourceID GetFrameResourceId() { }

	// RVA: 0x18CA95C Offset: 0x18CA95C VA: 0x18CA95C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x18CB134 Offset: 0x18CB134 VA: 0x18CB134 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x18CAE84 Offset: 0x18CAE84 VA: 0x18CAE84
	private void BindBestRecord() { }

	// RVA: 0x18CB9DC Offset: 0x18CB9DC VA: 0x18CB9DC Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x18CBA88 Offset: 0x18CBA88 VA: 0x18CBA88 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x18CBAF4 Offset: 0x18CBAF4 VA: 0x18CBAF4
	private void OnClickClose() { }

	// RVA: 0x18CBB50 Offset: 0x18CBB50 VA: 0x18CBB50
	private void OnClickShare() { }

	// RVA: 0x18CC0A4 Offset: 0x18CC0A4 VA: 0x18CC0A4 Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x18CC320 Offset: 0x18CC320 VA: 0x18CC320 Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x18CC388 Offset: 0x18CC388 VA: 0x18CC388 Slot: 50
	public override void OnShare(bool success, int platform) { }

	// RVA: 0x18CC58C Offset: 0x18CC58C VA: 0x18CC58C Slot: 52
	public override void OnCopyShareLink(bool success) { }

	// RVA: 0x18CC604 Offset: 0x18CC604 VA: 0x18CC604 Slot: 51
	public override void OnSaveSharePhoto(bool success) { }

	// RVA: 0x18CC10C Offset: 0x18CC10C VA: 0x18CC10C
	private void SetShareChromeVisible(bool visible) { }

	// RVA: 0x18CBF50 Offset: 0x18CBF50 VA: 0x18CBF50
	private void LogClick(string postfix) { }

	// RVA: 0x18CC418 Offset: 0x18CC418 VA: 0x18CC418
	private void SendShareLog(bool success, uint platform) { }

	// RVA: 0x18CB574 Offset: 0x18CB574 VA: 0x18CB574
	private void RefreshLucky(UINIP26SYSStarPickSimulator.StarPickMeteor lucky, int rank) { }

	// RVA: 0x18CB768 Offset: 0x18CB768 VA: 0x18CB768
	private void RefreshLuckyRankPrefab(int rank) { }

	// RVA: 0x18CCA88 Offset: 0x18CCA88 VA: 0x18CCA88
	private void BindLuckyScoreItem(UINIP26SYSStarPickSimulator.StarPickMeteor lucky) { }

	// RVA: 0x18CB2A0 Offset: 0x18CB2A0 VA: 0x18CB2A0
	private void ClearLuckyScoreItem() { }

	// RVA: 0x18CAE14 Offset: 0x18CAE14 VA: 0x18CAE14
	private void LoadCDNTexture() { }

	// RVA: 0x18CB878 Offset: 0x18CB878 VA: 0x18CB878
	private void BindPortrait() { }

	// RVA: 0x18CB380 Offset: 0x18CB380 VA: 0x18CB380
	private void UnbindPortrait() { }

	// RVA: 0x18CACE0 Offset: 0x18CACE0 VA: 0x18CACE0
	private static void ClearPreviewChildren(Transform parent) { }

	// RVA: 0x18CD1B8 Offset: 0x18CD1B8 VA: 0x18CD1B8
	public void .ctor() { }

	// RVA: 0x18CD1C0 Offset: 0x18CD1C0 VA: 0x18CD1C0
	public ResourceID <>iFixBaseProxy_GetFrameResourceId() { }

	// RVA: 0x18CD1C8 Offset: 0x18CD1C8 VA: 0x18CD1C8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x18CD1D0 Offset: 0x18CD1D0 VA: 0x18CD1D0
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x18CD1D8 Offset: 0x18CD1D8 VA: 0x18CD1D8
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x18CD1E0 Offset: 0x18CD1E0 VA: 0x18CD1E0
	public void <>iFixBaseProxy_AfterScreenshot() { }

	// RVA: 0x18CD1E8 Offset: 0x18CD1E8 VA: 0x18CD1E8
	public void <>iFixBaseProxy_OnShare(bool P0, int P1) { }

	// RVA: 0x18CD1F0 Offset: 0x18CD1F0 VA: 0x18CD1F0
	public void <>iFixBaseProxy_OnCopyShareLink(bool P0) { }

	// RVA: 0x18CD1F8 Offset: 0x18CD1F8 VA: 0x18CD1F8
	public void <>iFixBaseProxy_OnSaveSharePhoto(bool P0) { }
}
