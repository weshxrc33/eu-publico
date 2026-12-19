// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine.Unity
[ExecuteAlways]
[RequireComponent]
[HelpURL("")]
public abstract class SkeletonUtilityConstraint : MonoBehaviour // TypeDefIndex: 41984
{

	// Fields
	protected SkeletonUtilityBone bone; // 0x20
	protected SkeletonUtility hierarchy; // 0x28

	// Methods

	// RVA: 0x1453640 Offset: 0x1453640 VA: 0x1453640 Slot: 4
	protected virtual void OnEnable() { }

	// RVA: 0x14536F8 Offset: 0x14536F8 VA: 0x14536F8 Slot: 5
	protected virtual void OnDisable() { }

	//  Slot: 6
	public abstract void DoUpdate();

	// RVA: 0x1453760 Offset: 0x1453760 VA: 0x1453760
	protected void .ctor() { }
}
