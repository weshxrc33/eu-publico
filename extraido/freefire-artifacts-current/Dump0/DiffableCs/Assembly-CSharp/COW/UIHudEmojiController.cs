// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudEmojiController : UIBaseController // TypeDefIndex: 21337
{

	// Fields
	private UIHudEmojiView m_View; // 0xB0
	private string m_LastEmojiName; // 0xB8
	private FDLBJMIPDDP m_LastSendType; // 0xC0
	private int m_LastTeammateIndex; // 0xC4
	private float m_ShowEmojiLength; // 0xC8
	private uint m_HideEmojiDelayCall; // 0xCC
	private string m_LastFriendObName; // 0xD0
	private Animation m_NewEmojiAnimation; // 0xD8
	private Animation m_FadeEmojiAnimation; // 0xE0
	private float m_LastReceiveTime; // 0xE8

	// Methods

	// RVA: 0x34E0A30 Offset: 0x34E0A30 VA: 0x34E0A30 Slot: 12
	public override bool RecyleDontDestroy() { }

	// RVA: 0x34E0BD4 Offset: 0x34E0BD4 VA: 0x34E0BD4
	public static bool DontDestroy() { }

	// RVA: 0x34E0A94 Offset: 0x34E0A94 VA: 0x34E0A94
	internal static bool IsLazyOpenForLowMemoryOr32Bit() { }

	// RVA: 0x34E0C24 Offset: 0x34E0C24 VA: 0x34E0C24 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x34E0DA0 Offset: 0x34E0DA0 VA: 0x34E0DA0 Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x34E109C Offset: 0x34E109C VA: 0x34E109C
	public static ResourceID GetResourceID() { }

	// RVA: 0x34E1148 Offset: 0x34E1148 VA: 0x34E1148 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x34E1264 Offset: 0x34E1264 VA: 0x34E1264
	private void OnReviveBubbleTipsShow() { }

	// RVA: 0x34E1414 Offset: 0x34E1414 VA: 0x34E1414
	private void RefreshGiftView(string friendObName) { }

	// RVA: 0x34E16E8 Offset: 0x34E16E8 VA: 0x34E16E8
	private void RefreshFadeGift() { }

	// RVA: 0x34E17C8 Offset: 0x34E17C8 VA: 0x34E17C8
	private void RefreshEmojiView(string resName, uint playerID, string friendObName) { }

	// RVA: 0x34E225C Offset: 0x34E225C VA: 0x34E225C
	private void OnReceiveEmoji(UiReceiveEmojiContext ctx) { }

	// RVA: 0x34E1F7C Offset: 0x34E1F7C VA: 0x34E1F7C
	private void RefershFadeEmoji() { }

	// RVA: 0x34E12C4 Offset: 0x34E12C4 VA: 0x34E12C4
	private void HideEmoji() { }

	// RVA: 0x34E24FC Offset: 0x34E24FC VA: 0x34E24FC
	public void .ctor() { }

	// RVA: 0x34E259C Offset: 0x34E259C VA: 0x34E259C
	public bool <>iFixBaseProxy_RecyleDontDestroy() { }

	// RVA: 0x34E25A4 Offset: 0x34E25A4 VA: 0x34E25A4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x34E25AC Offset: 0x34E25AC VA: 0x34E25AC
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x34E25B4 Offset: 0x34E25B4 VA: 0x34E25B4
	public void <>iFixBaseProxy_OnUIDestory() { }
}
