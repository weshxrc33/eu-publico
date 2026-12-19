// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine.Unity.Playables
public abstract class SpinePlayableHandleBase : MonoBehaviour // TypeDefIndex: 42028
{

	// Fields
	[CompilerGenerated]
	private SpineEventDelegate AnimationEvents; // 0x20

	// Properties
	public abstract SkeletonData SkeletonData { get; }
	public abstract Skeleton Skeleton { get; }

	// Methods

	//  Slot: 4
	public abstract SkeletonData get_SkeletonData();

	//  Slot: 5
	public abstract Skeleton get_Skeleton();

	[CompilerGenerated]
	// RVA: 0x145DB94 Offset: 0x145DB94 VA: 0x145DB94
	public void add_AnimationEvents(SpineEventDelegate value) { }

	[CompilerGenerated]
	// RVA: 0x145DC38 Offset: 0x145DC38 VA: 0x145DC38
	public void remove_AnimationEvents(SpineEventDelegate value) { }

	// RVA: 0x145DCDC Offset: 0x145DCDC VA: 0x145DCDC
	protected void .ctor() { }
}
