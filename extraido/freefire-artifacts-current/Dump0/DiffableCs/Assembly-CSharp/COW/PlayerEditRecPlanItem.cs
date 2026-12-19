// Dll : Assembly-CSharp.dll
// Namespace: COW
public class PlayerEditRecPlanItem // TypeDefIndex: 27829
{

	// Fields
	[CompilerGenerated]
	private RecommendPlanItem <RecommendPlan>k__BackingField; // 0x10
	public PlayerEditRecPlanItem.EPublishStatus PublishState; // 0x18
	public bool IsPublishedEditMode; // 0x1C

	// Properties
	public RecommendPlanItem RecommendPlan { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x4F9A62C Offset: 0x4F9A62C VA: 0x4F9A62C
	public RecommendPlanItem get_RecommendPlan() { }

	[CompilerGenerated]
	// RVA: 0x4F9A634 Offset: 0x4F9A634 VA: 0x4F9A634
	public void set_RecommendPlan(RecommendPlanItem value) { }

	// RVA: 0x4F9A63C Offset: 0x4F9A63C VA: 0x4F9A63C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EPublishStatus // TypeDefIndex: 27828
{

	// Fields
	public int value__; // 0x0
	public const PlayerEditRecPlanItem.EPublishStatus NoContent = 0;
	public const PlayerEditRecPlanItem.EPublishStatus Unpublished = 1;
	public const PlayerEditRecPlanItem.EPublishStatus Published = 2;
}
