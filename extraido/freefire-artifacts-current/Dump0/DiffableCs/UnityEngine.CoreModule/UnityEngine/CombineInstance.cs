// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
public struct CombineInstance // TypeDefIndex: 42342
{

	// Fields
	private int m_MeshInstanceID; // 0x0
	private int m_SubMeshIndex; // 0x4
	private Matrix4x4 m_Transform; // 0x8
	private Vector4 m_LightmapScaleOffset; // 0x48
	private Vector4 m_RealtimeLightmapScaleOffset; // 0x58

	// Properties
	public Mesh mesh { set; }
	public int subMeshIndex { set; }
	public Matrix4x4 transform { set; }

	// Methods

	// RVA: 0x8D78510 Offset: 0x8D78510 VA: 0x8D78510
	public void set_mesh(Mesh value) { }

	// RVA: 0x8D78690 Offset: 0x8D78690 VA: 0x8D78690
	public void set_subMeshIndex(int value) { }

	// RVA: 0x8D786A0 Offset: 0x8D786A0 VA: 0x8D786A0
	public void set_transform(Matrix4x4 value) { }
}
