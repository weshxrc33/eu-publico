// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIEmoteShowPanelTeamListController : UIBaseController // TypeDefIndex: 20435
{

	// Fields
	private UIEmoteShowPanelTeamListView m_View; // 0xB0
	private List<UIEmoteShowPanelTeamListItemController> m_ItemList; // 0xB8
	private uint m_EmoteId; // 0xC0
	private int m_SlotId; // 0xC4
	private UIWidget.Pivot m_TablePivot; // 0xC8
	public Action OnListHidden; // 0xD0

	// Methods

	// RVA: 0x30950D0 Offset: 0x30950D0 VA: 0x30950D0
	public static ResourceID GetResourceID() { }

	// RVA: 0x309517C Offset: 0x309517C VA: 0x309517C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3094CD0 Offset: 0x3094CD0 VA: 0x3094CD0
	public void CustomShow(uint emoteId, int slotId) { }

	// RVA: 0x3095414 Offset: 0x3095414 VA: 0x3095414 Slot: 40
	public override void Hide() { }

	// RVA: 0x3095384 Offset: 0x3095384 VA: 0x3095384
	private void RefreshUI(bool firstShow) { }

	// RVA: 0x3095BFC Offset: 0x3095BFC VA: 0x3095BFC
	private void SetPosAndAnchor(bool firstShow) { }

	// RVA: 0x309549C Offset: 0x309549C VA: 0x309549C
	private void RefreshTeammateList() { }

	// RVA: 0x309618C Offset: 0x309618C VA: 0x309618C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3096244 Offset: 0x3096244 VA: 0x3096244
	private void <OnUIInit>b__6_0() { }

	// RVA: 0x309624C Offset: 0x309624C VA: 0x309624C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3096254 Offset: 0x3096254 VA: 0x3096254
	public void <>iFixBaseProxy_Hide() { }
}
