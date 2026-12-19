// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine.Rendering
public struct RenderTargetIdentifier : IEquatable<RenderTargetIdentifier> // TypeDefIndex: 42737
{

	// Fields
	private BuiltinRenderTextureType m_Type; // 0x0
	private int m_NameID; // 0x4
	private int m_InstanceID; // 0x8
	private IntPtr m_BufferPointer; // 0x10
	private int m_MipLevel; // 0x18
	private CubemapFace m_CubeFace; // 0x1C
	private int m_DepthSlice; // 0x20

	// Methods

	// RVA: 0x8DBA968 Offset: 0x8DBA968 VA: 0x8DBA968
	public void .ctor(BuiltinRenderTextureType type) { }

	// RVA: 0x8DBA9A8 Offset: 0x8DBA9A8 VA: 0x8DBA9A8
	public void .ctor(int nameID) { }

	// RVA: 0x8DBA9E8 Offset: 0x8DBA9E8 VA: 0x8DBA9E8
	public void .ctor(Texture tex) { }

	// RVA: 0x8DBAB6C Offset: 0x8DBAB6C VA: 0x8DBAB6C
	public static RenderTargetIdentifier op_Implicit(BuiltinRenderTextureType type) { }

	// RVA: 0x8DBAB8C Offset: 0x8DBAB8C VA: 0x8DBAB8C
	public static RenderTargetIdentifier op_Implicit(int nameID) { }

	// RVA: 0x8DBABAC Offset: 0x8DBABAC VA: 0x8DBABAC
	public static RenderTargetIdentifier op_Implicit(Texture tex) { }

	// RVA: 0x8DBABF8 Offset: 0x8DBABF8 VA: 0x8DBABF8 Slot: 3
	public override string ToString() { }

	// RVA: 0x8DBAF08 Offset: 0x8DBAF08 VA: 0x8DBAF08 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8DBAFBC Offset: 0x8DBAFBC VA: 0x8DBAFBC Slot: 4
	public bool Equals(RenderTargetIdentifier rhs) { }

	// RVA: 0x8DBB140 Offset: 0x8DBB140 VA: 0x8DBB140 Slot: 0
	public override bool Equals(object obj) { }
}
