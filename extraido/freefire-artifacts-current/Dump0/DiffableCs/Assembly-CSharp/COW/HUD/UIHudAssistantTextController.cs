// Dll : Assembly-CSharp.dll
// Namespace: COW.HUD
[AddComponentMenu("")]
internal class UIHudAssistantTextController : UIBaseController // TypeDefIndex: 32179
{

	// Fields
	private UIHudAssistantTextView m_View; // 0xB0
	private const float SHOW_ASSISTANT_LINE_DURATION = 3;
	private uint m_delayCallID; // 0xB8

	// Methods

	// RVA: 0x5548340 Offset: 0x5548340 VA: 0x5548340
	public static ResourceID GetResourceID() { }

	// RVA: 0x55483EC Offset: 0x55483EC VA: 0x55483EC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x5548588 Offset: 0x5548588 VA: 0x5548588
	public void ShowLine(string name, string line) { }

	// RVA: 0x55487AC Offset: 0x55487AC VA: 0x55487AC
	private void HideUI() { }

	// RVA: 0x5548820 Offset: 0x5548820 VA: 0x5548820 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x55488E0 Offset: 0x55488E0 VA: 0x55488E0
	public void .ctor() { }

	// RVA: 0x5548968 Offset: 0x5548968 VA: 0x5548968
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x5548970 Offset: 0x5548970 VA: 0x5548970
	public void <>iFixBaseProxy_OnUIDestory() { }
}
