// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UINB2RESYSPeakDayItemController : UIBaseController, UITable2.IUITable2Item // TypeDefIndex: 15104
{

	// Fields
	private UINB2RESYSPeakDayItemView m_View; // 0xB0
	private UIModelActivity m_ModelActivity; // 0xB8
	private UIStandardItemMiniController m_ItemCtrl; // 0xC0
	private ClientActivityDesc m_Desc; // 0xC8
	private int m_Index; // 0xD0
	private bool m_IsActivityEnded; // 0xD4

	// Methods

	// RVA: 0x18661C4 Offset: 0x18661C4 VA: 0x18661C4
	public static ResourceID GetResourceID() { }

	// RVA: 0x1866270 Offset: 0x1866270 VA: 0x1866270 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1866558 Offset: 0x1866558 VA: 0x1866558 Slot: 56
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x1866CA4 Offset: 0x1866CA4 VA: 0x1866CA4 Slot: 57
	public void SetPosition(Vector2 position) { }

	// RVA: 0x1866D34 Offset: 0x1866D34 VA: 0x1866D34 Slot: 58
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x1866B10 Offset: 0x1866B10 VA: 0x1866B10
	public void RefreshView() { }

	// RVA: 0x1866E50 Offset: 0x1866E50 VA: 0x1866E50
	private void OnClickItem() { }

	// RVA: 0x1866FA4 Offset: 0x1866FA4 VA: 0x1866FA4
	private void LogClick(string posfix) { }

	// RVA: 0x1866960 Offset: 0x1866960 VA: 0x1866960
	private bool IsDataValid() { }

	// RVA: 0x1866A1C Offset: 0x1866A1C VA: 0x1866A1C
	private AwardDesc GetAward() { }

	// RVA: 0x1866DC4 Offset: 0x1866DC4 VA: 0x1866DC4
	private EActivity.State GetSubState() { }

	// RVA: 0x18670F8 Offset: 0x18670F8 VA: 0x18670F8
	public void .ctor() { }

	// RVA: 0x1867190 Offset: 0x1867190 VA: 0x1867190
	public void <>iFixBaseProxy_OnUIInit() { }
}
