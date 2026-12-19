// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudPVEBossInfoController : UIBaseController // TypeDefIndex: 18377
{

	// Fields
	private const byte MAX_TURN_COUNT = 4;
	private UIHudPVEBossInfoView m_View; // 0xB0
	private uint m_delcayCall; // 0xB8

	// Methods

	// RVA: 0x2749C6C Offset: 0x2749C6C VA: 0x2749C6C
	public static ResourceID GetResourceID() { }

	// RVA: 0x2749D18 Offset: 0x2749D18 VA: 0x2749D18 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2749F94 Offset: 0x2749F94 VA: 0x2749F94 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x274A108 Offset: 0x274A108 VA: 0x274A108
	private void OnInWarningRegion(bool isInRegion) { }

	// RVA: 0x274A1A8 Offset: 0x274A1A8 VA: 0x274A1A8
	private void ShowWarningText(float delayTime, string text_content) { }

	// RVA: 0x274A334 Offset: 0x274A334 VA: 0x274A334
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x274A3BC Offset: 0x274A3BC VA: 0x274A3BC
	private void <ShowWarningText>b__7_0() { }

	// RVA: 0x274A3FC Offset: 0x274A3FC VA: 0x274A3FC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x274A404 Offset: 0x274A404 VA: 0x274A404
	public void <>iFixBaseProxy_OnUIDestory() { }
}
