// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine.Unity
[CreateAssetMenu(menuName = "Spine/Animation Reference Asset", order = 100)]
public class AnimationReferenceAsset : ScriptableObject, IHasSkeletonDataAsset // TypeDefIndex: 41934
{

	// Fields
	private const bool QuietSkeletonData = true;
	[SerializeField]
	protected SkeletonDataAsset skeletonDataAsset; // 0x18
	[SpineAnimation("", "", true, false)]
	[SerializeField]
	protected string animationName; // 0x20
	private Animation animation; // 0x28

	// Properties
	public SkeletonDataAsset SkeletonDataAsset { get; }
	public Animation Animation { get; }

	// Methods

	// RVA: 0x143B8B0 Offset: 0x143B8B0 VA: 0x143B8B0 Slot: 4
	public SkeletonDataAsset get_SkeletonDataAsset() { }

	// RVA: 0x143B8B8 Offset: 0x143B8B8 VA: 0x143B8B8
	public Animation get_Animation() { }

	// RVA: 0x143B8F4 Offset: 0x143B8F4 VA: 0x143B8F4
	public void Initialize() { }

	// RVA: 0x143C12C Offset: 0x143C12C VA: 0x143C12C
	public static Animation op_Implicit(AnimationReferenceAsset asset) { }

	// RVA: 0x143C174 Offset: 0x143C174 VA: 0x143C174
	public void .ctor() { }
}
