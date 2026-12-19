// Dll : Assembly-CSharp.dll
// Namespace: COW
public class BlendShapeDataLoadControl : MonoBehaviour // TypeDefIndex: 32097
{

	// Fields
	private const string LogTag = "[BlendShapeCompress] BlendShapeDataLoadControl: ";
	private const string InstanceSuffix = " Instance";
	private const int MaxInstanceSuffixes = 4;
	public SkinnedMeshRenderer[] BlendShapeRenderers; // 0x20
	public string[] BlendShapeMeshNames; // 0x28
	public TextAsset[] BlendShapeDatas; // 0x30
	private static readonly HashSet<long> s_FailedPairs; // 0x0
	private static readonly HashSet<int> s_MissingDataMeshes; // 0x8
	private static readonly List<TextAsset> s_UsedDatas; // 0x10
	private static bool s_LoggedDisabled; // 0x18
	private static readonly ConditionalWeakTable<TextAsset, BlendShapeDataLoadControl.InstanceIdBox> s_UnloadedDataIds; // 0x20

	// Methods

	// RVA: 0x5519A90 Offset: 0x5519A90 VA: 0x5519A90
	public void OnEnable() { }

	// RVA: 0x5519AF0 Offset: 0x5519AF0 VA: 0x5519AF0
	private void ApplyBlendShapesCompressed() { }

	// RVA: 0x551A404 Offset: 0x551A404 VA: 0x551A404
	private static bool IsInjected(Mesh mesh) { }

	[IDTag(1)]
	// RVA: 0x551A834 Offset: 0x551A834 VA: 0x551A834
	private static bool Inject(Mesh mesh, TextAsset data, out int size, out string error) { }

	[IDTag(0)]
	// RVA: 0x551A938 Offset: 0x551A938 VA: 0x551A938
	public static bool Inject(Mesh mesh, NativeArray<byte> data, out string error) { }

	// RVA: 0x551A46C Offset: 0x551A46C VA: 0x551A46C
	private TextAsset FindData(string meshName) { }

	// RVA: 0x551AB0C Offset: 0x551AB0C VA: 0x551AB0C
	public void .ctor() { }

	// RVA: 0x551AB14 Offset: 0x551AB14 VA: 0x551AB14
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class InstanceIdBox // TypeDefIndex: 32096
{

	// Fields
	public int Id; // 0x10

	// Methods

	// RVA: 0x551ACB0 Offset: 0x551ACB0 VA: 0x551ACB0
	public void .ctor() { }
}
