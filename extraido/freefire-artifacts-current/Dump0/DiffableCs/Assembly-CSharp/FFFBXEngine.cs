// Dll : Assembly-CSharp.dll
// Namespace: 
public class FFFBXEngine // TypeDefIndex: 408
{

	// Fields
	private static float threshold; // 0x0

	// Methods

	// RVA: 0x2AC1E6C Offset: 0x2AC1E6C VA: 0x2AC1E6C
	public static Mesh ParseBytesToMeshInEngine(byte[] content, out List<string> BoneList, int startIndex) { }

	// RVA: 0x2AC3528 Offset: 0x2AC3528 VA: 0x2AC3528
	public static Mesh ParseBytesToMesh(byte[] content, int startIndex) { }

	// RVA: 0x2AC4B54 Offset: 0x2AC4B54 VA: 0x2AC4B54
	private static bool CheckRange(byte[] content, int index, int needBytes, string field) { }

	// RVA: 0x2AC4E24 Offset: 0x2AC4E24 VA: 0x2AC4E24
	private static bool CheckCount(long count, int remainBytes, int elemBytes, string field) { }

	// RVA: 0x2AC1FB4 Offset: 0x2AC1FB4 VA: 0x2AC1FB4
	public static Mesh ParseBytesToMeshV2(byte[] content, out List<string> Bone, int startIndex) { }

	// RVA: 0x2AC5180 Offset: 0x2AC5180 VA: 0x2AC5180
	public static AnimationClip ParseBytesToAnimClipInEngine(byte[] content, bool legacyClip, out float length, out float start) { }

	// RVA: 0x2AC673C Offset: 0x2AC673C VA: 0x2AC673C
	public static AnimationClip ParseBytesToAnimClip(byte[] content, bool legacyClip, out float length, out float start) { }

	// RVA: 0x2AC5294 Offset: 0x2AC5294 VA: 0x2AC5294
	public static AnimationClip ParseBytesToAnimClipV2(byte[] content, bool legacyClip, out float length, out float start) { }

	// RVA: 0x2AC7FDC Offset: 0x2AC7FDC VA: 0x2AC7FDC
	private static void TrimCurveToRange(AnimationCurve curve, float start, float stop) { }

	// RVA: 0x2AC7A74 Offset: 0x2AC7A74 VA: 0x2AC7A74
	private static void UpdateCurveSmooth(ref AnimationCurve curve, float smoothfactor = 0) { }

	// RVA: 0x2AC82B8 Offset: 0x2AC82B8 VA: 0x2AC82B8
	public void .ctor() { }

	// RVA: 0x2AC82C0 Offset: 0x2AC82C0 VA: 0x2AC82C0
	private static void .cctor() { }
}
