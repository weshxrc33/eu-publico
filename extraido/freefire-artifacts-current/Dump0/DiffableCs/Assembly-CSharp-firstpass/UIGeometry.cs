// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public class UIGeometry // TypeDefIndex: 41656
{

	// Fields
	private static Stack<UIGeometry> s_Pool; // 0x0
	public static bool EnableWriteToBuffersOpt; // 0x8
	public BetterList<Vector3> verts; // 0x10
	public BetterList<Vector2> uvs; // 0x18
	public BetterList<Color> cols; // 0x20
	private BetterList<Vector4> mUV2s; // 0x28
	private BetterList<Vector4> mUV3s; // 0x30
	private BetterList<Vector3> mRtpVerts; // 0x38
	private Vector3 mRtpNormal; // 0x40
	private Vector4 mRtpTan; // 0x4C

	// Properties
	public BetterList<Vector4> uv2s { get; }
	public BetterList<Vector4> uv3s { get; }
	public bool hasVertices { get; }
	public bool hasUV2 { get; }
	public bool hasUV3 { get; }
	public bool hasCompleteUV2 { get; }
	public bool hasCompleteUV3 { get; }
	public bool hasTransformed { get; }

	// Methods

	// RVA: 0x14D78F8 Offset: 0x14D78F8 VA: 0x14D78F8
	public static UIGeometry Get() { }

	// RVA: 0x14D7BEC Offset: 0x14D7BEC VA: 0x14D7BEC
	public static bool TryReturn(UIGeometry geometry) { }

	// RVA: 0x14D7E24 Offset: 0x14D7E24 VA: 0x14D7E24
	public static void ClearPool() { }

	// RVA: 0x14D7EB8 Offset: 0x14D7EB8 VA: 0x14D7EB8
	public BetterList<Vector4> get_uv2s() { }

	// RVA: 0x14D7F94 Offset: 0x14D7F94 VA: 0x14D7F94
	public BetterList<Vector4> get_uv3s() { }

	// RVA: 0x14D8070 Offset: 0x14D8070 VA: 0x14D8070
	public bool get_hasVertices() { }

	// RVA: 0x14D8094 Offset: 0x14D8094 VA: 0x14D8094
	public bool get_hasUV2() { }

	// RVA: 0x14D80B4 Offset: 0x14D80B4 VA: 0x14D80B4
	public bool get_hasUV3() { }

	// RVA: 0x14D80D4 Offset: 0x14D80D4 VA: 0x14D80D4
	public bool get_hasCompleteUV2() { }

	// RVA: 0x14D810C Offset: 0x14D810C VA: 0x14D810C
	public bool get_hasCompleteUV3() { }

	// RVA: 0x14D8144 Offset: 0x14D8144 VA: 0x14D8144
	public bool get_hasTransformed() { }

	// RVA: 0x14D8184 Offset: 0x14D8184 VA: 0x14D8184
	public void Clear() { }

	// RVA: 0x14D7D3C Offset: 0x14D7D3C VA: 0x14D7D3C
	public void Release() { }

	// RVA: 0x14D826C Offset: 0x14D826C VA: 0x14D826C
	public bool ApplyTransform(Matrix4x4 widgetToPanel, bool generateNormals = true) { }

	// RVA: 0x14D8748 Offset: 0x14D8748 VA: 0x14D8748
	public void WriteToBuffers(BetterList<Vector3> v, BetterList<Vector2> u, BetterList<Color> c, BetterList<Vector3> n, BetterList<Vector4> t, BetterList<Vector4> u2, BetterList<Vector4> u3) { }

	// RVA: 0x14D8F20 Offset: 0x14D8F20 VA: 0x14D8F20
	public void WriteToNativeBuffersFast(ref UIDrawCall.NativeMeshWriter writer, int destOffset) { }

	// RVA: 0x14D9174 Offset: 0x14D9174 VA: 0x14D9174
	public void WriteToNativeBuffers(ref UIDrawCall.NativeMeshWriter writer, int destOffset, bool hasUV2, bool hasUV3, bool generateNormals) { }

	// RVA: 0x14D7A28 Offset: 0x14D7A28 VA: 0x14D7A28
	public void .ctor() { }

	// RVA: 0x14D95E4 Offset: 0x14D95E4 VA: 0x14D95E4
	private static void .cctor() { }
}
