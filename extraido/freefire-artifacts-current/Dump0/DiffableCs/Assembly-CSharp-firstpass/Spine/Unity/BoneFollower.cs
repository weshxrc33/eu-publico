// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine.Unity
[AddComponentMenu("Spine/BoneFollower")]
[HelpURL("")]
[ExecuteAlways]
public class BoneFollower : MonoBehaviour // TypeDefIndex: 41951
{

	// Fields
	public SkeletonRenderer skeletonRenderer; // 0x20
	[SpineBone("", "skeletonRenderer", true, false)]
	public string boneName; // 0x28
	public bool followXYPosition; // 0x30
	public bool followZPosition; // 0x31
	public bool followBoneRotation; // 0x32
	[Tooltip("Follows the skeleton's flip state by controlling this Transform's local scale.")]
	public bool followSkeletonFlip; // 0x33
	[Tooltip("Follows the target bone's local scale. BoneFollower cannot inherit world/skewed scale because of UnityEngine.Transform property limitations.")]
	public bool followLocalScale; // 0x34
	[Tooltip("Applies when 'Follow Skeleton Flip' is disabled but 'Follow Bone Rotation' is enabled. When flipping the skeleton by scaling its Transform, this follower's rotation is adjusted instead of its scale to follow the bone orientation. When one of the axes is flipped,  only one axis can be followed, either the X or the Y axis, which is selected here.")]
	public BoneFollower.AxisOrientation maintainedAxisOrientation; // 0x38
	[FormerlySerializedAs("resetOnAwake")]
	public bool initializeOnAwake; // 0x3C
	public bool valid; // 0x3D
	public Bone bone; // 0x40
	private Transform skeletonTransform; // 0x48
	private bool skeletonTransformIsParent; // 0x50

	// Properties
	public SkeletonRenderer SkeletonRenderer { get; set; }

	// Methods

	// RVA: 0x143F6BC Offset: 0x143F6BC VA: 0x143F6BC
	public SkeletonRenderer get_SkeletonRenderer() { }

	// RVA: 0x143F6C4 Offset: 0x143F6C4 VA: 0x143F6C4
	public void set_SkeletonRenderer(SkeletonRenderer value) { }

	// RVA: 0x143F9A8 Offset: 0x143F9A8 VA: 0x143F9A8
	public bool SetBone(string name) { }

	// RVA: 0x143FA20 Offset: 0x143FA20 VA: 0x143FA20
	public void Awake() { }

	// RVA: 0x143FA34 Offset: 0x143FA34 VA: 0x143FA34
	public void HandleRebuildRenderer(SkeletonRenderer skeletonRenderer) { }

	// RVA: 0x143F6EC Offset: 0x143F6EC VA: 0x143F6EC
	public void Initialize() { }

	// RVA: 0x143FCA4 Offset: 0x143FCA4 VA: 0x143FCA4
	private void OnDestroy() { }

	// RVA: 0x143FE08 Offset: 0x143FE08 VA: 0x143FE08
	public void LateUpdate() { }

	// RVA: 0x14403E4 Offset: 0x14403E4 VA: 0x14403E4
	public void .ctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public enum AxisOrientation // TypeDefIndex: 41950
{

	// Fields
	public int value__; // 0x0
	public const BoneFollower.AxisOrientation XAxis = 1;
	public const BoneFollower.AxisOrientation YAxis = 2;
}
