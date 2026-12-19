// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIDetailTipsWithProfileIconController : UIPopupWindowController // TypeDefIndex: 20360
{

	// Fields
	private UIDetailTipsWithProfileIconView m_View; // 0xF0
	private const float m_HeightSpace = 40;
	private UIRoot m_UIRoot; // 0xF8
	private List<UIDetailTipsProfileIconItemController> m_IconItems; // 0x100

	// Methods

	// RVA: 0x3048D64 Offset: 0x3048D64 VA: 0x3048D64
	public static ResourceID GetResourceID() { }

	// RVA: 0x3048E18 Offset: 0x3048E18 VA: 0x3048E18 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x30490AC Offset: 0x30490AC VA: 0x30490AC Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3049110 Offset: 0x3049110 VA: 0x3049110 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x304937C Offset: 0x304937C VA: 0x304937C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x30493E8 Offset: 0x30493E8 VA: 0x30493E8
	public void SetViewDataWithIcons(Vector3 itemPos, List<IconTextData> iconDataList, Vector3 LocalPosOffset) { }

	// RVA: 0x30498F0 Offset: 0x30498F0 VA: 0x30498F0
	private void SetupBGAnchors() { }

	// RVA: 0x304917C Offset: 0x304917C VA: 0x304917C
	private void ClearIcons() { }

	// RVA: 0x3049F58 Offset: 0x3049F58 VA: 0x3049F58
	private void SetPosition(Vector3 itemPos, Vector3 LocalPosOffset) { }

	// RVA: 0x304A1E4 Offset: 0x304A1E4 VA: 0x304A1E4
	private void OnMaskClick() { }

	// RVA: 0x304A248 Offset: 0x304A248 VA: 0x304A248
	public void .ctor() { }

	// RVA: 0x304A2D4 Offset: 0x304A2D4 VA: 0x304A2D4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x304A2DC Offset: 0x304A2DC VA: 0x304A2DC
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x304A2E4 Offset: 0x304A2E4 VA: 0x304A2E4
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x304A2EC Offset: 0x304A2EC VA: 0x304A2EC
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
