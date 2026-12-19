// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHUDUGC_EmoteDragDropItem : UIDragDropItem // TypeDefIndex: 19390
{

	// Fields
	[CompilerGenerated]
	private UIHUDUGC_AvatarVaultController <Vault>k__BackingField; // 0x138
	[CompilerGenerated]
	private uint <EmoteID>k__BackingField; // 0x140
	[CompilerGenerated]
	private uint <SourceSlot>k__BackingField; // 0x144
	private bool m_CancelingDrag; // 0x148
	private GameObject m_DragPanelRoot; // 0x150

	// Properties
	public UIHUDUGC_AvatarVaultController Vault { get; set; }
	public uint EmoteID { get; set; }
	public uint SourceSlot { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x2B94358 Offset: 0x2B94358 VA: 0x2B94358
	public UIHUDUGC_AvatarVaultController get_Vault() { }

	[CompilerGenerated]
	// RVA: 0x2B94360 Offset: 0x2B94360 VA: 0x2B94360
	private void set_Vault(UIHUDUGC_AvatarVaultController value) { }

	[CompilerGenerated]
	// RVA: 0x2B9436C Offset: 0x2B9436C VA: 0x2B9436C
	public uint get_EmoteID() { }

	[CompilerGenerated]
	// RVA: 0x2B94374 Offset: 0x2B94374 VA: 0x2B94374
	private void set_EmoteID(uint value) { }

	[CompilerGenerated]
	// RVA: 0x2B9437C Offset: 0x2B9437C VA: 0x2B9437C
	public uint get_SourceSlot() { }

	[CompilerGenerated]
	// RVA: 0x2B94384 Offset: 0x2B94384 VA: 0x2B94384
	private void set_SourceSlot(uint value) { }

	// RVA: 0x2B9438C Offset: 0x2B9438C VA: 0x2B9438C
	public void SetSource(UIHUDUGC_AvatarVaultController vault, uint slot, uint emoteID, bool canDrag) { }

	// RVA: 0x2B944C8 Offset: 0x2B944C8 VA: 0x2B944C8
	private void CancelCurrentDrag() { }

	// RVA: 0x2B945A0 Offset: 0x2B945A0 VA: 0x2B945A0
	public static UIHUDUGC_EmoteDragDropItem Replace(UINewVaultEmoteDragDropItem original) { }

	// RVA: 0x2B946A8 Offset: 0x2B946A8 VA: 0x2B946A8 Slot: 18
	protected override void OnDragDropStart() { }

	// RVA: 0x2B94CE0 Offset: 0x2B94CE0 VA: 0x2B94CE0 Slot: 19
	protected override void OnDragDropMove(Vector2 delta) { }

	// RVA: 0x2B94ADC Offset: 0x2B94ADC VA: 0x2B94ADC
	private bool TryCenterSlotDragOnPointer() { }

	// RVA: 0x2B94D84 Offset: 0x2B94D84 VA: 0x2B94D84 Slot: 20
	protected override void OnDragDropRelease(GameObject surface) { }

	// RVA: 0x2B950D4 Offset: 0x2B950D4 VA: 0x2B950D4 Slot: 6
	protected override void OnDisable() { }

	// RVA: 0x2B95140 Offset: 0x2B95140 VA: 0x2B95140 Slot: 21
	protected override void OnDragDropEnd() { }

	// RVA: 0x2B95300 Offset: 0x2B95300 VA: 0x2B95300
	public void .ctor() { }

	// RVA: 0x2B95388 Offset: 0x2B95388 VA: 0x2B95388
	public void <>iFixBaseProxy_OnDragDropStart() { }

	// RVA: 0x2B95390 Offset: 0x2B95390 VA: 0x2B95390
	public void <>iFixBaseProxy_OnDragDropMove(Vector2 P0) { }

	// RVA: 0x2B95398 Offset: 0x2B95398 VA: 0x2B95398
	public void <>iFixBaseProxy_OnDragDropRelease(GameObject P0) { }

	// RVA: 0x2B953A0 Offset: 0x2B953A0 VA: 0x2B953A0
	public void <>iFixBaseProxy_OnDisable() { }

	// RVA: 0x2B953A8 Offset: 0x2B953A8 VA: 0x2B953A8
	public void <>iFixBaseProxy_OnDragDropEnd() { }
}
