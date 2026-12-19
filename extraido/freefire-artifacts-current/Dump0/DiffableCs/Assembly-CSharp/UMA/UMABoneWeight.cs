// Dll : Assembly-CSharp.dll
// Namespace: UMA
[Serializable]
public struct UMABoneWeight // TypeDefIndex: 1117
{

	// Fields
	public int boneIndex0; // 0x0
	public int boneIndex1; // 0x4
	public int boneIndex2; // 0x8
	public int boneIndex3; // 0xC
	public float weight0; // 0x10
	public float weight1; // 0x14
	public float weight2; // 0x18
	public float weight3; // 0x1C

	// Methods

	// RVA: 0x19ACF78 Offset: 0x19ACF78 VA: 0x19ACF78
	public static UMABoneWeight UpdateBoneIndex(ref UMABoneWeight source, int[] indexMapping) { }

	// RVA: 0x19AD15C Offset: 0x19AD15C VA: 0x19AD15C
	public static UMABoneWeight op_Implicit(BoneWeight sourceWeight) { }

	// RVA: 0x19AD224 Offset: 0x19AD224 VA: 0x19AD224
	public static BoneWeight op_Implicit(UMABoneWeight sourceWeight) { }

	// RVA: 0x19AD2DC Offset: 0x19AD2DC VA: 0x19AD2DC
	public static BoneWeight2 op_Implicit(UMABoneWeight sourceWeight) { }

	// RVA: 0x19AD360 Offset: 0x19AD360 VA: 0x19AD360
	public void TranslateBoneWeight2(ref BoneWeight2 dest, int[] boneMapping) { }

	// RVA: 0x19AD064 Offset: 0x19AD064 VA: 0x19AD064
	public void TranslateBoneWeight(ref BoneWeight dest, int[] boneMapping) { }

	// RVA: 0x19AD420 Offset: 0x19AD420 VA: 0x19AD420
	public static UMABoneWeight[] Convert(BoneWeight[] boneWeights) { }

	// RVA: 0x19AD600 Offset: 0x19AD600 VA: 0x19AD600
	public static BoneWeight[] Convert(UMABoneWeight[] boneWeights) { }

	// RVA: 0x19AD774 Offset: 0x19AD774 VA: 0x19AD774
	public static BoneWeight2[] ConvertBoneWeight2(UMABoneWeight[] boneWeights) { }
}
