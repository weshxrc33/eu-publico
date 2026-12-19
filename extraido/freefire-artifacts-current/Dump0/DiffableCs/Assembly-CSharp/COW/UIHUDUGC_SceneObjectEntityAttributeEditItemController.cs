// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHUDUGC_SceneObjectEntityAttributeEditItemController : UIEasyListItemController // TypeDefIndex: 19660
{

	// Fields
	private UIHUDUGC_SceneObjectEntityAttributeEditItemView m_View; // 0xC8
	private ODCPFJOCICM m_AttributeItemData; // 0xD0
	private List<PopMenuData> m_BoolMenuDataList; // 0xD8
	private UIPopMenuSmallControler m_BoolMenu; // 0xE0
	private bool m_CurrentBoolValue; // 0xE8
	private int m_Index; // 0xEC
	private string m_Type; // 0xF0
	private int m_BaseDepth; // 0xF8
	private Action m_TypeViewRefreshAction; // 0x100
	private const string TRUE_KEY = "T_34_M_WS_TRUE";
	private const string FALSE_KEY = "T_34_M_WS_FALSE";

	// Methods

	// RVA: 0x2CA55A4 Offset: 0x2CA55A4 VA: 0x2CA55A4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2CA5740 Offset: 0x2CA5740 VA: 0x2CA5740
	private void BindUIActionsOnEUGCTypeName(string typeName) { }

	// RVA: 0x2CA5C88 Offset: 0x2CA5C88 VA: 0x2CA5C88
	private void BindRefreshActionsOnEUGCTypeName(string typeName) { }

	// RVA: 0x2CA6100 Offset: 0x2CA6100 VA: 0x2CA6100
	private void TrySetFloat(ref float field, string input, float defaultValue = 0) { }

	// RVA: 0x2CA61BC Offset: 0x2CA61BC VA: 0x2CA61BC
	private void OnVector2InputXSubmit() { }

	// RVA: 0x2CA62E8 Offset: 0x2CA62E8 VA: 0x2CA62E8
	private void OnVector2InputYSubmit() { }

	// RVA: 0x2CA6414 Offset: 0x2CA6414 VA: 0x2CA6414
	private void OnVector3InputXSubmit() { }

	// RVA: 0x2CA6540 Offset: 0x2CA6540 VA: 0x2CA6540
	private void OnVector3InputYSubmit() { }

	// RVA: 0x2CA666C Offset: 0x2CA666C VA: 0x2CA666C
	private void OnVector3InputZSubmit() { }

	// RVA: 0x2CA6798 Offset: 0x2CA6798 VA: 0x2CA6798
	private void OnStandardValueUIInputSubmit() { }

	// RVA: 0x2CA6C4C Offset: 0x2CA6C4C VA: 0x2CA6C4C
	public static ResourceID GetResourceID() { }

	// RVA: 0x2CA6CF8 Offset: 0x2CA6CF8 VA: 0x2CA6CF8 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x2CA69CC Offset: 0x2CA69CC VA: 0x2CA69CC
	private string GetType(ODCPFJOCICM data) { }

	// RVA: 0x2CA4D10 Offset: 0x2CA4D10 VA: 0x2CA4D10
	public void SetEntityType(string type) { }

	// RVA: 0x2CA722C Offset: 0x2CA722C VA: 0x2CA722C
	private void GenerateBoolMenuData() { }

	// RVA: 0x2CA75FC Offset: 0x2CA75FC VA: 0x2CA75FC
	private void OnBoolMenuSelected(object obj) { }

	// RVA: 0x2CA4CA8 Offset: 0x2CA4CA8 VA: 0x2CA4CA8
	public void SetBaseDepth(int depth) { }

	// RVA: 0x2CA6E3C Offset: 0x2CA6E3C VA: 0x2CA6E3C
	private void RefreshView() { }

	// RVA: 0x2CA7708 Offset: 0x2CA7708 VA: 0x2CA7708
	private void RefreshContainer() { }

	// RVA: 0x2CA796C Offset: 0x2CA796C VA: 0x2CA796C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2CA79F8 Offset: 0x2CA79F8 VA: 0x2CA79F8
	private void <BindRefreshActionsOnEUGCTypeName>b__13_0() { }

	[CompilerGenerated]
	// RVA: 0x2CA7AA8 Offset: 0x2CA7AA8 VA: 0x2CA7AA8
	private void <BindRefreshActionsOnEUGCTypeName>b__13_1() { }

	[CompilerGenerated]
	// RVA: 0x2CA7B58 Offset: 0x2CA7B58 VA: 0x2CA7B58
	private void <BindRefreshActionsOnEUGCTypeName>b__13_2() { }

	[CompilerGenerated]
	// RVA: 0x2CA7BF4 Offset: 0x2CA7BF4 VA: 0x2CA7BF4
	private void <BindRefreshActionsOnEUGCTypeName>b__13_3() { }

	[CompilerGenerated]
	// RVA: 0x2CA7CF4 Offset: 0x2CA7CF4 VA: 0x2CA7CF4
	private void <BindRefreshActionsOnEUGCTypeName>b__13_4() { }

	[CompilerGenerated]
	// RVA: 0x2CA7DF4 Offset: 0x2CA7DF4 VA: 0x2CA7DF4
	private void <BindRefreshActionsOnEUGCTypeName>b__13_5() { }

	[CompilerGenerated]
	// RVA: 0x2CA7EF4 Offset: 0x2CA7EF4 VA: 0x2CA7EF4
	private void <BindRefreshActionsOnEUGCTypeName>b__13_6() { }

	[CompilerGenerated]
	// RVA: 0x2CA7FDC Offset: 0x2CA7FDC VA: 0x2CA7FDC
	private void <BindRefreshActionsOnEUGCTypeName>b__13_7() { }

	[CompilerGenerated]
	// RVA: 0x2CA8118 Offset: 0x2CA8118 VA: 0x2CA8118
	private void <BindRefreshActionsOnEUGCTypeName>b__13_8() { }

	// RVA: 0x2CA81A4 Offset: 0x2CA81A4 VA: 0x2CA81A4
	public void <>iFixBaseProxy_OnUIInit() { }
}
