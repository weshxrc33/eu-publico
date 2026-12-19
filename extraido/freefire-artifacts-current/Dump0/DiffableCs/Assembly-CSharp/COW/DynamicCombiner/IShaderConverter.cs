// Dll : Assembly-CSharp.dll
// Namespace: COW.DynamicCombiner
internal abstract class IShaderConverter // TypeDefIndex: 33738
{

	// Fields
	public ResourceID CombinedShaderResID; // 0x10
	public ResourceID CombinedPreZShaderResID; // 0x14
	public uint VertexAttributeFlag; // 0x18
	public uint CombinedVertexAttributeFlag; // 0x1C
	public bool CopyFirstMaterialInBatch; // 0x20
	public VertexAttribute[] LocalToWorldMatrixRows; // 0x28
	public VertexAttribute PassNormalOSToVertexAttribute; // 0x30
	private Material m_PreZMaterial; // 0x38

	// Methods

	//  Slot: 4
	internal abstract void Initialize();

	//  Slot: 5
	internal abstract void ExcratProperties(MaterialPropertyBlock materialPropertyBlock, Material sharedMaterial, Transform transform, ref Dictionary<int, Vector4> output);

	// RVA: 0x5A4F208 Offset: 0x5A4F208 VA: 0x5A4F208
	internal Material GetPreZMaterial() { }

	// RVA: 0x5A4E39C Offset: 0x5A4E39C VA: 0x5A4E39C
	protected float GetFloat(MaterialPropertyBlock materialPropertyBlock, Material sharedMaterial, int propertyID) { }

	// RVA: 0x5A4E474 Offset: 0x5A4E474 VA: 0x5A4E474
	protected int GetInt(MaterialPropertyBlock materialPropertyBlock, Material sharedMaterial, int propertyID) { }

	// RVA: 0x5A4EF7C Offset: 0x5A4EF7C VA: 0x5A4EF7C
	protected Vector4 GetVector(MaterialPropertyBlock materialPropertyBlock, Material sharedMaterial, int propertyID) { }

	// RVA: 0x5A4E548 Offset: 0x5A4E548 VA: 0x5A4E548
	protected Color GetColor(MaterialPropertyBlock materialPropertyBlock, Material sharedMaterial, int propertyID) { }

	// RVA: 0x5A4E64C Offset: 0x5A4E64C VA: 0x5A4E64C
	protected void .ctor() { }
}
