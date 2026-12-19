// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine
public struct BoneMatrix // TypeDefIndex: 41927
{

	// Fields
	public float a; // 0x0
	public float b; // 0x4
	public float c; // 0x8
	public float d; // 0xC
	public float x; // 0x10
	public float y; // 0x14

	// Methods

	// RVA: 0x143A724 Offset: 0x143A724 VA: 0x143A724
	public static BoneMatrix CalculateSetupWorld(BoneData boneData) { }

	// RVA: 0x143A7C4 Offset: 0x143A7C4 VA: 0x143A7C4
	private static BoneMatrix GetInheritedInternal(BoneData boneData, BoneMatrix parentMatrix) { }

	// RVA: 0x143AE40 Offset: 0x143AE40 VA: 0x143AE40
	public void .ctor(BoneData boneData) { }

	// RVA: 0x143AF44 Offset: 0x143AF44 VA: 0x143AF44
	public void .ctor(Bone bone) { }

	// RVA: 0x143B048 Offset: 0x143B048 VA: 0x143B048
	public BoneMatrix TransformMatrix(BoneMatrix local) { }
}
