// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIMapOpenCountDownController : UIBaseController // TypeDefIndex: 22705
{

	// Fields
	private UIMapOpenCountDownView m_View; // 0xB0
	private UIModelMapOpeningInfo m_ModelMapOpeningInfo; // 0xB8
	private uint m_CountDown; // 0xC0
	private DateTime m_EndDate; // 0xC8

	// Methods

	// RVA: 0x3C1F104 Offset: 0x3C1F104 VA: 0x3C1F104
	public static ResourceID GetResourceID() { }

	// RVA: 0x3C1F1B0 Offset: 0x3C1F1B0 VA: 0x3C1F1B0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3C1F6A4 Offset: 0x3C1F6A4 VA: 0x3C1F6A4 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3C1F3C4 Offset: 0x3C1F3C4 VA: 0x3C1F3C4
	public void SetData(MapOpeningInfo mapInfo) { }

	// RVA: 0x3C1F92C Offset: 0x3C1F92C VA: 0x3C1F92C
	private void UpdateTime() { }

	// RVA: 0x3C1F76C Offset: 0x3C1F76C VA: 0x3C1F76C
	private void ShowTime(int days, int hours, int minutes, int seconds) { }

	// RVA: 0x3C1FAD4 Offset: 0x3C1FAD4 VA: 0x3C1FAD4
	public void .ctor() { }

	// RVA: 0x3C1FB5C Offset: 0x3C1FB5C VA: 0x3C1FB5C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3C1FB64 Offset: 0x3C1FB64 VA: 0x3C1FB64
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
