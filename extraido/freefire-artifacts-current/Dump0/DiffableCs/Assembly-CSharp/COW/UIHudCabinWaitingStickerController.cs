// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudCabinWaitingStickerController : UIBaseController // TypeDefIndex: 16101
{

	// Fields
	private UIHudCabinWaitingStickerView m_View; // 0xB0
	private bool m_IsInCD; // 0xB8
	private float m_chatCD; // 0xBC
	private uint m_CheckCDDelayCallID; // 0xC0
	private HMGPJFPFGNN m_PlayerId; // 0xC8
	private readonly List<StickerSpriteView> m_StickerSpriteViewList; // 0xE0

	// Methods

	// RVA: 0x1C29168 Offset: 0x1C29168 VA: 0x1C29168
	public static ResourceID GetResourceID() { }

	// RVA: 0x1C2920C Offset: 0x1C2920C VA: 0x1C2920C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1C294E0 Offset: 0x1C294E0 VA: 0x1C294E0 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x1C2953C Offset: 0x1C2953C VA: 0x1C2953C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x1C29598 Offset: 0x1C29598 VA: 0x1C29598 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1C2965C Offset: 0x1C2965C VA: 0x1C2965C
	public void SetViewData(HMGPJFPFGNN playerID) { }

	// RVA: 0x1C29B00 Offset: 0x1C29B00 VA: 0x1C29B00
	private void OnStickerSpriteClick(UiChatStickerSpriteClickContext ctx) { }

	// RVA: 0x1C29DE8 Offset: 0x1C29DE8 VA: 0x1C29DE8
	private void StartMsgCDCheck() { }

	// RVA: 0x1C29F58 Offset: 0x1C29F58 VA: 0x1C29F58
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1C2A010 Offset: 0x1C2A010 VA: 0x1C2A010
	private void <StartMsgCDCheck>b__13_0() { }

	// RVA: 0x1C2A018 Offset: 0x1C2A018 VA: 0x1C2A018
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1C2A020 Offset: 0x1C2A020 VA: 0x1C2A020
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x1C2A028 Offset: 0x1C2A028 VA: 0x1C2A028
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x1C2A030 Offset: 0x1C2A030 VA: 0x1C2A030
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
