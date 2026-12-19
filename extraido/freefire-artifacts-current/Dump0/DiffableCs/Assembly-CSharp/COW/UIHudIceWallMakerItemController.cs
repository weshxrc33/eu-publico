// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudIceWallMakerItemController : UIHudInventoryItemController, UITable2.IUITable2Item // TypeDefIndex: 21498
{

	// Fields
	private UIHudIceWallMakerItemView m_BigView; // 0xF0
	private IceWallMakerData m_CurLevelData; // 0xF8
	private int m_Count; // 0x100
	private uint m_AsyncLoadUIAtlasTicket; // 0x104

	// Methods

	// RVA: 0x35DFA74 Offset: 0x35DFA74 VA: 0x35DFA74
	public static ResourceID GetResourceID() { }

	// RVA: 0x35DFB20 Offset: 0x35DFB20 VA: 0x35DFB20
	public static bool KillCamDontDestroy() { }

	// RVA: 0x35DFB6C Offset: 0x35DFB6C VA: 0x35DFB6C Slot: 11
	public override bool KillCamRecyleDontDestroy() { }

	// RVA: 0x35DFBCC Offset: 0x35DFBCC VA: 0x35DFBCC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x35DFC30 Offset: 0x35DFC30 VA: 0x35DFC30 Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x35DFDB4 Offset: 0x35DFDB4 VA: 0x35DFDB4 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x35DFE84 Offset: 0x35DFE84 VA: 0x35DFE84 Slot: 69
	protected override void CreateHudView() { }

	// RVA: 0x35E004C Offset: 0x35E004C VA: 0x35E004C
	private void DoViewProxy(UIHudInventoryItemView view, UIHudIceWallMakerItemView bigView) { }

	// RVA: 0x35E0138 Offset: 0x35E0138 VA: 0x35E0138
	private void SetItemName(uint level) { }

	// RVA: 0x35E02C4 Offset: 0x35E02C4 VA: 0x35E02C4 Slot: 70
	public override void SetUIData(UIItem item) { }

	// RVA: 0x35E09D0 Offset: 0x35E09D0 VA: 0x35E09D0 Slot: 71
	public override void RefeshCount(int count) { }

	// RVA: 0x35E0A54 Offset: 0x35E0A54 VA: 0x35E0A54 Slot: 72
	protected override void ShowItemCount(int count) { }

	// RVA: 0x35E0AFC Offset: 0x35E0AFC VA: 0x35E0AFC
	private void ShowArrowVfx() { }

	// RVA: 0x35E0648 Offset: 0x35E0648 VA: 0x35E0648
	private void ChangeSprite(ResourceID resIcon) { }

	// RVA: 0x35E0D04 Offset: 0x35E0D04 VA: 0x35E0D04
	private void OnBuildingCountChange(int value, int count) { }

	// RVA: 0x35E0DAC Offset: 0x35E0DAC VA: 0x35E0DAC
	public void LevelChange() { }

	// RVA: 0x35E0FDC Offset: 0x35E0FDC VA: 0x35E0FDC
	public void ProcessChange(int process) { }

	// RVA: 0x35E1148 Offset: 0x35E1148 VA: 0x35E1148
	private void OnIceWallMakerLevelChange(int value) { }

	// RVA: 0x35E1264 Offset: 0x35E1264 VA: 0x35E1264
	private void OnIceWallMakerProcessChange(int value) { }

	// RVA: 0x35E12F8 Offset: 0x35E12F8 VA: 0x35E12F8
	private void RefreshView(object data, int index) { }

	// RVA: 0x35E16CC Offset: 0x35E16CC VA: 0x35E16CC Slot: 73
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x35E17EC Offset: 0x35E17EC VA: 0x35E17EC Slot: 74
	public void SetPosition(Vector2 position) { }

	// RVA: 0x35E1884 Offset: 0x35E1884 VA: 0x35E1884 Slot: 75
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x35E18F4 Offset: 0x35E18F4 VA: 0x35E18F4
	public void .ctor() { }

	// RVA: 0x35E18FC Offset: 0x35E18FC VA: 0x35E18FC
	public bool <>iFixBaseProxy_KillCamRecyleDontDestroy() { }

	// RVA: 0x35E1904 Offset: 0x35E1904 VA: 0x35E1904
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x35E190C Offset: 0x35E190C VA: 0x35E190C
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x35E1914 Offset: 0x35E1914 VA: 0x35E1914
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x35E191C Offset: 0x35E191C VA: 0x35E191C
	public void <>iFixBaseProxy_CreateHudView() { }

	// RVA: 0x35E1924 Offset: 0x35E1924 VA: 0x35E1924
	public void <>iFixBaseProxy_SetUIData(UIItem P0) { }

	// RVA: 0x35E192C Offset: 0x35E192C VA: 0x35E192C
	public void <>iFixBaseProxy_RefeshCount(int P0) { }

	// RVA: 0x35E1934 Offset: 0x35E1934 VA: 0x35E1934
	public void <>iFixBaseProxy_ShowItemCount(int P0) { }
}
