// Dll : Assembly-CSharp.dll
// Namespace: UMA
[Serializable]
public struct OptimizedBoneWeightV2 // TypeDefIndex: 1115
{

	// Fields
	public uint boneIndex; // 0x0
	public uint weight; // 0x4

	// Methods

	// RVA: 0x19AB81C Offset: 0x19AB81C VA: 0x19AB81C
	private static int FloatToByte(float x) { }

	// RVA: 0x19AB904 Offset: 0x19AB904 VA: 0x19AB904
	private static float ByteToFloat(uint x) { }

	// RVA: 0x19AB918 Offset: 0x19AB918 VA: 0x19AB918
	public static uint ConvertToUInt(float x, float y, float z, float w) { }

	// RVA: 0x19AB988 Offset: 0x19AB988 VA: 0x19AB988
	public static OptimizedBoneWeightV2 op_Implicit(BoneWeight sourceWeight) { }

	// RVA: 0x19ABA7C Offset: 0x19ABA7C VA: 0x19ABA7C
	public static OptimizedBoneWeightV2 op_Implicit(OptimizedBoneWeight sourceWeight) { }

	// RVA: 0x19ABBA0 Offset: 0x19ABBA0 VA: 0x19ABBA0
	public static BoneWeight op_Implicit(OptimizedBoneWeightV2 sourceWeight) { }

	// RVA: 0x19ABC88 Offset: 0x19ABC88 VA: 0x19ABC88
	public static BoneWeight[] Convert(OptimizedBoneWeightV2[] boneWeights) { }

	// RVA: 0x19ABD68 Offset: 0x19ABD68 VA: 0x19ABD68
	public static BoneWeight2 op_Implicit(OptimizedBoneWeightV2 sourceWeight) { }

	// RVA: 0x19ABE08 Offset: 0x19ABE08 VA: 0x19ABE08
	public static BoneWeight2[] ConvertBoneWeight2(OptimizedBoneWeightV2[] boneWeights) { }

	// RVA: 0x19ABFC8 Offset: 0x19ABFC8 VA: 0x19ABFC8
	public static OptimizedBoneWeightV2[] Convert(BoneWeight[] boneWeights) { }

	// RVA: 0x19AC0B8 Offset: 0x19AC0B8 VA: 0x19AC0B8
	public void TranslateBoneWeight2(ref BoneWeight2 dest, int[] boneMapping) { }

	// RVA: 0x19AC1D4 Offset: 0x19AC1D4 VA: 0x19AC1D4
	public void TranslateBoneWeight(ref BoneWeight dest, int[] boneMapping) { }

	// RVA: 0x19AC2CC Offset: 0x19AC2CC VA: 0x19AC2CC
	public void ExplicitTranslateBoneWeight2(ref BoneWeight2 dest, int[] boneMapping) { }

	// RVA: 0x19AC3A8 Offset: 0x19AC3A8 VA: 0x19AC3A8
	public void ExplicitTranslateBoneWeight(ref BoneWeight dest, int[] boneMapping) { }

	// RVA: 0x19AC4E0 Offset: 0x19AC4E0 VA: 0x19AC4E0
	public static OptimizedBoneWeightV2 UpdateBoneIndex(ref OptimizedBoneWeightV2 source, int[] indexMapping) { }
}
