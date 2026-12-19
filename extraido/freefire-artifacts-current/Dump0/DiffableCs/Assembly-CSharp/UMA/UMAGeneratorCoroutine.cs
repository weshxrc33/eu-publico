// Dll : Assembly-CSharp.dll
// Namespace: UMA
[Serializable]
public class UMAGeneratorCoroutine : WorkerCoroutine // TypeDefIndex: 1142
{

	// Fields
	private TextureProcessBaseCoroutine textureProcessCoroutine; // 0x38
	private MaxRectsBinPack packTexture; // 0x40
	private UMAGeneratorBase umaGenerator; // 0x48
	private UMAData umaData; // 0x50
	private bool updateMaterialList; // 0x58
	private int scaleFactor; // 0x5C
	private UMAGeneratorCoroutine.MaterialDefinitionComparer comparer; // 0x60
	private List<UMAData.GeneratedMaterial> generatedMaterials; // 0x68
	private List<UMAData.GeneratedMaterial> atlassedMaterials; // 0x70
	private Dictionary<List<OverlayData>, UMAData.GeneratedMaterial> generatedMaterialLookup; // 0x78
	private Dictionary<int, List<Material>> recycledMaterials; // 0x80
	private List<UMAData.textureData> m_RecycledTextureData; // 0x88
	private List<UMAData.MaterialFragment> m_RecycledMaterialFragments; // 0x90
	private List<UMAData.GeneratedMaterial> m_RecycledGeneratedMaterials; // 0x98
	private List<UMAData.GeneratedMaterial> m_RecycledGeneratedMaterialsList; // 0xA0

	// Methods

	// RVA: -1 Offset: -1
	private static T GetOrCreate<T>(List<T> list) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79EBE30 Offset: 0x79EBE30 VA: 0x79EBE30
	|-UMAGeneratorCoroutine.GetOrCreate<object>
	|
	|-RVA: 0x79EBF24 Offset: 0x79EBF24 VA: 0x79EBF24
	|-UMAGeneratorCoroutine.GetOrCreate<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x1AC18CC Offset: 0x1AC18CC VA: 0x1AC18CC Slot: 7
	public override void Reset() { }

	// RVA: 0x1ABCF50 Offset: 0x1ABCF50 VA: 0x1ABCF50
	public void Prepare(UMAGeneratorBase _umaGenerator, UMAData _umaData, TextureProcessBaseCoroutine textureProcessCoroutine, Dictionary<int, List<Material>> recycledMaterials, bool updateMaterialList, int InitialScaleFactor) { }

	// RVA: 0x1AC19C0 Offset: 0x1AC19C0 VA: 0x1AC19C0
	private UMAData.GeneratedMaterial FindOrCreateGeneratedMaterial(UMAMaterial umaMaterial, bool noMerge) { }

	// RVA: 0x1AC1F3C Offset: 0x1AC1F3C VA: 0x1AC1F3C Slot: 4
	protected override void Start() { }

	[IteratorStateMachine]
	// RVA: 0x1AC32B8 Offset: 0x1AC32B8 VA: 0x1AC32B8 Slot: 5
	protected override IEnumerator workerMethod() { }

	// RVA: 0x1AC335C Offset: 0x1AC335C VA: 0x1AC335C Slot: 6
	protected override void Stop() { }

	// RVA: 0x1AC3360 Offset: 0x1AC3360 VA: 0x1AC3360
	private void GenerateAtlasData() { }

	// RVA: 0x1AC395C Offset: 0x1AC395C VA: 0x1AC395C
	private void UpdateSharedRect(UMAData.GeneratedMaterial generatedMaterial) { }

	// RVA: 0x1AC34F0 Offset: 0x1AC34F0 VA: 0x1AC34F0
	private bool CalculateRects(UMAData.GeneratedMaterial material) { }

	// RVA: 0x1AC3A14 Offset: 0x1AC3A14 VA: 0x1AC3A14
	private void OptimizeAtlas() { }

	// RVA: 0x1AC3D64 Offset: 0x1AC3D64 VA: 0x1AC3D64
	private void UpdateUV() { }

	// RVA: 0x1AC3140 Offset: 0x1AC3140 VA: 0x1AC3140
	private void ApplyMaskColors(UMAData.MaterialFragment matFragment) { }

	// RVA: 0x1AC3EEC Offset: 0x1AC3EEC VA: 0x1AC3EEC
	private void RecyckeGeneratedMaterialsList(List<UMAData.GeneratedMaterial> list) { }

	// RVA: -1 Offset: -1
	private static void RemoveTailRange<T>(List<T> list, int maxSize) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79EC1A8 Offset: 0x79EC1A8 VA: 0x79EC1A8
	|-UMAGeneratorCoroutine.RemoveTailRange<object>
	|
	|-RVA: 0x79EC25C Offset: 0x79EC25C VA: 0x79EC25C
	|-UMAGeneratorCoroutine.RemoveTailRange<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x1AC0488 Offset: 0x1AC0488 VA: 0x1AC0488
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class MaterialDefinitionComparer : IComparer<UMAData.MaterialFragment> // TypeDefIndex: 1140
{

	// Methods

	// RVA: 0x1AC46CC Offset: 0x1AC46CC VA: 0x1AC46CC Slot: 4
	public int Compare(UMAData.MaterialFragment x, UMAData.MaterialFragment y) { }

	// RVA: 0x1AC46C4 Offset: 0x1AC46C4 VA: 0x1AC46C4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <workerMethod>d__21 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1141
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UMAGeneratorCoroutine <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1AC3330 Offset: 0x1AC3330 VA: 0x1AC3330
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1AC46F4 Offset: 0x1AC46F4 VA: 0x1AC46F4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1AC46F8 Offset: 0x1AC46F8 VA: 0x1AC46F8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1AC4AA8 Offset: 0x1AC4AA8 VA: 0x1AC4AA8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1AC4AB0 Offset: 0x1AC4AB0 VA: 0x1AC4AB0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1AC4AF0 Offset: 0x1AC4AF0 VA: 0x1AC4AF0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
