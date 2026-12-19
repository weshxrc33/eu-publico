// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudCyberMushroomScanItemController : UIBaseController // TypeDefIndex: 21312
{

	// Fields
	private const float m_SelfVfxDiameter = 94;
	private const float m_EnemyVfxDiameter = 100;
	private VisualInstanceHolder m_SelfScanningBlueVfxHolder; // 0xB0
	private VisualInstanceHolder m_EnemyScanningRedVfxHolder; // 0xB8
	private UIHudCyberMushroomScanItemView m_View; // 0xC0
	private float m_VfxScale; // 0xC8
	private float m_ScanRadius; // 0xCC
	private float m_AllEndTime; // 0xD0
	private uint m_EndDelayCall; // 0xD4
	private uint m_ID; // 0xD8

	// Methods

	// RVA: 0x34C9884 Offset: 0x34C9884 VA: 0x34C9884
	public static ResourceID GetResourceID() { }

	// RVA: 0x34C9930 Offset: 0x34C9930 VA: 0x34C9930 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x34C9ACC Offset: 0x34C9ACC VA: 0x34C9ACC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x34C9BE0 Offset: 0x34C9BE0 VA: 0x34C9BE0
	public void SetData(float scale) { }

	// RVA: 0x34C9C54 Offset: 0x34C9C54 VA: 0x34C9C54
	public void SetInfo(uint id, bool isSelf, float TimeRemaining, float scanRadius) { }

	// RVA: 0x34CA2AC Offset: 0x34CA2AC VA: 0x34CA2AC
	public void OnEndTime() { }

	// RVA: 0x34CA1B0 Offset: 0x34CA1B0 VA: 0x34CA1B0
	private void SetVfxScale(float vfxDiameter) { }

	// RVA: 0x34CA38C Offset: 0x34CA38C VA: 0x34CA38C
	public void .ctor() { }

	// RVA: 0x34CA414 Offset: 0x34CA414 VA: 0x34CA414
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x34CA41C Offset: 0x34CA41C VA: 0x34CA41C
	public void <>iFixBaseProxy_OnUIDestory() { }
}
