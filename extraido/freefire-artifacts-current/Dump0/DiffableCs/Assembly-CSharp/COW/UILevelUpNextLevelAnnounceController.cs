// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UILevelUpNextLevelAnnounceController : UIPopupWindowController // TypeDefIndex: 22500
{

	// Fields
	private UILevelUpNextLevelAnnounceView m_View; // 0xF0
	private uint m_NewLevel; // 0xF8
	private Action m_CloseAction; // 0x100

	// Properties
	public Action ClosAction { set; }

	// Methods

	// RVA: 0x3B2F0C4 Offset: 0x3B2F0C4 VA: 0x3B2F0C4
	public void set_ClosAction(Action value) { }

	// RVA: 0x3B2F12C Offset: 0x3B2F12C VA: 0x3B2F12C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3B2F1D8 Offset: 0x3B2F1D8 VA: 0x3B2F1D8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3B2F408 Offset: 0x3B2F408 VA: 0x3B2F408 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3B2F490 Offset: 0x3B2F490 VA: 0x3B2F490
	public void SetAnnounceLevelData(List<LevelEntranceData> UnlockLevelDataList, List<LevelEntranceData> announceLevelDataList, uint level) { }

	// RVA: 0x3B2FC60 Offset: 0x3B2FC60 VA: 0x3B2FC60
	public bool IsGuest() { }

	// RVA: 0x3B2FD10 Offset: 0x3B2FD10 VA: 0x3B2FD10
	public void .ctor() { }

	// RVA: 0x3B2FD18 Offset: 0x3B2FD18 VA: 0x3B2FD18
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3B2FD20 Offset: 0x3B2FD20 VA: 0x3B2FD20
	public void <>iFixBaseProxy_OnUIClose() { }
}
