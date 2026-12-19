// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine.Unity
public class MeshRendererBuffers : IDisposable // TypeDefIndex: 41999
{

	// Fields
	private DoubleBuffered<MeshRendererBuffers.SmartMesh> doubleBufferedMesh; // 0x10
	internal readonly ExposedList<Material> submeshMaterials; // 0x18
	internal Material[] sharedMaterials; // 0x20

	// Methods

	// RVA: 0x1458284 Offset: 0x1458284 VA: 0x1458284
	public void Initialize() { }

	// RVA: 0x1458428 Offset: 0x1458428 VA: 0x1458428
	public Material[] GetUpdatedSharedMaterialsArray() { }

	// RVA: 0x14584D8 Offset: 0x14584D8 VA: 0x14584D8
	public bool MaterialsChangedInLastUpdate() { }

	// RVA: 0x1458568 Offset: 0x1458568 VA: 0x1458568
	public void UpdateSharedMaterials(ExposedList<SubmeshInstruction> instructions) { }

	// RVA: 0x14586A4 Offset: 0x14586A4 VA: 0x14586A4
	public MeshRendererBuffers.SmartMesh GetNextMesh() { }

	// RVA: 0x14586F8 Offset: 0x14586F8 VA: 0x14586F8
	public void Clear() { }

	// RVA: 0x1458788 Offset: 0x1458788 VA: 0x1458788 Slot: 4
	public void Dispose() { }

	// RVA: 0x14588E0 Offset: 0x14588E0 VA: 0x14588E0
	public void .ctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public class SmartMesh : IDisposable // TypeDefIndex: 41998
{

	// Fields
	public Mesh mesh; // 0x10
	public SkeletonRendererInstruction instructionUsed; // 0x18

	// Methods

	// RVA: 0x1458384 Offset: 0x1458384 VA: 0x1458384
	public void Clear() { }

	// RVA: 0x1458818 Offset: 0x1458818 VA: 0x1458818 Slot: 4
	public void Dispose() { }

	// RVA: 0x14589A4 Offset: 0x14589A4 VA: 0x14589A4
	public void .ctor() { }
}
