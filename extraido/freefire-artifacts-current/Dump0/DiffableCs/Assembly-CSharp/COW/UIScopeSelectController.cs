// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIScopeSelectController : UIBaseController // TypeDefIndex: 23400
{

	// Fields
	private const int BgPaddingX = 2;
	private const int BgPaddingY = 2;
	private UIScopeSelectView m_View; // 0xB0
	private List<UIScopeSelectItemController> m_ItemCtrls; // 0xB8
	private uint m_SelectedScopeId; // 0xC0
	private Action<uint> m_OnScopeSelected; // 0xC8
	private bool m_CanShow; // 0xD0
	private GameObject m_SweepVFX; // 0xD8

	// Methods

	// RVA: 0x3F5E89C Offset: 0x3F5E89C VA: 0x3F5E89C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3F5E950 Offset: 0x3F5E950 VA: 0x3F5E950 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3F5EAEC Offset: 0x3F5EAEC VA: 0x3F5EAEC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3F5ED68 Offset: 0x3F5ED68 VA: 0x3F5ED68 Slot: 39
	public override void Show() { }

	// RVA: 0x3F5EDE8 Offset: 0x3F5EDE8 VA: 0x3F5EDE8 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x3F5EEC8 Offset: 0x3F5EEC8 VA: 0x3F5EEC8
	public void PlaySweepVFX() { }

	// RVA: 0x3F5F164 Offset: 0x3F5F164 VA: 0x3F5F164
	public void InitScopeList(List<uint> scopeAttachmentIds, uint selectedScopeId, Action<uint> onScopeSelected) { }

	// RVA: 0x3F5FD38 Offset: 0x3F5FD38 VA: 0x3F5FD38
	public uint GetSelectedScopeId() { }

	// RVA: 0x3F5FD98 Offset: 0x3F5FD98 VA: 0x3F5FD98
	private void OnItemSelected(uint scopeId) { }

	// RVA: 0x3F5FE30 Offset: 0x3F5FE30 VA: 0x3F5FE30
	private void RefreshItemStates() { }

	// RVA: 0x3F5EB68 Offset: 0x3F5EB68 VA: 0x3F5EB68
	private void ClearItems() { }

	// RVA: 0x3F5F61C Offset: 0x3F5F61C VA: 0x3F5F61C
	private void RefreshBackgroundSize(int itemCount) { }

	// RVA: 0x3F60174 Offset: 0x3F60174 VA: 0x3F60174
	private void AlignBackgroundToGrid(UIGrid grid, int cellWidth, int cellHeight) { }

	// RVA: 0x3F5FA2C Offset: 0x3F5FA2C VA: 0x3F5FA2C
	private static string GetScopeLabelName(uint scopeId) { }

	// RVA: 0x3F604BC Offset: 0x3F604BC VA: 0x3F604BC
	public void .ctor() { }

	// RVA: 0x3F60574 Offset: 0x3F60574 VA: 0x3F60574
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3F6057C Offset: 0x3F6057C VA: 0x3F6057C
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3F60584 Offset: 0x3F60584 VA: 0x3F60584
	public void <>iFixBaseProxy_Show() { }

	// RVA: 0x3F6058C Offset: 0x3F6058C VA: 0x3F6058C
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
