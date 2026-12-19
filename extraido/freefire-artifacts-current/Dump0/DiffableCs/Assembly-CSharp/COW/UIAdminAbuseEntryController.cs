// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIAdminAbuseEntryController : UIBaseController // TypeDefIndex: 15694
{

	// Fields
	private const float DEFAULT_GAP = 15;
	private const int ENTRY_PANEL_DEPTH = 29;
	private UIAdminAbuseEntryView m_View; // 0xB0
	private Transform m_DragTransform; // 0xB8
	private bool m_DragInited; // 0xC0
	private UIAdminAbuseEntryDragDropItem m_DragDropItem; // 0xC8
	private UIWidget m_LoadoutWidget; // 0xD0

	// Methods

	// RVA: 0x1A5CFE8 Offset: 0x1A5CFE8 VA: 0x1A5CFE8
	public static ResourceID GetResourceID() { }

	// RVA: 0x1A5D094 Offset: 0x1A5D094 VA: 0x1A5D094 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1A5D6B0 Offset: 0x1A5D6B0 VA: 0x1A5D6B0 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x1A5D860 Offset: 0x1A5D860 VA: 0x1A5D860 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1A5DAA8 Offset: 0x1A5DAA8 VA: 0x1A5DAA8
	public void SetViewData() { }

	// RVA: 0x1A5DB00 Offset: 0x1A5DB00 VA: 0x1A5DB00
	public void InitPositionBesideLoadout(UIWidget loadoutGuideWidget) { }

	// RVA: 0x1A5D714 Offset: 0x1A5D714 VA: 0x1A5D714
	public void InitDrag() { }

	// RVA: 0x1A5D430 Offset: 0x1A5D430 VA: 0x1A5D430
	private void InitDragDropItem() { }

	// RVA: 0x1A5D9C0 Offset: 0x1A5D9C0 VA: 0x1A5D9C0
	private void ClearDragDropItem() { }

	// RVA: 0x1A5D3C4 Offset: 0x1A5D3C4 VA: 0x1A5D3C4
	private void EnsurePanelDepth() { }

	// RVA: 0x1A5DB70 Offset: 0x1A5DB70 VA: 0x1A5DB70
	private void RefreshPosition() { }

	// RVA: 0x1A5E1BC Offset: 0x1A5E1BC VA: 0x1A5E1BC
	private Vector3 GetDefaultPosition() { }

	// RVA: 0x1A5E43C Offset: 0x1A5E43C VA: 0x1A5E43C
	private void OnScreenResize() { }

	// RVA: 0x1A5E504 Offset: 0x1A5E504 VA: 0x1A5E504
	private void OnDragEnded() { }

	// RVA: 0x1A5E5F8 Offset: 0x1A5E5F8 VA: 0x1A5E5F8
	private void OnEntryButtonClick() { }

	// RVA: 0x1A5E978 Offset: 0x1A5E978 VA: 0x1A5E978
	public void .ctor() { }

	// RVA: 0x1A5EA00 Offset: 0x1A5EA00 VA: 0x1A5EA00
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1A5EA08 Offset: 0x1A5EA08 VA: 0x1A5EA08
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x1A5EA10 Offset: 0x1A5EA10 VA: 0x1A5EA10
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
