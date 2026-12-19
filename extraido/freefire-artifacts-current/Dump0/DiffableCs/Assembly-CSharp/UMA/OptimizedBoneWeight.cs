// Dll : Assembly-CSharp.dll
// Namespace: UMA
[Serializable]
public struct OptimizedBoneWeight // TypeDefIndex: 1116
{

	// Fields
	public uint boneIndex; // 0x0
	public uint weight01; // 0x4
	public uint weight23; // 0x8

	// Methods

	// RVA: 0x19AC51C Offset: 0x19AC51C VA: 0x19AC51C
	private static ushort FloatToUShort(float weight) { }

	// RVA: 0x19AC540 Offset: 0x19AC540 VA: 0x19AC540
	private static float ShortToFloat(ushort weight) { }

	// RVA: 0x19AC558 Offset: 0x19AC558 VA: 0x19AC558
	public static OptimizedBoneWeight op_Implicit(BoneWeight sourceWeight) { }

	// RVA: 0x19AC660 Offset: 0x19AC660 VA: 0x19AC660
	public static OptimizedBoneWeight op_Implicit(UMABoneWeight sourceWeight) { }

	// RVA: 0x19ABAA8 Offset: 0x19ABAA8 VA: 0x19ABAA8
	public static BoneWeight op_Implicit(OptimizedBoneWeight sourceWeight) { }

	// RVA: 0x19AC6C4 Offset: 0x19AC6C4 VA: 0x19AC6C4
	public static BoneWeight2 op_Implicit(OptimizedBoneWeight sourceWeight) { }

	// RVA: 0x19AC768 Offset: 0x19AC768 VA: 0x19AC768
	public void TranslateBoneWeight2(ref BoneWeight2 dest, int[] boneMapping) { }

	// RVA: 0x19AC888 Offset: 0x19AC888 VA: 0x19AC888
	public void TranslateBoneWeight(ref BoneWeight dest, int[] boneMapping) { }

	// RVA: 0x19AC988 Offset: 0x19AC988 VA: 0x19AC988
	public void ExplicitTranslateBoneWeight2(ref BoneWeight2 dest, int[] boneMapping) { }

	// RVA: 0x19ACA64 Offset: 0x19ACA64 VA: 0x19ACA64
	public void ExplicitTranslateBoneWeight(ref BoneWeight dest, int[] boneMapping) { }

	// RVA: 0x19ACB9C Offset: 0x19ACB9C VA: 0x19ACB9C
	public static OptimizedBoneWeight[] Convert(BoneWeight[] boneWeights) { }

	// RVA: 0x19ACC84 Offset: 0x19ACC84 VA: 0x19ACC84
	public static BoneWeight2[] ConvertBoneWeight2(OptimizedBoneWeight[] boneWeights) { }

	// RVA: 0x19ACE4C Offset: 0x19ACE4C VA: 0x19ACE4C
	public static BoneWeight[] Convert(OptimizedBoneWeight[] boneWeights) { }

	// RVA: 0x19ACF38 Offset: 0x19ACF38 VA: 0x19ACF38
	public static OptimizedBoneWeight UpdateBoneIndex(ref OptimizedBoneWeight source, int[] indexMapping) { }
}
