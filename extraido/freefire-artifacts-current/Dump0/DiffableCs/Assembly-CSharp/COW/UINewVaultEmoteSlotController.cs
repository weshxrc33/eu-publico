// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UINewVaultEmoteSlotController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 22863
{

	// Fields
	private int m_nIndex; // 0xAC
	private uint m_unSlotIndex; // 0xB0
	private uint m_unEmoteID; // 0xB4
	private bool m_isChoose; // 0xB8
	private UINewVaultEmoteSlotView m_View; // 0xC0
	private EmoteBaseInfo m_EmoteInfo; // 0xC8
	private UINewVaultEmoteDragDropItem m_DragDropItem; // 0xD0
	private Action<int, bool> m_actOnClick; // 0xD8
	private Action m_actOnStartDrag; // 0xE0
	private Action m_actOnEndDrag; // 0xE8
	private Color32 m_selectcolor; // 0xF0
	private Color32 m_disselectcolor; // 0xF4

	// Methods

	// RVA: 0x3CF782C Offset: 0x3CF782C VA: 0x3CF782C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3CF78D8 Offset: 0x3CF78D8 VA: 0x3CF78D8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3CF7C20 Offset: 0x3CF7C20 VA: 0x3CF7C20
	public void RefreshBooyahState() { }

	// RVA: 0x3CF7D20 Offset: 0x3CF7D20 VA: 0x3CF7D20
	public void Init(uint slotIndex, int index, Action<int, bool> act, Action startDrag, Action endDrag) { }

	// RVA: 0x3CF7DFC Offset: 0x3CF7DFC VA: 0x3CF7DFC
	public void Refresh() { }

	// RVA: 0x3CF80E0 Offset: 0x3CF80E0 VA: 0x3CF80E0
	private void OnSlotClick() { }

	// RVA: 0x3CF35B8 Offset: 0x3CF35B8 VA: 0x3CF35B8
	public uint GetEmoteId() { }

	// RVA: 0x3CF8164 Offset: 0x3CF8164 VA: 0x3CF8164
	public int GetIndexInArray() { }

	// RVA: 0x3CF3618 Offset: 0x3CF3618 VA: 0x3CF3618
	public uint GetIndexInBag() { }

	// RVA: 0x3CF81C4 Offset: 0x3CF81C4 VA: 0x3CF81C4
	public void SetSelect(bool isSelect) { }

	// RVA: 0x3CF2170 Offset: 0x3CF2170 VA: 0x3CF2170
	public void OnDragDropStart() { }

	// RVA: 0x3CF3444 Offset: 0x3CF3444 VA: 0x3CF3444
	public void OnDragDropRelease(List<ChoosedEmote> emote_changes, bool needAction) { }

	// RVA: 0x3CF3C1C Offset: 0x3CF3C1C VA: 0x3CF3C1C
	public void OnDragOverSlot() { }

	// RVA: 0x3CF8244 Offset: 0x3CF8244 VA: 0x3CF8244 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3CF8340 Offset: 0x3CF8340 VA: 0x3CF8340 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3CF83FC Offset: 0x3CF83FC VA: 0x3CF83FC
	public void .ctor() { }

	// RVA: 0x3CF849C Offset: 0x3CF849C VA: 0x3CF849C
	public void <>iFixBaseProxy_OnUIInit() { }
}
