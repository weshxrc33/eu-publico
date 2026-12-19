// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine.Unity
[AddComponentMenu("Spine/SkeletonUtilityBone")]
[HelpURL("")]
[ExecuteAlways]
public class SkeletonUtilityBone : MonoBehaviour // TypeDefIndex: 41983
{

	// Fields
	public string boneName; // 0x20
	public Transform parentReference; // 0x28
	public SkeletonUtilityBone.Mode mode; // 0x30
	public bool position; // 0x34
	public bool rotation; // 0x35
	public bool scale; // 0x36
	public bool zPosition; // 0x37
	[Range(0, 1)]
	public float overrideAlpha; // 0x38
	public SkeletonUtility hierarchy; // 0x40
	public Bone bone; // 0x48
	public bool transformLerpComplete; // 0x50
	public bool valid; // 0x51
	private Transform cachedTransform; // 0x58
	private Transform skeletonTransform; // 0x60
	private bool incompatibleTransformMode; // 0x68
	public static bool bEnableOnResetCallback; // 0x0
	private static bool bOnResetEnable; // 0x1

	// Properties
	public bool IncompatibleTransformMode { get; }

	// Methods

	// RVA: 0x1452F30 Offset: 0x1452F30 VA: 0x1452F30
	public bool get_IncompatibleTransformMode() { }

	// RVA: 0x1452F38 Offset: 0x1452F38 VA: 0x1452F38
	public static void SetOnResetEnable(bool bEnable) { }

	// RVA: 0x1452FC4 Offset: 0x1452FC4 VA: 0x1452FC4
	public static void SetEnableOnResetCallback(bool bEnable) { }

	// RVA: 0x14528D4 Offset: 0x14528D4 VA: 0x14528D4
	public void Reset() { }

	// RVA: 0x1453050 Offset: 0x1453050 VA: 0x1453050
	private void OnEnable() { }

	// RVA: 0x1451390 Offset: 0x1451390 VA: 0x1451390
	public void HandleOnReset() { }

	// RVA: 0x14532FC Offset: 0x14532FC VA: 0x14532FC
	private void OnDisable() { }

	// RVA: 0x1451694 Offset: 0x1451694 VA: 0x1451694
	public void DoUpdate(SkeletonUtilityBone.UpdatePhase phase) { }

	// RVA: 0x1453558 Offset: 0x1453558 VA: 0x1453558
	public static bool BoneTransformModeIncompatible(Bone bone) { }

	// RVA: 0x14535D8 Offset: 0x14535D8 VA: 0x14535D8
	public void .ctor() { }

	// RVA: 0x14535F0 Offset: 0x14535F0 VA: 0x14535F0
	private static void .cctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public enum Mode // TypeDefIndex: 41981
{

	// Fields
	public int value__; // 0x0
	public const SkeletonUtilityBone.Mode Follow = 0;
	public const SkeletonUtilityBone.Mode Override = 1;
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public enum UpdatePhase // TypeDefIndex: 41982
{

	// Fields
	public int value__; // 0x0
	public const SkeletonUtilityBone.UpdatePhase Local = 0;
	public const SkeletonUtilityBone.UpdatePhase World = 1;
	public const SkeletonUtilityBone.UpdatePhase Complete = 2;
}
