// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIPrimeSetBirthdayController : UIPopupWindowController // TypeDefIndex: 18307
{

	// Fields
	private UIPrimeSetBirthdayView m_View; // 0xF0
	private UIPopMenuSmallControler m_PopMenuMonth; // 0xF8
	private UIPopMenuSmallControler m_PopMenuDay; // 0x100
	private static readonly Dictionary<int, string> m_DicMonthNames; // 0x0
	private int m_CurrentSelectedMonth; // 0x108
	private int m_CurrentSelectedDay; // 0x10C
	private List<PopMenuData> m_MonthDataList; // 0x110
	private List<PopMenuData> m_DayDataList; // 0x118
	private static readonly Dictionary<int, int> m_DicMonthDays; // 0x8

	// Methods

	// RVA: 0x270389C Offset: 0x270389C VA: 0x270389C
	public static ResourceID GetResourceID() { }

	// RVA: 0x2703948 Offset: 0x2703948 VA: 0x2703948 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x270444C Offset: 0x270444C VA: 0x270444C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2703BE8 Offset: 0x2703BE8 VA: 0x2703BE8
	private void SetViewData() { }

	// RVA: 0x2703E18 Offset: 0x2703E18 VA: 0x2703E18
	private void CreatePopMenus() { }

	// RVA: 0x27044B0 Offset: 0x27044B0 VA: 0x27044B0
	private void GenerateMonthMenuData() { }

	// RVA: 0x270496C Offset: 0x270496C VA: 0x270496C
	private void GenerateDayMenuData() { }

	// RVA: 0x2704C90 Offset: 0x2704C90 VA: 0x2704C90
	private void OnMonthSelected(object data) { }

	// RVA: 0x2704E08 Offset: 0x2704E08 VA: 0x2704E08
	private void OnDaySelected(object data) { }

	// RVA: 0x2704EDC Offset: 0x2704EDC VA: 0x2704EDC
	private void OnConfirmBtnClick() { }

	// RVA: 0x270512C Offset: 0x270512C VA: 0x270512C
	public void .ctor() { }

	// RVA: 0x27051E4 Offset: 0x27051E4 VA: 0x27051E4
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x27055E4 Offset: 0x27055E4 VA: 0x27055E4
	private void <OnConfirmBtnClick>b__18_0() { }

	// RVA: 0x2705678 Offset: 0x2705678 VA: 0x2705678
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2705680 Offset: 0x2705680 VA: 0x2705680
	public void <>iFixBaseProxy_OnUIDestory() { }
}
