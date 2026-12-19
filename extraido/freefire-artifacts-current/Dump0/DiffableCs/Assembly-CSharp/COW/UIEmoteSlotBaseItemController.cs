// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIEmoteSlotBaseItemController : UIBaseController // TypeDefIndex: 16609
{

	// Fields
	protected int m_Index; // 0xAC
	protected uint m_SlotIndex; // 0xB0
	protected uint m_EmoteID; // 0xB4
	protected EmoteBaseInfo m_EmoteInfo; // 0xB8
	protected UIEmoteSlotItemView m_View; // 0xC0
	protected UILobbyOnlySlotItemView m_ViewLobbyOnly; // 0xC8
	protected UINewVaultOnlySlotItemView m_ViewNewVaultOnly; // 0xD0
	private uint m_DelayCallId; // 0xD8

	// Properties
	protected bool IsBpSlot { get; }
	protected bool IsNormalSlot { get; }

	// Methods

	// RVA: 0x1E58128 Offset: 0x1E58128 VA: 0x1E58128
	protected bool get_IsBpSlot() { }

	// RVA: 0x1E581E8 Offset: 0x1E581E8 VA: 0x1E581E8
	protected bool get_IsNormalSlot() { }

	// RVA: 0x1E58250 Offset: 0x1E58250 VA: 0x1E58250 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1E58364 Offset: 0x1E58364 VA: 0x1E58364 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x1E5884C Offset: 0x1E5884C VA: 0x1E5884C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1E58914 Offset: 0x1E58914 VA: 0x1E58914 Slot: 56
	public virtual void SetData(uint eid, int indexID, uint slotID) { }

	// RVA: 0x1E58438 Offset: 0x1E58438 VA: 0x1E58438
	private void SetDefaultUI() { }

	// RVA: 0x1E58A14 Offset: 0x1E58A14 VA: 0x1E58A14
	private void SetSlotRotation() { }

	// RVA: 0x1E58D90 Offset: 0x1E58D90 VA: 0x1E58D90
	protected void SetEmoteSprite() { }

	// RVA: 0x1E58FAC Offset: 0x1E58FAC VA: 0x1E58FAC
	protected void SetBpIcon() { }

	// RVA: 0x1E592BC Offset: 0x1E592BC VA: 0x1E592BC
	protected void SetBpLockIconState() { }

	// RVA: 0x1E59444 Offset: 0x1E59444 VA: 0x1E59444
	protected void SetRotation(int index, Transform slotTransform, float rotateValue) { }

	[IDTag(1)]
	// RVA: 0x1E59504 Offset: 0x1E59504 VA: 0x1E59504
	private void SetNewVaultReplaceButtonRotation(int index, float rotateValue) { }

	[IDTag(0)]
	// RVA: 0x1E59634 Offset: 0x1E59634 VA: 0x1E59634
	private void SetNewVaultReplaceButtonRotation(UIButton button, int index, float rotateValue) { }

	// RVA: 0x1E597D8 Offset: 0x1E597D8 VA: 0x1E597D8
	public void UnlockBPSlotVFX() { }

	// RVA: 0x1E599A0 Offset: 0x1E599A0 VA: 0x1E599A0 Slot: 57
	protected virtual void UnlockMask() { }

	// RVA: 0x1E599FC Offset: 0x1E599FC VA: 0x1E599FC
	public void .ctor() { }

	// RVA: 0x1E59A84 Offset: 0x1E59A84 VA: 0x1E59A84
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1E59A8C Offset: 0x1E59A8C VA: 0x1E59A8C
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x1E59A94 Offset: 0x1E59A94 VA: 0x1E59A94
	public void <>iFixBaseProxy_OnUIDestory() { }
}
