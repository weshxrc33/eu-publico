// Dll : Assembly-CSharp.dll
// Namespace: COW
public class WorkshopCommentDataManager : SingletonModule<WorkshopCommentDataManager> // TypeDefIndex: 12079
{

	// Fields
	private List<WorkshopCommentConfigData> m_PositiveList; // 0x18
	private List<WorkshopCommentConfigData> m_NegativeList; // 0x20

	// Methods

	// RVA: 0x51A9294 Offset: 0x51A9294 VA: 0x51A9294 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x51A979C Offset: 0x51A979C VA: 0x51A979C
	public List<WorkshopCommentConfigData> GetPositiveCommentDataList() { }

	// RVA: 0x51A97F4 Offset: 0x51A97F4 VA: 0x51A97F4
	public List<WorkshopCommentConfigData> GetNegativeCommentDataList() { }

	// RVA: 0x51A984C Offset: 0x51A984C VA: 0x51A984C
	public WorkshopCommentConfigData GetWorkshopCommentDataById(uint id) { }

	// RVA: 0x51A99D8 Offset: 0x51A99D8 VA: 0x51A99D8 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x51A9AAC Offset: 0x51A9AAC VA: 0x51A9AAC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 12077
{

	// Fields
	public static readonly WorkshopCommentDataManager.<>c <>9; // 0x0
	public static Comparison<WorkshopCommentConfigData> <>9__2_0; // 0x8
	public static Comparison<WorkshopCommentConfigData> <>9__2_1; // 0x10

	// Methods

	// RVA: 0x51A9B78 Offset: 0x51A9B78 VA: 0x51A9B78
	private static void .cctor() { }

	// RVA: 0x51A9BDC Offset: 0x51A9BDC VA: 0x51A9BDC
	public void .ctor() { }

	// RVA: 0x51A9BE4 Offset: 0x51A9BE4 VA: 0x51A9BE4
	internal int <OnInit>b__2_0(WorkshopCommentConfigData a, WorkshopCommentConfigData b) { }

	// RVA: 0x51A9C10 Offset: 0x51A9C10 VA: 0x51A9C10
	internal int <OnInit>b__2_1(WorkshopCommentConfigData a, WorkshopCommentConfigData b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass5_0 // TypeDefIndex: 12078
{

	// Fields
	public uint id; // 0x10

	// Methods

	// RVA: 0x51A99D0 Offset: 0x51A99D0 VA: 0x51A99D0
	public void .ctor() { }

	// RVA: 0x51A9C3C Offset: 0x51A9C3C VA: 0x51A9C3C
	internal bool <GetWorkshopCommentDataById>b__0(WorkshopCommentConfigData e) { }

	// RVA: 0x51A9C60 Offset: 0x51A9C60 VA: 0x51A9C60
	internal bool <GetWorkshopCommentDataById>b__1(WorkshopCommentConfigData e) { }
}
