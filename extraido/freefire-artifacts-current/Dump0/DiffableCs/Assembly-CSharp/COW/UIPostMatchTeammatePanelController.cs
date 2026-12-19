// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIPostMatchTeammatePanelController : UIBaseController // TypeDefIndex: 23009
{

	// Fields
	private UIPostMatchTeammatePanelView m_View; // 0xB0
	private List<UIPostMatchTeammateListItemController> m_TeammateListItemControllers; // 0xB8

	// Methods

	// RVA: 0x3D716C8 Offset: 0x3D716C8 VA: 0x3D716C8
	public static ResourceID GetResourceID() { }

	// RVA: 0x3D7177C Offset: 0x3D7177C VA: 0x3D7177C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3D71918 Offset: 0x3D71918 VA: 0x3D71918 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3D7197C Offset: 0x3D7197C VA: 0x3D7197C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3D719E0 Offset: 0x3D719E0 VA: 0x3D719E0 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3D71A44 Offset: 0x3D71A44 VA: 0x3D71A44
	public void SetViewData(List<UIPostMatchTeamUpCountDownController.PlayerData> playerDatas) { }

	// RVA: 0x3D71F58 Offset: 0x3D71F58 VA: 0x3D71F58
	private List<int> GetGroupChangeIndices(List<UIPostMatchTeamUpCountDownController.PlayerData> playerDatas) { }

	// RVA: 0x3D72190 Offset: 0x3D72190 VA: 0x3D72190
	public void .ctor() { }

	// RVA: 0x3D7224C Offset: 0x3D7224C VA: 0x3D7224C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3D72254 Offset: 0x3D72254 VA: 0x3D72254
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x3D7225C Offset: 0x3D7225C VA: 0x3D7225C
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x3D72264 Offset: 0x3D72264 VA: 0x3D72264
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
