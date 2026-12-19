// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudAuroraInteractPopupController : UIBaseController // TypeDefIndex: 21115
{

	// Fields
	private UIHudAuroraInteractPopupView m_View; // 0xB0
	private uint m_DelayCall; // 0xB8
	private List<UIHudAuroraProgressPointView> points; // 0xC0
	private uint m_totalCount; // 0xC8

	// Methods

	// RVA: 0x33F2A5C Offset: 0x33F2A5C VA: 0x33F2A5C
	public void Init(uint totalCount, uint buffEcaId, string buffTitle) { }

	// RVA: 0x33F2E2C Offset: 0x33F2E2C VA: 0x33F2E2C
	public static ResourceID GetResourceID() { }

	// RVA: 0x33F2ED8 Offset: 0x33F2ED8 VA: 0x33F2ED8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x33F311C Offset: 0x33F311C VA: 0x33F311C
	public void SetData(float time, uint currentCount) { }

	// RVA: 0x33F3548 Offset: 0x33F3548 VA: 0x33F3548
	public void .ctor() { }

	// RVA: 0x33F3600 Offset: 0x33F3600 VA: 0x33F3600
	public void <>iFixBaseProxy_OnUIInit() { }
}
