// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHUDUGC_ObjectEntityAttributeEditItemController : UIEasyListItemController // TypeDefIndex: 19635
{

	// Fields
	private UIHUDUGC_ObjectEntityAttributeEditItemView m_View; // 0xC8
	private NEFHMBFIPBK m_AttributeItemData; // 0xD0
	private HKGAMAIHOJG m_EntityAttributeData; // 0xD8
	private UIPopMenuSmallControler m_AttributeTypeMenu; // 0xE0
	private UIPopMenuSmallControler m_BoolMenu; // 0xE8
	private Dictionary<int, Action> m_ValueTypeInitActions; // 0xF0
	private Dictionary<string, Action> m_TypeViewRefreshActions; // 0xF8
	private List<PopMenuData> m_TypeMenuDataList; // 0x100
	private List<PopMenuData> m_BoolMenuDataList; // 0x108
	private DCJIINBALOC m_CurTypeMenu; // 0x110
	private bool m_CurrentBoolValue; // 0x118
	public UIHUDUGC_ObjectEntityAttributeEditItemController.EditDel m_Redefine; // 0x120
	private int m_BaseDepth; // 0x128
	private const int m_OffsetDepth = 20;
	private int m_Index; // 0x12C
	private const string INPUT_NAME_EMPTY_TIP_KEY = "T_34_M_WS_ENTERNAME";
	private const string TRUE_KEY = "T_34_M_WS_TRUE";
	private const string FALSE_KEY = "T_34_M_WS_FALSE";

	// Methods

	// RVA: 0x2C8D61C Offset: 0x2C8D61C VA: 0x2C8D61C
	public static ResourceID GetResourceID() { }

	// RVA: 0x2C8D6C8 Offset: 0x2C8D6C8 VA: 0x2C8D6C8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2C8DC4C Offset: 0x2C8DC4C VA: 0x2C8DC4C
	private void BindActions() { }

	// RVA: 0x2C8E2E0 Offset: 0x2C8E2E0 VA: 0x2C8E2E0
	private void RegisterInitAction(int type, Action onSelectAction) { }

	// RVA: 0x2C8E394 Offset: 0x2C8E394 VA: 0x2C8E394
	private void RegisterRefreshAction(string type, Action onRefreshAction) { }

	// RVA: 0x2C8D34C Offset: 0x2C8D34C VA: 0x2C8D34C
	public void SetData(HKGAMAIHOJG data) { }

	// RVA: 0x2C8D3BC Offset: 0x2C8D3BC VA: 0x2C8D3BC
	public void SetBaseDepth(int depth) { }

	// RVA: 0x2C8E448 Offset: 0x2C8E448 VA: 0x2C8E448
	private void OnStandardValueUIInputSubmit() { }

	// RVA: 0x2C8E650 Offset: 0x2C8E650 VA: 0x2C8E650
	private void TrySetFloat(ref float field, string input, float defaultValue = 0) { }

	// RVA: 0x2C8E70C Offset: 0x2C8E70C VA: 0x2C8E70C
	private void OnVector2InputXSubmit() { }

	// RVA: 0x2C8E898 Offset: 0x2C8E898 VA: 0x2C8E898
	private void OnVector2InputYSubmit() { }

	// RVA: 0x2C8EA24 Offset: 0x2C8EA24 VA: 0x2C8EA24
	private void OnVector3InputXSubmit() { }

	// RVA: 0x2C8EBB0 Offset: 0x2C8EBB0 VA: 0x2C8EBB0
	private void OnVector3InputYSubmit() { }

	// RVA: 0x2C8ED3C Offset: 0x2C8ED3C VA: 0x2C8ED3C
	private void OnVector3InputZSubmit() { }

	// RVA: 0x2C8EEC8 Offset: 0x2C8EEC8 VA: 0x2C8EEC8
	private void OnNameInputSubmit() { }

	// RVA: 0x2C8F170 Offset: 0x2C8F170 VA: 0x2C8F170
	private void GenerateMenuData() { }

	// RVA: 0x2C8F2AC Offset: 0x2C8F2AC VA: 0x2C8F2AC
	private void AddTypeMenuData(DCJIINBALOC type) { }

	// RVA: 0x2C8F740 Offset: 0x2C8F740 VA: 0x2C8F740
	private void GenerateBoolMenuData() { }

	// RVA: 0x2C8FB10 Offset: 0x2C8FB10 VA: 0x2C8FB10
	private void OnMenuSelected(object obj) { }

	// RVA: 0x2C8FF20 Offset: 0x2C8FF20 VA: 0x2C8FF20
	private void OnBoolMenuSelected(object obj) { }

	// RVA: 0x2C90018 Offset: 0x2C90018 VA: 0x2C90018
	private void RefreshContainer() { }

	// RVA: 0x2C8FD28 Offset: 0x2C8FD28 VA: 0x2C8FD28
	private void RefreshView() { }

	// RVA: 0x2C902AC Offset: 0x2C902AC VA: 0x2C902AC
	private void OnClickDel() { }

	// RVA: 0x2C903F4 Offset: 0x2C903F4 VA: 0x2C903F4 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x2C8F4EC Offset: 0x2C8F4EC VA: 0x2C8F4EC
	private string GetKeyByValueType(DCJIINBALOC type) { }

	// RVA: 0x2C8E5D0 Offset: 0x2C8E5D0 VA: 0x2C8E5D0
	private void OnDataChange() { }

	// RVA: 0x2C90ABC Offset: 0x2C90ABC VA: 0x2C90ABC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2C90C1C Offset: 0x2C90C1C VA: 0x2C90C1C
	private void <BindActions>b__21_0() { }

	[CompilerGenerated]
	// RVA: 0x2C90C48 Offset: 0x2C90C48 VA: 0x2C90C48
	private void <BindActions>b__21_1() { }

	[CompilerGenerated]
	// RVA: 0x2C90C74 Offset: 0x2C90C74 VA: 0x2C90C74
	private void <BindActions>b__21_2() { }

	[CompilerGenerated]
	// RVA: 0x2C90CD4 Offset: 0x2C90CD4 VA: 0x2C90CD4
	private void <BindActions>b__21_3() { }

	[CompilerGenerated]
	// RVA: 0x2C90D04 Offset: 0x2C90D04 VA: 0x2C90D04
	private void <BindActions>b__21_4() { }

	[CompilerGenerated]
	// RVA: 0x2C90D64 Offset: 0x2C90D64 VA: 0x2C90D64
	private void <BindActions>b__21_5() { }

	[CompilerGenerated]
	// RVA: 0x2C90DC4 Offset: 0x2C90DC4 VA: 0x2C90DC4
	private void <BindActions>b__21_6() { }

	[CompilerGenerated]
	// RVA: 0x2C90DF0 Offset: 0x2C90DF0 VA: 0x2C90DF0
	private void <BindActions>b__21_7() { }

	[CompilerGenerated]
	// RVA: 0x2C90E70 Offset: 0x2C90E70 VA: 0x2C90E70
	private void <BindActions>b__21_8() { }

	[CompilerGenerated]
	// RVA: 0x2C90EF4 Offset: 0x2C90EF4 VA: 0x2C90EF4
	private void <BindActions>b__21_9() { }

	[CompilerGenerated]
	// RVA: 0x2C90F88 Offset: 0x2C90F88 VA: 0x2C90F88
	private void <BindActions>b__21_10() { }

	[CompilerGenerated]
	// RVA: 0x2C9101C Offset: 0x2C9101C VA: 0x2C9101C
	private void <BindActions>b__21_11() { }

	[CompilerGenerated]
	// RVA: 0x2C91090 Offset: 0x2C91090 VA: 0x2C91090
	private void <BindActions>b__21_13() { }

	[CompilerGenerated]
	// RVA: 0x2C91168 Offset: 0x2C91168 VA: 0x2C91168
	private void <BindActions>b__21_14() { }

	[CompilerGenerated]
	// RVA: 0x2C91240 Offset: 0x2C91240 VA: 0x2C91240
	private void <BindActions>b__21_15() { }

	[CompilerGenerated]
	// RVA: 0x2C91318 Offset: 0x2C91318 VA: 0x2C91318
	private void <BindActions>b__21_16() { }

	[CompilerGenerated]
	// RVA: 0x2C913D8 Offset: 0x2C913D8 VA: 0x2C913D8
	private void <BindActions>b__21_17() { }

	// RVA: 0x2C914EC Offset: 0x2C914EC VA: 0x2C914EC
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class EditDel : MulticastDelegate // TypeDefIndex: 19633
{

	// Methods

	// RVA: 0x2C8D2A8 Offset: 0x2C8D2A8 VA: 0x2C8D2A8
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x2C91564 Offset: 0x2C91564 VA: 0x2C91564 Slot: 13
	public virtual void Invoke(int index);

	// RVA: 0x2C91578 Offset: 0x2C91578 VA: 0x2C91578 Slot: 14
	public virtual IAsyncResult BeginInvoke(int index, AsyncCallback callback, object object);

	// RVA: 0x2C91634 Offset: 0x2C91634 VA: 0x2C91634 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 19634
{

	// Fields
	public static readonly UIHUDUGC_ObjectEntityAttributeEditItemController.<>c <>9; // 0x0
	public static Action <>9__21_12; // 0x8

	// Methods

	// RVA: 0x2C91640 Offset: 0x2C91640 VA: 0x2C91640
	private static void .cctor() { }

	// RVA: 0x2C916A4 Offset: 0x2C916A4 VA: 0x2C916A4
	public void .ctor() { }

	// RVA: 0x2C916AC Offset: 0x2C916AC VA: 0x2C916AC
	internal void <BindActions>b__21_12() { }
}
