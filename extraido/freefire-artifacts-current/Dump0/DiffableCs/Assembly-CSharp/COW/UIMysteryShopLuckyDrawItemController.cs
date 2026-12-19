// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIMysteryShopLuckyDrawItemController : UIBaseController // TypeDefIndex: 18077
{

	// Fields
	private UIMysteryShopLuckyDrawItemView m_View; // 0xB0
	private uint m_StopDelayCall; // 0xB8

	// Methods

	// RVA: 0x26192C0 Offset: 0x26192C0 VA: 0x26192C0
	public static ResourceID GetResourceID() { }

	// RVA: 0x2619374 Offset: 0x2619374 VA: 0x2619374 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x261962C Offset: 0x261962C VA: 0x261962C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2619504 Offset: 0x2619504 VA: 0x2619504
	public void ResetView() { }

	[IDTag(1)]
	// RVA: 0x2619C88 Offset: 0x2619C88 VA: 0x2619C88
	public void PlayDrawing() { }

	[IDTag(0)]
	// RVA: 0x2619CEC Offset: 0x2619CEC VA: 0x2619CEC
	public void PlayDrawing(bool useSmallNumber) { }

	[IDTag(1)]
	// RVA: 0x2619FD0 Offset: 0x2619FD0 VA: 0x2619FD0
	public void PlayStop(uint discount, Action onFinished) { }

	[IDTag(0)]
	// RVA: 0x261A058 Offset: 0x261A058 VA: 0x261A058
	public void PlayStop(uint discount, Action onFinished, bool useSmallNumber) { }

	// RVA: 0x261A210 Offset: 0x261A210 VA: 0x261A210
	public void PlayStopWaiting() { }

	// RVA: 0x261A3DC Offset: 0x261A3DC VA: 0x261A3DC
	public void ShowResultInstant(uint discount, bool useSmallNumber) { }

	// RVA: 0x2619754 Offset: 0x2619754 VA: 0x2619754
	private void SetDrawingVFXActive(bool active) { }

	// RVA: 0x2619EF0 Offset: 0x2619EF0 VA: 0x2619EF0
	private void SetNumberMode(bool useSmallNumber) { }

	// RVA: 0x2619894 Offset: 0x2619894 VA: 0x2619894
	public void SetDiscount(uint discount) { }

	// RVA: 0x2619698 Offset: 0x2619698 VA: 0x2619698
	private void ClearStopDelayCall() { }

	// RVA: 0x261A590 Offset: 0x261A590 VA: 0x261A590
	public void .ctor() { }

	// RVA: 0x261A618 Offset: 0x261A618 VA: 0x261A618
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x261A620 Offset: 0x261A620 VA: 0x261A620
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass9_0 // TypeDefIndex: 18076
{

	// Fields
	public UIMysteryShopLuckyDrawItemController <>4__this; // 0x10
	public Action onFinished; // 0x18

	// Methods

	// RVA: 0x261A208 Offset: 0x261A208 VA: 0x261A208
	public void .ctor() { }

	// RVA: 0x261A628 Offset: 0x261A628 VA: 0x261A628
	internal void <PlayStop>b__0() { }
}
