// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudBigmapEventTimeNodeItemController : UIBaseController // TypeDefIndex: 21147
{

	// Fields
	private UIHudBigmapEventTimeNodeItemView m_View; // 0xB0
	private uint m_EventIconUIFXHolder; // 0xB8
	private ResourceID m_CurrentEventIconUIFX; // 0xBC
	private EUIHudBigmapEventTimeNodeType m_EventType; // 0xC0
	private uint m_OpenTime; // 0xC4
	private int m_LastCountdownSeconds; // 0xC8

	// Properties
	public uint OpenTime { get; }

	// Methods

	// RVA: 0x340D368 Offset: 0x340D368 VA: 0x340D368
	public uint get_OpenTime() { }

	// RVA: 0x340D874 Offset: 0x340D874 VA: 0x340D874
	public static ResourceID GetResourceID() { }

	// RVA: 0x340D928 Offset: 0x340D928 VA: 0x340D928 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x340BDCC Offset: 0x340BDCC VA: 0x340BDCC
	public void SetViewData(EUIHudBigmapEventTimeNodeType eventType, uint openTime, float maxTime, Vector3 progressStartPosition, Vector3 progressEndPosition) { }

	// RVA: 0x340D3C0 Offset: 0x340D3C0 VA: 0x340D3C0
	public void RefreshCountdown(float currentTime, bool visible) { }

	// RVA: 0x340E070 Offset: 0x340E070 VA: 0x340E070
	private void OnClick() { }

	// RVA: 0x340DBC4 Offset: 0x340DBC4 VA: 0x340DBC4
	private void RefreshEventIcon(EUIHudBigmapEventTimeNodeType eventType) { }

	// RVA: 0x340E1E0 Offset: 0x340E1E0 VA: 0x340E1E0
	private void ReleaseEventIconUIFX() { }

	// RVA: 0x340E308 Offset: 0x340E308 VA: 0x340E308 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x340E374 Offset: 0x340E374 VA: 0x340E374
	public void .ctor() { }

	// RVA: 0x340E42C Offset: 0x340E42C VA: 0x340E42C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x340E434 Offset: 0x340E434 VA: 0x340E434
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
