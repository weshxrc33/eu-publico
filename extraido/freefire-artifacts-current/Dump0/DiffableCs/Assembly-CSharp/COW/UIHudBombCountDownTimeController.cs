// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudBombCountDownTimeController : UIBaseController // TypeDefIndex: 27782
{

	// Fields
	private UIHudBombCountDownTimeView m_View; // 0xB0
	private uint m_BombExplodeTime; // 0xB8
	private StringBuilder m_Timer; // 0xC0
	private uint min; // 0xC8
	private uint sec; // 0xCC
	private ACPGEAIIJJM bombGame; // 0xD0
	private static string ZoneAStr; // 0x0
	private static string ZoneBStr; // 0x8

	// Methods

	// RVA: 0x4F69688 Offset: 0x4F69688 VA: 0x4F69688
	public static ResourceID GetResourceID() { }

	// RVA: 0x4F69734 Offset: 0x4F69734 VA: 0x4F69734 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x4F69B94 Offset: 0x4F69B94 VA: 0x4F69B94 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x4F69D58 Offset: 0x4F69D58 VA: 0x4F69D58
	private void OnBombSettingPhaseSync(UiHudStartnewphaseContext ctx) { }

	// RVA: 0x4F69E34 Offset: 0x4F69E34 VA: 0x4F69E34
	private void OnBombPlantTimeSync(uint id) { }

	// RVA: 0x4F69EB4 Offset: 0x4F69EB4 VA: 0x4F69EB4
	private void Update() { }

	// RVA: 0x4F6A8E4 Offset: 0x4F6A8E4 VA: 0x4F6A8E4
	public void .ctor() { }

	// RVA: 0x4F6A96C Offset: 0x4F6A96C VA: 0x4F6A96C
	private static void .cctor() { }

	// RVA: 0x4F6AA40 Offset: 0x4F6AA40 VA: 0x4F6AA40
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x4F6AA48 Offset: 0x4F6AA48 VA: 0x4F6AA48
	public void <>iFixBaseProxy_OnUIDestory() { }
}
