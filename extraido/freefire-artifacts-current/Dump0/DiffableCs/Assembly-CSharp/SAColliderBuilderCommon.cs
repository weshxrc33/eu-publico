// Dll : Assembly-CSharp.dll
// Namespace: 
public class SAColliderBuilderCommon // TypeDefIndex: 634
{

	// Methods

	// RVA: 0x62A6144 Offset: 0x62A6144 VA: 0x62A6144
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ShapeType // TypeDefIndex: 624
{

	// Fields
	public int value__; // 0x0
	public const SAColliderBuilderCommon.ShapeType None = 0;
	public const SAColliderBuilderCommon.ShapeType Mesh = 1;
	public const SAColliderBuilderCommon.ShapeType Box = 2;
	public const SAColliderBuilderCommon.ShapeType Capsule = 3;
	public const SAColliderBuilderCommon.ShapeType Sphere = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum FitType // TypeDefIndex: 625
{

	// Fields
	public int value__; // 0x0
	public const SAColliderBuilderCommon.FitType Outer = 0;
	public const SAColliderBuilderCommon.FitType Inner = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum MeshType // TypeDefIndex: 626
{

	// Fields
	public int value__; // 0x0
	public const SAColliderBuilderCommon.MeshType Raw = 0;
	public const SAColliderBuilderCommon.MeshType ConvexBoxes = 1;
	public const SAColliderBuilderCommon.MeshType ConvexHull = 2;
	public const SAColliderBuilderCommon.MeshType Box = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum SliceMode // TypeDefIndex: 627
{

	// Fields
	public int value__; // 0x0
	public const SAColliderBuilderCommon.SliceMode Auto = 0;
	public const SAColliderBuilderCommon.SliceMode X = 1;
	public const SAColliderBuilderCommon.SliceMode Y = 2;
	public const SAColliderBuilderCommon.SliceMode Z = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ElementType // TypeDefIndex: 628
{

	// Fields
	public int value__; // 0x0
	public const SAColliderBuilderCommon.ElementType X = 0;
	public const SAColliderBuilderCommon.ElementType XYZ = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public struct Bool3 // TypeDefIndex: 629
{

	// Fields
	public bool x; // 0x0
	public bool y; // 0x1
	public bool z; // 0x2

	// Methods

	// RVA: 0x62A6198 Offset: 0x62A6198 VA: 0x62A6198
	public void .ctor(bool x, bool y, bool z) { }

	// RVA: 0x62A61B8 Offset: 0x62A61B8 VA: 0x62A61B8
	public void SetValue(bool x, bool y, bool z) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ColliderToChild // TypeDefIndex: 630
{

	// Fields
	public int value__; // 0x0
	public const SAColliderBuilderCommon.ColliderToChild Auto = 0;
	public const SAColliderBuilderCommon.ColliderToChild On = 1;
	public const SAColliderBuilderCommon.ColliderToChild Off = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class ReducerProperty // TypeDefIndex: 631
{

	// Fields
	public SAColliderBuilderCommon.ShapeType shapeType; // 0x10
	public SAColliderBuilderCommon.FitType fitType; // 0x14
	public SAColliderBuilderCommon.MeshType meshType; // 0x18
	public int maxTriangles; // 0x1C
	public SAColliderBuilderCommon.SliceMode sliceMode; // 0x20
	public Vector3 scale; // 0x24
	public SAColliderBuilderCommon.ElementType scaleElementType; // 0x30
	public Vector3 minThickness; // 0x34
	public SAColliderBuilderCommon.ElementType minThicknessElementType; // 0x40
	public SAColliderBuilderCommon.Bool3 optimizeRotation; // 0x44
	public SAColliderBuilderCommon.ElementType optimizeRotationElementType; // 0x48
	public SAColliderBuilderCommon.ColliderToChild colliderToChild; // 0x4C
	public Vector3 offset; // 0x50
	public Vector3 thicknessA; // 0x5C
	public Vector3 thicknessB; // 0x68
	public bool viewAdvanced; // 0x74

	// Methods

	// RVA: 0x62A5804 Offset: 0x62A5804 VA: 0x62A5804
	public SAColliderBuilderCommon.ReducerProperty ShallowCopy() { }

	// RVA: 0x62A599C Offset: 0x62A599C VA: 0x62A599C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class ColliderProperty // TypeDefIndex: 632
{

	// Fields
	public bool convex; // 0x10
	public bool isTrigger; // 0x11
	public PhysicMaterial material; // 0x18
	public bool isCreateAsset; // 0x20

	// Methods

	// RVA: 0x62A588C Offset: 0x62A588C VA: 0x62A588C
	public SAColliderBuilderCommon.ColliderProperty ShallowCopy() { }

	// RVA: 0x62A5A90 Offset: 0x62A5A90 VA: 0x62A5A90
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class RigidbodyProperty // TypeDefIndex: 633
{

	// Fields
	public float mass; // 0x10
	public float drag; // 0x14
	public float angularDrag; // 0x18
	public bool isKinematic; // 0x1C
	public bool useGravity; // 0x1D
	public RigidbodyInterpolation interpolation; // 0x20
	public CollisionDetectionMode collisionDetectionMode; // 0x24
	public bool isCreate; // 0x28
	public bool viewAdvanced; // 0x29

	// Methods

	// RVA: 0x62A5914 Offset: 0x62A5914 VA: 0x62A5914
	public SAColliderBuilderCommon.RigidbodyProperty ShallowCopy() { }

	// RVA: 0x62A5AA0 Offset: 0x62A5AA0 VA: 0x62A5AA0
	public void .ctor() { }
}
