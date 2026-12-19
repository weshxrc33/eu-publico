// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudReporteeItemController : UIBaseController // TypeDefIndex: 21905
{

	// Fields
	private CandidateReporteeData m_Data; // 0xB0
	private Action<CandidateReporteeData> m_ClickCB; // 0xB8
	private float m_NamePosY; // 0xC0
	private UIHudReporteeItemView m_View; // 0xC8

	// Methods

	// RVA: 0x384CB00 Offset: 0x384CB00 VA: 0x384CB00
	public static ResourceID GetResourceID() { }

	// RVA: 0x384CBB4 Offset: 0x384CBB4 VA: 0x384CBB4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x384CE14 Offset: 0x384CE14 VA: 0x384CE14
	private void OnBtnClick() { }

	// RVA: 0x384AED4 Offset: 0x384AED4 VA: 0x384AED4
	public void SetViewData(CandidateReporteeData data, Action<CandidateReporteeData> clickCB, ulong uid, string playerName, CandidateReporteeType type) { }

	// RVA: 0x384B370 Offset: 0x384B370 VA: 0x384B370
	public void SetSelected(ulong uid) { }

	// RVA: 0x384CE94 Offset: 0x384CE94 VA: 0x384CE94
	private void ChangeNamePos(float posY) { }

	// RVA: 0x384CF60 Offset: 0x384CF60 VA: 0x384CF60
	public void .ctor() { }

	// RVA: 0x384CFE8 Offset: 0x384CFE8 VA: 0x384CFE8
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EReporteeUIType // TypeDefIndex: 21904
{

	// Fields
	public int value__; // 0x0
	public const UIHudReporteeItemController.EReporteeUIType Killer = 0;
	public const UIHudReporteeItemController.EReporteeUIType Damager = 1;
	public const UIHudReporteeItemController.EReporteeUIType TeamMate = 2;
}
