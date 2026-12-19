// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudPartyNPCChatBubbleController : UIHudNameBaseController // TypeDefIndex: 18159
{

	// Fields
	private UIHudPartyNPCChatBubbleView m_View; // 0x108
	private NetworkAIPawn_NPC m_NPCOwner; // 0x110
	private uint m_HideDelayCall; // 0x118

	// Methods

	// RVA: 0x2666AB0 Offset: 0x2666AB0 VA: 0x2666AB0
	public static ResourceID GetResourceID() { }

	// RVA: 0x2666B5C Offset: 0x2666B5C VA: 0x2666B5C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2666D04 Offset: 0x2666D04 VA: 0x2666D04
	public void SetOwner(NetworkAIPawn_NPC npc) { }

	// RVA: 0x2666D74 Offset: 0x2666D74 VA: 0x2666D74
	public void SetChatMessage(string message, float duration) { }

	// RVA: 0x2666F30 Offset: 0x2666F30 VA: 0x2666F30 Slot: 56
	protected override Vector3 TargetPosition() { }

	// RVA: 0x2667058 Offset: 0x2667058 VA: 0x2667058 Slot: 57
	protected override bool NeedAutoScaleByDistance() { }

	// RVA: 0x26670B8 Offset: 0x26670B8 VA: 0x26670B8 Slot: 58
	protected override bool NeedKeepInScreen() { }

	// RVA: 0x2667114 Offset: 0x2667114 VA: 0x2667114 Slot: 59
	protected override bool NeedUpdatePosition() { }

	// RVA: 0x2667174 Offset: 0x2667174 VA: 0x2667174
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x266717C Offset: 0x266717C VA: 0x266717C
	private void <SetChatMessage>b__6_0() { }

	// RVA: 0x26671B8 Offset: 0x26671B8 VA: 0x26671B8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x26671C0 Offset: 0x26671C0 VA: 0x26671C0
	public Vector3 <>iFixBaseProxy_TargetPosition() { }

	// RVA: 0x26671C8 Offset: 0x26671C8 VA: 0x26671C8
	public bool <>iFixBaseProxy_NeedAutoScaleByDistance() { }

	// RVA: 0x26671D0 Offset: 0x26671D0 VA: 0x26671D0
	public bool <>iFixBaseProxy_NeedKeepInScreen() { }

	// RVA: 0x26671D8 Offset: 0x26671D8 VA: 0x26671D8
	public bool <>iFixBaseProxy_NeedUpdatePosition() { }
}
