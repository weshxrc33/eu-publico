// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[NativeHeader("Runtime/GfxDevice/GfxDevice.h")]
[NativeHeader("Runtime/Graphics/GraphicsScriptBindings.h")]
[StaticAccessor("GetGfxDevice()")]
[NativeHeader(HasExplicitThis = )]
[NativeHeader(SpawnPointList = , m_attachedRess = , Radius = , AnimType_LigthThenToFade = , mHasPlayersInsideVehicles = , overflowDelegate = , DoubleColon = , , <HasExplicitThis>k__BackingField = , swigCPtr = , nullReferenceDelegate = , SpawnPointList = , m_attachedRess = , Radius = , AnimType_LigthThenToFade = , mHasPlayersInsideVehicles = , overflowDelegate = , Param = , ioDelegate = , invalidCastDelegate = )]
public sealed class GL // TypeDefIndex: 42268
{

	// Properties
	[NativeProperty("UserBackfaceMode")]
	public static bool invertCulling { get; set; }

	// Methods

	[NativeName("ImmediateVertex")]
	// RVA: 0x8D54378 Offset: 0x8D54378 VA: 0x8D54378
	public static void Vertex3(float x, float y, float z) { }

	// RVA: 0x8D543E8 Offset: 0x8D543E8 VA: 0x8D543E8
	public static void Vertex(Vector3 v) { }

	[NativeName("ImmediateColor")]
	// RVA: 0x8D54458 Offset: 0x8D54458 VA: 0x8D54458
	private static void ImmediateColor(float r, float g, float b, float a) { }

	// RVA: 0x8D544D0 Offset: 0x8D544D0 VA: 0x8D544D0
	public static void Color(Color c) { }

	// RVA: 0x8D54548 Offset: 0x8D54548 VA: 0x8D54548
	public static bool get_invertCulling() { }

	// RVA: 0x8D54588 Offset: 0x8D54588 VA: 0x8D54588
	public static void set_invertCulling(bool value) { }

	[FreeFunction("GLPushMatrixScript")]
	// RVA: 0x8D545D8 Offset: 0x8D545D8 VA: 0x8D545D8
	public static void PushMatrix() { }

	[FreeFunction("GLPopMatrixScript")]
	// RVA: 0x8D54618 Offset: 0x8D54618 VA: 0x8D54618
	public static void PopMatrix() { }

	[FreeFunction("GLLoadPixelMatrixScript")]
	// RVA: 0x8D54658 Offset: 0x8D54658 VA: 0x8D54658
	public static void LoadPixelMatrix() { }

	[FreeFunction("GLGetGPUProjectionMatrix")]
	// RVA: 0x8D54698 Offset: 0x8D54698 VA: 0x8D54698
	public static Matrix4x4 GetGPUProjectionMatrix(Matrix4x4 proj, bool renderIntoTexture) { }

	[FreeFunction]
	// RVA: 0x8D54788 Offset: 0x8D54788 VA: 0x8D54788
	private static void GLLoadPixelMatrixScript(float left, float right, float bottom, float top) { }

	// RVA: 0x8D54800 Offset: 0x8D54800 VA: 0x8D54800
	public static void LoadPixelMatrix(float left, float right, float bottom, float top) { }

	[FreeFunction("GLBegin", ThrowsException = true)]
	// RVA: 0x8D54878 Offset: 0x8D54878 VA: 0x8D54878
	public static void Begin(int mode) { }

	[FreeFunction("GLEnd")]
	// RVA: 0x8D548C8 Offset: 0x8D548C8 VA: 0x8D548C8
	public static void End() { }

	[FreeFunction]
	// RVA: 0x8D54908 Offset: 0x8D54908 VA: 0x8D54908
	private static void GLClear(bool clearDepth, bool clearColor, Color backgroundColor, float depth) { }

	// RVA: 0x8D54A04 Offset: 0x8D54A04 VA: 0x8D54A04
	public static void Clear(bool clearDepth, bool clearColor, Color backgroundColor) { }

	// RVA: 0x8D5471C Offset: 0x8D5471C VA: 0x8D5471C
	private static void GetGPUProjectionMatrix_Injected(ref Matrix4x4 proj, bool renderIntoTexture, out Matrix4x4 ret) { }

	// RVA: 0x8D54984 Offset: 0x8D54984 VA: 0x8D54984
	private static void GLClear_Injected(bool clearDepth, bool clearColor, ref Color backgroundColor, float depth) { }
}
