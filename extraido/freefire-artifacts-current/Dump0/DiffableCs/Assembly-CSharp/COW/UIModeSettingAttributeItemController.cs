// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIModeSettingAttributeItemController : UIEasyListItemController // TypeDefIndex: 18564
{

	// Fields
	private UIModeSettingAttributeItemView m_View; // 0xC8
	private NEFHMBFIPBK m_AttributeItemData; // 0xD0
	private HKGAMAIHOJG m_EntityAttributeData; // 0xD8
	private UIPopMenuSmallControlerForScrollPanel m_AttributeTypeMenu; // 0xE0
	private UIPopMenuSmallControlerForScrollPanel m_BoolMenu; // 0xE8
	private List<PopMenuData> m_TypeMenuDataList; // 0xF0
	private Dictionary<int, Action> m_ValueTypeInitActions; // 0xF8
	private Dictionary<string, Action> m_TypeViewRefreshActions; // 0x100
	private List<PopMenuData> m_BoolMenuDataList; // 0x108
	private DCJIINBALOC m_CurTypeMenu; // 0x110
	private bool m_CurrentBoolValue; // 0x118
	private int m_BaseDepth; // 0x11C
	private int m_Width; // 0x120
	private const int m_OffsetDepth = 10;
	private int m_Index; // 0x124
	private const string INPUT_NAME_EMPTY_TIP_KEY = "T_34_M_WS_ENTERNAME";
	private const string INPUT_STRING_EMPTY_TIP_KEY = "T_34_M_WS_PLAESEENTERCONTENT";
	private const string TRUE_KEY = "T_34_M_WS_TRUE";
	private const string FALSE_KEY = "T_34_M_WS_FALSE";
	public UIModeSettingAttributeItemController.EditDel Redefine; // 0x128

	// Methods

	// RVA: 0x27FD2EC Offset: 0x27FD2EC VA: 0x27FD2EC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x27FD8C4 Offset: 0x27FD8C4 VA: 0x27FD8C4
	private void BindActions() { }

	// RVA: 0x27FE0C8 Offset: 0x27FE0C8 VA: 0x27FE0C8
	private void OnClickDel() { }

	// RVA: 0x27FE210 Offset: 0x27FE210 VA: 0x27FE210
	private void OnNameInputSubmit() { }

	// RVA: 0x27FE734 Offset: 0x27FE734 VA: 0x27FE734
	private void ResetNameInput() { }

	// RVA: 0x27FE900 Offset: 0x27FE900 VA: 0x27FE900
	private void OnStandardValueUIInputSubmit() { }

	// RVA: 0x27FEA88 Offset: 0x27FEA88 VA: 0x27FEA88
	private void TrySetFloat(ref float field, string input, float defaultValue = 0) { }

	// RVA: 0x27FEB44 Offset: 0x27FEB44 VA: 0x27FEB44
	private void OnVector2InputXSubmit() { }

	// RVA: 0x27FECD0 Offset: 0x27FECD0 VA: 0x27FECD0
	private void OnVector2InputYSubmit() { }

	// RVA: 0x27FEE5C Offset: 0x27FEE5C VA: 0x27FEE5C
	private void OnVector3InputXSubmit() { }

	// RVA: 0x27FEFE8 Offset: 0x27FEFE8 VA: 0x27FEFE8
	private void OnVector3InputYSubmit() { }

	// RVA: 0x27FF174 Offset: 0x27FF174 VA: 0x27FF174
	private void OnVector3InputZSubmit() { }

	// RVA: 0x27FF304 Offset: 0x27FF304 VA: 0x27FF304 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x27FFD78 Offset: 0x27FFD78 VA: 0x27FFD78
	private void GenerateMenuData() { }

	// RVA: 0x27FFEC0 Offset: 0x27FFEC0 VA: 0x27FFEC0
	private void AddTypeMenuData(DCJIINBALOC type) { }

	// RVA: 0x27FDF60 Offset: 0x27FDF60 VA: 0x27FDF60
	private void RegisterInitAction(int type, Action onSelectAction) { }

	// RVA: 0x27FE014 Offset: 0x27FE014 VA: 0x27FE014
	private void RegisterRefreshAction(string type, Action onRefreshAction) { }

	// RVA: 0x28000CC Offset: 0x28000CC VA: 0x28000CC
	private void GenerateBoolMenuData() { }

	// RVA: 0x27FF9B4 Offset: 0x27FF9B4 VA: 0x27FF9B4
	private string GetLabelByValueType(DCJIINBALOC type) { }

	// RVA: 0x280049C Offset: 0x280049C VA: 0x280049C
	private void OnMenuSelected(object obj) { }

	// RVA: 0x28008E8 Offset: 0x28008E8 VA: 0x28008E8
	private void OnBoolMenuSelected(object obj) { }

	// RVA: 0x27FCA4C Offset: 0x27FCA4C VA: 0x27FCA4C
	public void SetEntityAttribute(HKGAMAIHOJG data) { }

	// RVA: 0x27FCABC Offset: 0x27FCABC VA: 0x27FCABC
	public void SetDepth(int depth) { }

	// RVA: 0x27FCB24 Offset: 0x27FCB24 VA: 0x27FCB24
	public void SetWidth(int width) { }

	// RVA: 0x27FCBA4 Offset: 0x27FCBA4 VA: 0x27FCBA4
	public void SetScrollViewRoot(Transform root) { }

	// RVA: 0x28009E0 Offset: 0x28009E0 VA: 0x28009E0
	private void RefreshContainer() { }

	// RVA: 0x27FFAAC Offset: 0x27FFAAC VA: 0x27FFAAC
	private void RefreshView() { }

	// RVA: 0x2800CA4 Offset: 0x2800CA4 VA: 0x2800CA4
	public static ResourceID GetResourceID() { }

	// RVA: 0x2800D50 Offset: 0x2800D50 VA: 0x2800D50
	private void OnAutoSaveToggleClick() { }

	// RVA: 0x2801164 Offset: 0x2801164 VA: 0x2801164
	private bool IsPlayerComponent() { }

	// RVA: 0x2800FC0 Offset: 0x2800FC0 VA: 0x2800FC0
	private int GetCurrentAutoSaveCount() { }

	// RVA: 0x27FE880 Offset: 0x27FE880 VA: 0x27FE880
	private void OnDataChange() { }

	// RVA: 0x280124C Offset: 0x280124C VA: 0x280124C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x28013AC Offset: 0x28013AC VA: 0x28013AC
	private void <BindActions>b__22_0() { }

	[CompilerGenerated]
	// RVA: 0x28013D8 Offset: 0x28013D8 VA: 0x28013D8
	private void <BindActions>b__22_1() { }

	[CompilerGenerated]
	// RVA: 0x2801404 Offset: 0x2801404 VA: 0x2801404
	private void <BindActions>b__22_2() { }

	[CompilerGenerated]
	// RVA: 0x2801464 Offset: 0x2801464 VA: 0x2801464
	private void <BindActions>b__22_3() { }

	[CompilerGenerated]
	// RVA: 0x2801494 Offset: 0x2801494 VA: 0x2801494
	private void <BindActions>b__22_4() { }

	[CompilerGenerated]
	// RVA: 0x28014F4 Offset: 0x28014F4 VA: 0x28014F4
	private void <BindActions>b__22_5() { }

	[CompilerGenerated]
	// RVA: 0x2801554 Offset: 0x2801554 VA: 0x2801554
	private void <BindActions>b__22_6() { }

	[CompilerGenerated]
	// RVA: 0x2801580 Offset: 0x2801580 VA: 0x2801580
	private void <BindActions>b__22_7() { }

	[CompilerGenerated]
	// RVA: 0x28015AC Offset: 0x28015AC VA: 0x28015AC
	private void <BindActions>b__22_8() { }

	[CompilerGenerated]
	// RVA: 0x280162C Offset: 0x280162C VA: 0x280162C
	private void <BindActions>b__22_9() { }

	[CompilerGenerated]
	// RVA: 0x28016B0 Offset: 0x28016B0 VA: 0x28016B0
	private void <BindActions>b__22_10() { }

	[CompilerGenerated]
	// RVA: 0x280183C Offset: 0x280183C VA: 0x280183C
	private void <BindActions>b__22_11() { }

	[CompilerGenerated]
	// RVA: 0x28019C8 Offset: 0x28019C8 VA: 0x28019C8
	private void <BindActions>b__22_12() { }

	[CompilerGenerated]
	// RVA: 0x2801B64 Offset: 0x2801B64 VA: 0x2801B64
	private void <BindActions>b__22_13() { }

	[CompilerGenerated]
	// RVA: 0x2801BB8 Offset: 0x2801BB8 VA: 0x2801BB8
	private void <BindActions>b__22_14() { }

	[CompilerGenerated]
	// RVA: 0x2801D18 Offset: 0x2801D18 VA: 0x2801D18
	private void <BindActions>b__22_15() { }

	[CompilerGenerated]
	// RVA: 0x2801E78 Offset: 0x2801E78 VA: 0x2801E78
	private void <BindActions>b__22_16() { }

	[CompilerGenerated]
	// RVA: 0x2801FD8 Offset: 0x2801FD8 VA: 0x2801FD8
	private void <BindActions>b__22_17() { }

	[CompilerGenerated]
	// RVA: 0x2802148 Offset: 0x2802148 VA: 0x2802148
	private void <BindActions>b__22_18() { }

	[CompilerGenerated]
	// RVA: 0x28022A0 Offset: 0x28022A0 VA: 0x28022A0
	private void <BindActions>b__22_19() { }

	// RVA: 0x2802468 Offset: 0x2802468 VA: 0x2802468
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class EditDel : MulticastDelegate // TypeDefIndex: 18559
{

	// Methods

	// RVA: 0x28024E0 Offset: 0x28024E0 VA: 0x28024E0
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x2802584 Offset: 0x2802584 VA: 0x2802584 Slot: 13
	public virtual void Invoke(int index);

	// RVA: 0x2802598 Offset: 0x2802598 VA: 0x2802598 Slot: 14
	public virtual IAsyncResult BeginInvoke(int index, AsyncCallback callback, object object);

	// RVA: 0x2802654 Offset: 0x2802654 VA: 0x2802654 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass24_0 // TypeDefIndex: 18560
{

	// Fields
	public UIModeSettingAttributeItemController <>4__this; // 0x10
	public string name; // 0x18

	// Methods

	// RVA: 0x27FE72C Offset: 0x27FE72C VA: 0x27FE72C
	public void .ctor() { }

	// RVA: 0x2802660 Offset: 0x2802660 VA: 0x2802660
	internal void <OnNameInputSubmit>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass24_1 // TypeDefIndex: 18561
{

	// Fields
	public string originalName; // 0x10
	public UIModeSettingAttributeItemController.<>c__DisplayClass24_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x27FE878 Offset: 0x27FE878 VA: 0x27FE878
	public void .ctor() { }

	// RVA: 0x2802704 Offset: 0x2802704 VA: 0x2802704
	internal void <OnNameInputSubmit>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass40_0 // TypeDefIndex: 18562
{

	// Fields
	public UIModeSettingAttributeItemController <>4__this; // 0x10
	public DCJIINBALOC valueType; // 0x18

	// Methods

	// RVA: 0x28008D8 Offset: 0x28008D8 VA: 0x28008D8
	public void .ctor() { }

	// RVA: 0x2802744 Offset: 0x2802744 VA: 0x2802744
	internal void <OnMenuSelected>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass40_1 // TypeDefIndex: 18563
{

	// Fields
	public DCJIINBALOC originalType; // 0x10
	public UIModeSettingAttributeItemController.<>c__DisplayClass40_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x28008E0 Offset: 0x28008E0 VA: 0x28008E0
	public void .ctor() { }

	// RVA: 0x280290C Offset: 0x280290C VA: 0x280290C
	internal void <OnMenuSelected>b__1() { }
}
