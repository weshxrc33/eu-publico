// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UISceneEditReportController : UIPopupWindowController // TypeDefIndex: 18854
{

	// Fields
	public static readonly uint COMMONREPORT; // 0x0
	public static readonly uint OTHERREPORT; // 0x4
	private List<UISceneEditReportController.ReportToggleItem> m_CommonReportToggles; // 0xF0
	private List<UISceneEditReportController.ReportToggleItem> m_OtherReportToggles; // 0xF8
	private UISceneEditReportView m_View; // 0x100
	private string m_Code; // 0x108
	private EUGCScene m_Src; // 0x110
	private EUGCScene m_Map_Scene; // 0x114
	private UIModelSceneEdit m_Model; // 0x118

	// Methods

	// RVA: 0x291B21C Offset: 0x291B21C VA: 0x291B21C
	public static ResourceID GetResourceID() { }

	// RVA: 0x291B2C8 Offset: 0x291B2C8 VA: 0x291B2C8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x291BE14 Offset: 0x291BE14 VA: 0x291BE14
	public void SetUIData(string author, string name, string code, EUGCScene source, EUGCScene map_scene) { }

	// RVA: 0x291B6C4 Offset: 0x291B6C4 VA: 0x291B6C4
	private void InitToggles() { }

	// RVA: 0x291BFCC Offset: 0x291BFCC VA: 0x291BFCC
	private void OnToggleSelected(UISceneEditReportController.ReportToggleItem item) { }

	// RVA: 0x291C1D0 Offset: 0x291C1D0 VA: 0x291C1D0
	private void OnBtnConfirmClick() { }

	// RVA: 0x291CAA0 Offset: 0x291CAA0 VA: 0x291CAA0
	private void OnReportFinished() { }

	// RVA: 0x291CB6C Offset: 0x291CB6C VA: 0x291CB6C
	public void .ctor() { }

	// RVA: 0x291CC1C Offset: 0x291CC1C VA: 0x291CC1C
	private static void .cctor() { }

	// RVA: 0x291CC70 Offset: 0x291CC70 VA: 0x291CC70
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class ReportToggleItem // TypeDefIndex: 18851
{

	// Fields
	public UICheckboxButton Toggle; // 0x10
	public WorkshopReportConfig WorkshopReportConfig; // 0x18

	// Methods

	// RVA: 0x291BF84 Offset: 0x291BF84 VA: 0x291BF84
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum ReportReason // TypeDefIndex: 18852
{

	// Fields
	public int value__; // 0x0
	public const UISceneEditReportController.ReportReason Nickname = 1;
	public const UISceneEditReportController.ReportReason Violence = 2;
	public const UISceneEditReportController.ReportReason AD = 3;
	public const UISceneEditReportController.ReportReason Other = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass14_0 // TypeDefIndex: 18853
{

	// Fields
	public UISceneEditReportController.ReportToggleItem item; // 0x10
	public UISceneEditReportController <>4__this; // 0x18

	// Methods

	// RVA: 0x291BF7C Offset: 0x291BF7C VA: 0x291BF7C
	public void .ctor() { }

	// RVA: 0x291CC78 Offset: 0x291CC78 VA: 0x291CC78
	internal void <InitToggles>b__0() { }
}
