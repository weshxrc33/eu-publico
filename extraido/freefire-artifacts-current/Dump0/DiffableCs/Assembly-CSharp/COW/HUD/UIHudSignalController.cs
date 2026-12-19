// Dll : Assembly-CSharp.dll
// Namespace: COW.HUD
[AddComponentMenu("")]
internal class UIHudSignalController : UIBaseController // TypeDefIndex: 32229
{

	// Fields
	private UIHudSignalView m_View; // 0xB0
	private float m_LastUpdateTime; // 0xB8
	private StringBuilder m_StringBuilder; // 0xC0
	private int mLastPing; // 0xC8
	private float m_FakePingRate; // 0xCC
	private bool m_HasSendNotHighPing; // 0xD0
	private float m_LastNotHighPingTime; // 0xD4
	private static readonly Color RED_COLOR; // 0x0
	private static readonly Color YELLOW_COLOR; // 0x10
	private int m_PingMax; // 0xD8
	private float pingTimer; // 0xDC
	private int pingSection; // 0xE0
	private int lastShowPing; // 0xE4

	// Methods

	// RVA: 0x55A0A0C Offset: 0x55A0A0C VA: 0x55A0A0C
	public static ResourceID GetResourceID() { }

	// RVA: 0x55A0AB8 Offset: 0x55A0AB8 VA: 0x55A0AB8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x55A1090 Offset: 0x55A1090 VA: 0x55A1090
	private void Update() { }

	// RVA: 0x55A1578 Offset: 0x55A1578 VA: 0x55A1578
	private int GetShowPingValue() { }

	// RVA: 0x55A18D8 Offset: 0x55A18D8 VA: 0x55A18D8
	private UIHudSignalController.PingValueState GetPingValueState(int pingValue) { }

	// RVA: 0x55A1CC8 Offset: 0x55A1CC8 VA: 0x55A1CC8
	private int getCurPintSection(int showPing) { }

	// RVA: 0x55A1C50 Offset: 0x55A1C50 VA: 0x55A1C50
	private float getCurPintTimer(int section) { }

	// RVA: 0x55A0F40 Offset: 0x55A0F40 VA: 0x55A0F40
	private string formatPingValue(int value) { }

	// RVA: 0x55A1A5C Offset: 0x55A1A5C VA: 0x55A1A5C
	private void UpdateAndSendNotHighPing(int pingValue) { }

	// RVA: 0x55A1D50 Offset: 0x55A1D50 VA: 0x55A1D50
	public void .ctor() { }

	// RVA: 0x55A1DD8 Offset: 0x55A1DD8 VA: 0x55A1DD8
	private static void .cctor() { }

	// RVA: 0x55A1E50 Offset: 0x55A1E50 VA: 0x55A1E50
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum PingValueState // TypeDefIndex: 32228
{

	// Fields
	public int value__; // 0x0
	public const UIHudSignalController.PingValueState Low = 0;
	public const UIHudSignalController.PingValueState Middle = 1;
	public const UIHudSignalController.PingValueState High = 2;
}
