// Dll : Assembly-CSharp.dll
// Namespace: 
public class SABoneColliderCommon // TypeDefIndex: 623
{

	// Methods

	// RVA: 0x62A5208 Offset: 0x62A5208 VA: 0x62A5208
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum BoneWeightType // TypeDefIndex: 617
{

	// Fields
	public int value__; // 0x0
	public const SABoneColliderCommon.BoneWeightType Bone2 = 0;
	public const SABoneColliderCommon.BoneWeightType Bone4 = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum BoneTriangleExtent // TypeDefIndex: 618
{

	// Fields
	public int value__; // 0x0
	public const SABoneColliderCommon.BoneTriangleExtent Disable = 0;
	public const SABoneColliderCommon.BoneTriangleExtent Vertex2 = 1;
	public const SABoneColliderCommon.BoneTriangleExtent Vertex1 = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class BoneProperty // TypeDefIndex: 619
{

	// Fields
	public bool recursivery; // 0x10

	// Methods

	// RVA: 0x62A5210 Offset: 0x62A5210 VA: 0x62A5210
	public SABoneColliderCommon.BoneProperty ShallowCopy() { }

	// RVA: 0x62A5298 Offset: 0x62A5298 VA: 0x62A5298
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class SplitProperty // TypeDefIndex: 620
{

	// Fields
	public SABoneColliderCommon.BoneWeightType boneWeightType; // 0x10
	public int boneWeight2; // 0x14
	public int boneWeight3; // 0x18
	public int boneWeight4; // 0x1C
	public bool greaterBoneWeight; // 0x20
	public SABoneColliderCommon.BoneTriangleExtent boneTriangleExtent; // 0x24

	// Methods

	// RVA: 0x62A52A0 Offset: 0x62A52A0 VA: 0x62A52A0
	public SABoneColliderCommon.SplitProperty ShallowCopy() { }

	// RVA: 0x62A5328 Offset: 0x62A5328 VA: 0x62A5328
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class SABoneColliderProperty // TypeDefIndex: 621
{

	// Fields
	public SABoneColliderCommon.BoneProperty boneProperty; // 0x10
	public SABoneColliderCommon.SplitProperty splitProperty; // 0x18
	public SAColliderBuilderCommon.ReducerProperty reducerProperty; // 0x20
	public SAColliderBuilderCommon.ColliderProperty colliderProperty; // 0x28
	public SAColliderBuilderCommon.RigidbodyProperty rigidbodyProperty; // 0x30
	public bool modifyNameEnabled; // 0x38

	// Methods

	// RVA: 0x62A5350 Offset: 0x62A5350 VA: 0x62A5350
	public SABoneColliderCommon.SABoneColliderProperty Copy() { }

	// RVA: 0x62A5660 Offset: 0x62A5660 VA: 0x62A5660
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class SABoneColliderBuilderProperty // TypeDefIndex: 622
{

	// Fields
	public SABoneColliderCommon.SplitProperty splitProperty; // 0x10
	public SAColliderBuilderCommon.ReducerProperty reducerProperty; // 0x18
	public SAColliderBuilderCommon.ColliderProperty colliderProperty; // 0x20
	public SAColliderBuilderCommon.RigidbodyProperty rigidbodyProperty; // 0x28
	public bool modifyNameEnabled; // 0x30

	// Methods

	// RVA: 0x62A5AC8 Offset: 0x62A5AC8 VA: 0x62A5AC8
	public SABoneColliderCommon.SABoneColliderBuilderProperty Copy() { }

	// RVA: 0x62A5EB8 Offset: 0x62A5EB8 VA: 0x62A5EB8
	public SABoneColliderCommon.SABoneColliderProperty ToSABoneColliderProperty() { }

	// RVA: 0x62A5D54 Offset: 0x62A5D54 VA: 0x62A5D54
	public void .ctor() { }
}
