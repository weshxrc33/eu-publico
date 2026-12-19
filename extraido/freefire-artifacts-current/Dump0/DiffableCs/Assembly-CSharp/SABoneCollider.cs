// Dll : Assembly-CSharp.dll
// Namespace: 
public class SABoneCollider : MonoBehaviour // TypeDefIndex: 635
{

	// Fields
	public SABoneColliderCommon.SABoneColliderProperty boneColliderProperty; // 0x20
	public string defaultName; // 0x28
	public SABoneColliderCommon.SABoneColliderProperty defaultBoneColliderProperty; // 0x30
	public SABoneColliderCommon.SABoneColliderProperty edittingBoneColliderProperty; // 0x38
	public bool modified; // 0x40
	public bool modifiedChildren; // 0x41
	public bool cleanupModified; // 0x42
	public bool isDebug; // 0x43

	// Properties
	public SABoneColliderCommon.BoneProperty boneProperty { get; }
	public SABoneColliderCommon.SplitProperty splitProperty { get; }
	public SAColliderBuilderCommon.ReducerProperty reducerProperty { get; }
	public SAColliderBuilderCommon.ColliderProperty colliderProperty { get; }
	public SAColliderBuilderCommon.RigidbodyProperty rigidbodyProperty { get; }
	public bool recursivery { get; }
	public bool modifyNameEnalbed { get; }

	// Methods

	// RVA: 0x62A61D8 Offset: 0x62A61D8 VA: 0x62A61D8
	public SABoneColliderCommon.BoneProperty get_boneProperty() { }

	// RVA: 0x62A61F0 Offset: 0x62A61F0 VA: 0x62A61F0
	public SABoneColliderCommon.SplitProperty get_splitProperty() { }

	// RVA: 0x62A6208 Offset: 0x62A6208 VA: 0x62A6208
	public SAColliderBuilderCommon.ReducerProperty get_reducerProperty() { }

	// RVA: 0x62A6220 Offset: 0x62A6220 VA: 0x62A6220
	public SAColliderBuilderCommon.ColliderProperty get_colliderProperty() { }

	// RVA: 0x62A6238 Offset: 0x62A6238 VA: 0x62A6238
	public SAColliderBuilderCommon.RigidbodyProperty get_rigidbodyProperty() { }

	// RVA: 0x62A6250 Offset: 0x62A6250 VA: 0x62A6250
	public bool get_recursivery() { }

	// RVA: 0x62A626C Offset: 0x62A626C VA: 0x62A626C
	public bool get_modifyNameEnalbed() { }

	// RVA: 0x62A6280 Offset: 0x62A6280 VA: 0x62A6280
	public void ChangeDefaultName(string defaultName) { }

	// RVA: 0x62A64FC Offset: 0x62A64FC VA: 0x62A64FC
	public void ChangeModified(bool modified) { }

	// RVA: 0x62A6570 Offset: 0x62A6570 VA: 0x62A6570
	public void ChangeModifiedChildren(bool modifiedChildren) { }

	// RVA: 0x62A65E4 Offset: 0x62A65E4 VA: 0x62A65E4
	public void ResetModified() { }

	// RVA: 0x62A6654 Offset: 0x62A6654 VA: 0x62A6654
	public void ResetModifyName() { }

	// RVA: 0x62A63C0 Offset: 0x62A63C0 VA: 0x62A63C0
	public string _ComputeModifyName() { }

	// RVA: 0x62A6314 Offset: 0x62A6314 VA: 0x62A6314
	public bool _IsModifyName() { }

	// RVA: 0x62A66B8 Offset: 0x62A66B8 VA: 0x62A66B8
	public void .ctor() { }
}
