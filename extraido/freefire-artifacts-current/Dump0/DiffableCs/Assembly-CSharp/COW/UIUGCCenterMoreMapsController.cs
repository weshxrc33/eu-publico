// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIUGCCenterMoreMapsController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 18905
{

	// Fields
	private UIUGCCenterMoreMapsView m_View; // 0xF0
	private UIModelSceneEdit m_Model; // 0xF8
	private WaterfallPoolData m_PoolData; // 0x100
	private bool m_Table2Init; // 0x108

	// Methods

	// RVA: 0x2946848 Offset: 0x2946848 VA: 0x2946848
	public static ResourceID GetResourceID() { }

	// RVA: 0x29468FC Offset: 0x29468FC VA: 0x29468FC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2946E60 Offset: 0x2946E60 VA: 0x2946E60
	public void SetViewData(WaterfallPoolData poolData) { }

	// RVA: 0x294732C Offset: 0x294732C VA: 0x294732C
	private void OnMaskClick() { }

	// RVA: 0x2946F80 Offset: 0x2946F80 VA: 0x2946F80
	private void InitWaterfall() { }

	// RVA: 0x2946D2C Offset: 0x2946D2C VA: 0x2946D2C
	private void InitTable2Templates() { }

	// RVA: 0x2947390 Offset: 0x2947390 VA: 0x2947390
	private void RefreshTable2Data() { }

	// RVA: 0x29482A4 Offset: 0x29482A4 VA: 0x29482A4
	private void RefreshTable2WaterfallData(List<WaterfallValidData> data) { }

	// RVA: 0x2947798 Offset: 0x2947798 VA: 0x2947798
	private int AddWaterfallPlaceholder(int index) { }

	// RVA: 0x29475F4 Offset: 0x29475F4 VA: 0x29475F4
	private string GetWaterfallLogInfo(int index) { }

	// RVA: 0x29479F4 Offset: 0x29479F4 VA: 0x29479F4
	private void CheckExposure() { }

	// RVA: 0x2948580 Offset: 0x2948580 VA: 0x2948580 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2948794 Offset: 0x2948794 VA: 0x2948794 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2948820 Offset: 0x2948820 VA: 0x2948820
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2948828 Offset: 0x2948828 VA: 0x2948828
	private bool <InitWaterfall>b__9_0(WorkshopCodeWithRankInfo temp) { }

	[CompilerGenerated]
	// RVA: 0x2948858 Offset: 0x2948858 VA: 0x2948858
	private UITable2.IUITable2Item <InitTable2Templates>b__10_0() { }

	[CompilerGenerated]
	// RVA: 0x2948928 Offset: 0x2948928 VA: 0x2948928
	private UITable2.IUITable2Item <InitTable2Templates>b__10_1() { }

	[CompilerGenerated]
	// RVA: 0x29489DC Offset: 0x29489DC VA: 0x29489DC
	private bool <CheckExposure>b__15_1(WorkshopCodeWithRankInfo temp) { }

	// RVA: 0x2948A0C Offset: 0x2948A0C VA: 0x2948A0C
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum TemplateType // TypeDefIndex: 18903
{

	// Fields
	public int value__; // 0x0
	public const UIUGCCenterMoreMapsController.TemplateType WaterfallItem = 0;
	public const UIUGCCenterMoreMapsController.TemplateType WaterfallPlaceholder = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 18904
{

	// Fields
	public static readonly UIUGCCenterMoreMapsController.<>c <>9; // 0x0
	public static Converter<WorkshopCodeWithRankInfo, string> <>9__9_1; // 0x8
	public static Converter<WorkshopCodeWithRankInfo, string> <>9__15_0; // 0x10

	// Methods

	// RVA: 0x2948A14 Offset: 0x2948A14 VA: 0x2948A14
	private static void .cctor() { }

	// RVA: 0x2948A78 Offset: 0x2948A78 VA: 0x2948A78
	public void .ctor() { }

	// RVA: 0x2948A80 Offset: 0x2948A80 VA: 0x2948A80
	internal string <InitWaterfall>b__9_1(WorkshopCodeWithRankInfo temp) { }

	// RVA: 0x2948A98 Offset: 0x2948A98 VA: 0x2948A98
	internal string <CheckExposure>b__15_0(WorkshopCodeWithRankInfo temp) { }
}
