// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHUDUGC_EmoteSlotController : UIEmoteSlotBaseItemController // TypeDefIndex: 19393
{

	// Fields
	[CompilerGenerated]
	private uint <Slot>k__BackingField; // 0xDC
	[CompilerGenerated]
	private UIHUDUGC_AvatarVaultController <Vault>k__BackingField; // 0xE0
	private UIHUDUGC_EmoteDragDropItem m_Drag; // 0xE8
	private bool m_IsRightSideSlot; // 0xF0

	// Properties
	public uint Slot { get; set; }
	public UIHUDUGC_AvatarVaultController Vault { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x2B97080 Offset: 0x2B97080 VA: 0x2B97080
	public uint get_Slot() { }

	[CompilerGenerated]
	// RVA: 0x2B97088 Offset: 0x2B97088 VA: 0x2B97088
	private void set_Slot(uint value) { }

	[CompilerGenerated]
	// RVA: 0x2B97090 Offset: 0x2B97090 VA: 0x2B97090
	public UIHUDUGC_AvatarVaultController get_Vault() { }

	[CompilerGenerated]
	// RVA: 0x2B97098 Offset: 0x2B97098 VA: 0x2B97098
	private void set_Vault(UIHUDUGC_AvatarVaultController value) { }

	// RVA: 0x2B970A0 Offset: 0x2B970A0 VA: 0x2B970A0
	public static ResourceID GetResourceID() { }

	// RVA: 0x2B9714C Offset: 0x2B9714C VA: 0x2B9714C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2B96978 Offset: 0x2B96978 VA: 0x2B96978
	public void SetRightSideSlot(bool isRightSideSlot) { }

	// RVA: 0x2B96B98 Offset: 0x2B96B98 VA: 0x2B96B98
	public void Refresh(UIHUDUGC_AvatarVaultController vault, uint slot, uint selected, uint selectedEmote, bool canEquip) { }

	// RVA: 0x2B9742C Offset: 0x2B9742C VA: 0x2B9742C
	private void OnSlotClick() { }

	// RVA: 0x2B97514 Offset: 0x2B97514 VA: 0x2B97514
	private void OnReplaceClick() { }

	// RVA: 0x2B93D20 Offset: 0x2B93D20 VA: 0x2B93D20
	public void .ctor() { }

	// RVA: 0x2B97584 Offset: 0x2B97584 VA: 0x2B97584
	public void <>iFixBaseProxy_OnUIInit() { }
}
