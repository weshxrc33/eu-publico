// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UINewVaultEmoteSlotItemController : UIEmoteSlotBaseItemController // TypeDefIndex: 16613
{

	// Fields
	private bool m_isChoose; // 0xDC
	private bool m_isReplaceClick; // 0xDD
	private Action<int, bool> m_actOnClick; // 0xE0
	private Action<Vector3, ResourceID> m_actOnStartDrag; // 0xE8
	private Action m_actOnEndDrag; // 0xF0
	private Action<Vector3> m_actOnDragMove; // 0xF8
	private bool m_IsRightSideSlot; // 0x100
	private Color32 m_selectcolor; // 0x104
	private Color32 m_disselectcolor; // 0x108
	private const string DEFAULT_EMOTE_ICON = "Icon_Emote_Default";

	// Methods

	// RVA: 0x1E5A78C Offset: 0x1E5A78C VA: 0x1E5A78C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1E5AA98 Offset: 0x1E5AA98 VA: 0x1E5AA98
	public static ResourceID GetResourceID() { }

	// RVA: 0x1E5AB38 Offset: 0x1E5AB38 VA: 0x1E5AB38
	public void SetRightSideSlot(bool isRightSideSlot) { }

	// RVA: 0x1E5ABA0 Offset: 0x1E5ABA0 VA: 0x1E5ABA0 Slot: 56
	public override void SetData(uint eid, int indexID, uint slotID) { }

	// RVA: 0x1E5ADD0 Offset: 0x1E5ADD0 VA: 0x1E5ADD0
	public void Init(uint slotIndex, int index, Action<int, bool> act, Action<Vector3, ResourceID> startDrag, Action endDrag, Action<Vector3> dragMove, Func<GameObject> getDragDropCloneObject) { }

	// RVA: 0x1E5B528 Offset: 0x1E5B528 VA: 0x1E5B528
	private void PlayUnlockVFX() { }

	// RVA: 0x1E5AC38 Offset: 0x1E5AC38 VA: 0x1E5AC38
	private void SetDefaultIconRotate() { }

	// RVA: 0x1E5B3C4 Offset: 0x1E5B3C4 VA: 0x1E5B3C4
	public void RefreshBooyahState() { }

	// RVA: 0x1E5B110 Offset: 0x1E5B110 VA: 0x1E5B110
	public void Refresh() { }

	// RVA: 0x1E5B9F4 Offset: 0x1E5B9F4 VA: 0x1E5B9F4
	private void OnSlotClick() { }

	// RVA: 0x1E5BBF4 Offset: 0x1E5BBF4 VA: 0x1E5BBF4
	public uint GetEmoteId() { }

	// RVA: 0x1E5BC54 Offset: 0x1E5BC54 VA: 0x1E5BC54
	public int GetIndexInArray() { }

	// RVA: 0x1E5BCB4 Offset: 0x1E5BCB4 VA: 0x1E5BCB4
	public uint GetIndexInBag() { }

	// RVA: 0x1E5BD14 Offset: 0x1E5BD14 VA: 0x1E5BD14
	public void SetSelect(bool isSelect) { }

	// RVA: 0x1E5BDA8 Offset: 0x1E5BDA8 VA: 0x1E5BDA8
	public void OnDragDropStart() { }

	// RVA: 0x1E5BF48 Offset: 0x1E5BF48 VA: 0x1E5BF48
	public void OnDragDropRelease(List<ChoosedEmote> emote_changes, bool isLocked = false, uint emoteID = 0) { }

	// RVA: 0x1E5C0D0 Offset: 0x1E5C0D0 VA: 0x1E5C0D0
	public void OnDragOverSlot() { }

	// RVA: 0x1E5C1C0 Offset: 0x1E5C1C0 VA: 0x1E5C1C0
	public void OnDragMove(Vector3 pos) { }

	// RVA: 0x1E5C280 Offset: 0x1E5C280 VA: 0x1E5C280 Slot: 57
	protected override void UnlockMask() { }

	// RVA: 0x1E5C35C Offset: 0x1E5C35C VA: 0x1E5C35C
	private void OnReplaceEmoteBtnClick() { }

	// RVA: 0x1E5C3C4 Offset: 0x1E5C3C4 VA: 0x1E5C3C4
	public bool ConsumeReplaceClickFlag() { }

	// RVA: 0x1E5B5A0 Offset: 0x1E5B5A0 VA: 0x1E5B5A0
	public void RefreshReplaceAndAvailableState(bool isSelect, bool hasSelectedEmote = true, uint selectedEmoteID = 0) { }

	// RVA: 0x1E5C428 Offset: 0x1E5C428 VA: 0x1E5C428
	public void .ctor() { }

	// RVA: 0x1E5C4C8 Offset: 0x1E5C4C8 VA: 0x1E5C4C8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1E5C4CC Offset: 0x1E5C4CC VA: 0x1E5C4CC
	public void <>iFixBaseProxy_SetData(uint P0, int P1, uint P2) { }

	// RVA: 0x1E5C4D0 Offset: 0x1E5C4D0 VA: 0x1E5C4D0
	public void <>iFixBaseProxy_UnlockMask() { }
}
