// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class InjectFixManager // TypeDefIndex: 38819
{

	// Fields
	private static InjectFixManager instance; // 0x0
	public bool LoadPatchFailed; // 0x10
	private AssetBundle m_CodePathAB; // 0x18
	[CompilerGenerated]
	private InjectFixManager.ContentCheckError <ContentCheckErrorDetail>k__BackingField; // 0x20
	private static readonly byte[] PatchPublicKey; // 0x8
	private const int GgpBlockSize = 4096;
	private const int GgpHeaderSize = 44;
	private const uint GgpHeaderMagic = 278133622;

	// Properties
	public InjectFixManager.ContentCheckError ContentCheckErrorDetail { get; set; }
	public static bool IsContentCheckRequired { get; }
	public static InjectFixManager Instance { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x7163E7C Offset: 0x7163E7C VA: 0x7163E7C
	public InjectFixManager.ContentCheckError get_ContentCheckErrorDetail() { }

	[CompilerGenerated]
	// RVA: 0x7163E84 Offset: 0x7163E84 VA: 0x7163E84
	private void set_ContentCheckErrorDetail(InjectFixManager.ContentCheckError value) { }

	// RVA: 0x7163E8C Offset: 0x7163E8C VA: 0x7163E8C
	public static bool get_IsContentCheckRequired() { }

	// RVA: 0x7163E68 Offset: 0x7163E68 VA: 0x7163E68
	internal void RecordContentCheckError(InjectFixManager.ContentCheckError error) { }

	// RVA: 0x7163D84 Offset: 0x7163D84 VA: 0x7163D84
	public static InjectFixManager get_Instance() { }

	// RVA: 0x7163F18 Offset: 0x7163F18 VA: 0x7163F18
	public bool Support() { }

	// RVA: 0x7163F20 Offset: 0x7163F20 VA: 0x7163F20
	public void LoadPatch(ResourceID[] codePatchResIDs) { }

	// RVA: 0x71646C0 Offset: 0x71646C0 VA: 0x71646C0
	public void LoadPatch(string patchFileAb) { }

	// RVA: 0x7164CF8 Offset: 0x7164CF8 VA: 0x7164CF8
	public void LoadTestPatch() { }

	// RVA: 0x7164F5C Offset: 0x7164F5C VA: 0x7164F5C
	public void LoadTestPatch(byte[] patchBytes) { }

	// RVA: 0x71641C8 Offset: 0x71641C8 VA: 0x71641C8
	private void LoadPatchBytes(byte[] patchBytes) { }

	// RVA: 0x7165110 Offset: 0x7165110 VA: 0x7165110
	private void LoadGgpPatch(byte[] ggpBytes, bool verifySignature) { }

	// RVA: 0x7165064 Offset: 0x7165064 VA: 0x7165064
	private static bool IsGgpFile(byte[] data) { }

	// RVA: 0x7163F10 Offset: 0x7163F10 VA: 0x7163F10
	public void .ctor() { }

	// RVA: 0x71654B4 Offset: 0x71654B4 VA: 0x71654B4
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ContentCheckError // TypeDefIndex: 38817
{

	// Fields
	public int value__; // 0x0
	public const InjectFixManager.ContentCheckError None = 0;
	public const InjectFixManager.ContentCheckError Validation = 1;
	public const InjectFixManager.ContentCheckError IFixInternal = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass20_0 // TypeDefIndex: 38818
{

	// Fields
	public bool verifySignature; // 0x10
	public bool payloadVerified; // 0x11

	// Methods

	// RVA: 0x7165550 Offset: 0x7165550 VA: 0x7165550
	public void .ctor() { }

	// RVA: 0x7165558 Offset: 0x7165558 VA: 0x7165558
	internal int <LoadGgpPatch>b__0(long timestamp, byte[] signedData, byte[] signature) { }
}
