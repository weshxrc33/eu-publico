// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIUGCCommentController : UIPopupWindowController // TypeDefIndex: 23657
{

	// Fields
	private int m_CommentChoice; // 0xF0
	private UIUGCCommentView m_View; // 0xF8
	private SceneEditSlotInfo m_Info; // 0x100
	private List<WorkshopCommentConfigData> m_SelectedCommentData; // 0x108
	private List<UIUGCCommentItemController> m_CachedPosCommentItemList; // 0x110
	private List<UIUGCCommentItemController> m_CachedNegCommentItemList; // 0x118
	private List<WorkshopCommentConfigData> m_PositiveDataList; // 0x120
	private List<WorkshopCommentConfigData> m_NegativeDataList; // 0x128
	private Dictionary<uint, uint> m_TagNumMap; // 0x130
	private bool m_Positive; // 0x138
	private EUGCScene m_Src; // 0x13C
	private ulong m_MatchID; // 0x140

	// Methods

	// RVA: 0x4073488 Offset: 0x4073488 VA: 0x4073488
	public static ResourceID GetResourceID() { }

	// RVA: 0x4073534 Offset: 0x4073534 VA: 0x4073534 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x40739C0 Offset: 0x40739C0 VA: 0x40739C0
	public void SetInfoData(SceneEditSlotInfo info, EUGCScene src, ulong match_id = 0) { }

	// RVA: 0x4074848 Offset: 0x4074848 VA: 0x4074848
	private uint GetLikeRate(uint id) { }

	// RVA: 0x4074408 Offset: 0x4074408 VA: 0x4074408
	private void InitToBeSelectedData() { }

	// RVA: 0x4074B8C Offset: 0x4074B8C VA: 0x4074B8C
	private void RefreshToBeSelectedData() { }

	// RVA: 0x4074FB0 Offset: 0x4074FB0 VA: 0x4074FB0
	private void OnItemSelected(WorkshopCommentConfigData config) { }

	// RVA: 0x40753B8 Offset: 0x40753B8 VA: 0x40753B8
	private void OnItemDeleted(WorkshopCommentConfigData config) { }

	// RVA: 0x40738B4 Offset: 0x40738B4 VA: 0x40738B4
	private void RefreshBtn() { }

	// RVA: 0x4075544 Offset: 0x4075544 VA: 0x4075544
	private void OnBtnConfirmClick() { }

	// RVA: 0x407587C Offset: 0x407587C VA: 0x407587C
	private void OnMaskClick() { }

	// RVA: 0x40758E0 Offset: 0x40758E0 VA: 0x40758E0
	public void .ctor() { }

	// RVA: 0x4075A88 Offset: 0x4075A88 VA: 0x4075A88
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 23651
{

	// Fields
	public static readonly UIUGCCommentController.<>c <>9; // 0x0
	public static Comparison<WorkshopCommentTag> <>9__14_0; // 0x8
	public static Func<WorkshopCommentConfigData, uint> <>9__21_0; // 0x10

	// Methods

	// RVA: 0x4075A90 Offset: 0x4075A90 VA: 0x4075A90
	private static void .cctor() { }

	// RVA: 0x4075AF4 Offset: 0x4075AF4 VA: 0x4075AF4
	public void .ctor() { }

	// RVA: 0x4075AFC Offset: 0x4075AFC VA: 0x4075AFC
	internal int <SetInfoData>b__14_0(WorkshopCommentTag a, WorkshopCommentTag b) { }

	// RVA: 0x4075BE8 Offset: 0x4075BE8 VA: 0x4075BE8
	internal uint <OnBtnConfirmClick>b__21_0(WorkshopCommentConfigData e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass14_0 // TypeDefIndex: 23652
{

	// Fields
	public List<WorkshopCommentTag> adjusted; // 0x10
	public int i; // 0x18
	public Predicate<WorkshopCommentConfigData> <>9__1; // 0x20
	public Predicate<WorkshopCommentConfigData> <>9__2; // 0x28

	// Methods

	// RVA: 0x4074400 Offset: 0x4074400 VA: 0x4074400
	public void .ctor() { }

	// RVA: 0x4075C00 Offset: 0x4075C00 VA: 0x4075C00
	internal bool <SetInfoData>b__1(WorkshopCommentConfigData e) { }

	// RVA: 0x4075C80 Offset: 0x4075C80 VA: 0x4075C80
	internal bool <SetInfoData>b__2(WorkshopCommentConfigData e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass17_0 // TypeDefIndex: 23653
{

	// Fields
	public int i; // 0x10
	public UIUGCCommentController <>4__this; // 0x18

	// Methods

	// RVA: 0x4074FA0 Offset: 0x4074FA0 VA: 0x4074FA0
	public void .ctor() { }

	// RVA: 0x4075D00 Offset: 0x4075D00 VA: 0x4075D00
	internal bool <RefreshToBeSelectedData>b__0(WorkshopCommentConfigData e) { }

	// RVA: 0x4075D88 Offset: 0x4075D88 VA: 0x4075D88
	internal bool <RefreshToBeSelectedData>b__1(WorkshopCommentConfigData e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass17_1 // TypeDefIndex: 23654
{

	// Fields
	public int i; // 0x10
	public UIUGCCommentController <>4__this; // 0x18

	// Methods

	// RVA: 0x4074FA8 Offset: 0x4074FA8 VA: 0x4074FA8
	public void .ctor() { }

	// RVA: 0x4075E30 Offset: 0x4075E30 VA: 0x4075E30
	internal bool <RefreshToBeSelectedData>b__2(WorkshopCommentConfigData e) { }

	// RVA: 0x4075EB8 Offset: 0x4075EB8 VA: 0x4075EB8
	internal bool <RefreshToBeSelectedData>b__3(WorkshopCommentConfigData e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass18_0 // TypeDefIndex: 23655
{

	// Fields
	public WorkshopCommentConfigData config; // 0x10

	// Methods

	// RVA: 0x40753B0 Offset: 0x40753B0 VA: 0x40753B0
	public void .ctor() { }

	// RVA: 0x4075F60 Offset: 0x4075F60 VA: 0x4075F60
	internal bool <OnItemSelected>b__0(WorkshopCommentConfigData e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass19_0 // TypeDefIndex: 23656
{

	// Fields
	public WorkshopCommentConfigData config; // 0x10

	// Methods

	// RVA: 0x407553C Offset: 0x407553C VA: 0x407553C
	public void .ctor() { }

	// RVA: 0x4075F90 Offset: 0x4075F90 VA: 0x4075F90
	internal bool <OnItemDeleted>b__0(WorkshopCommentConfigData e) { }
}
