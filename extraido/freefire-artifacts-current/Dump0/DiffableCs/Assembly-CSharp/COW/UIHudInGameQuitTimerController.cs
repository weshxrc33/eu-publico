// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudInGameQuitTimerController : UIBaseController // TypeDefIndex: 21512
{

	// Fields
	private UIHudInGameQuitTimerView m_View; // 0xB0
	private float m_GameEndTimeMS; // 0xB8
	private bool m_IsEndTimeCome; // 0xBC
	private uint mSeconds; // 0xC0
	private StringBuilder m_Timer; // 0xC8
	private bool m_RoomClose; // 0xD0
	private float m_RoomCloseEndTimeMs; // 0xD4

	// Methods

	// RVA: 0x35F15E4 Offset: 0x35F15E4 VA: 0x35F15E4
	public static ResourceID GetResourceID() { }

	// RVA: 0x35F1690 Offset: 0x35F1690 VA: 0x35F1690 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x35F18A4 Offset: 0x35F18A4 VA: 0x35F18A4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x35F1908 Offset: 0x35F1908 VA: 0x35F1908
	public void StopCountDown() { }

	// RVA: 0x35F1A2C Offset: 0x35F1A2C VA: 0x35F1A2C
	public void OnEndTimeCome(uint value, bool isQuit) { }

	// RVA: 0x35F1C50 Offset: 0x35F1C50 VA: 0x35F1C50
	private bool ShouldSkipAfkTip() { }

	// RVA: 0x35F1D6C Offset: 0x35F1D6C VA: 0x35F1D6C
	private void Update() { }

	// RVA: 0x35F219C Offset: 0x35F219C VA: 0x35F219C
	public void .ctor() { }

	// RVA: 0x35F2224 Offset: 0x35F2224 VA: 0x35F2224
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x35F222C Offset: 0x35F222C VA: 0x35F222C
	public void <>iFixBaseProxy_OnUIDestory() { }
}
