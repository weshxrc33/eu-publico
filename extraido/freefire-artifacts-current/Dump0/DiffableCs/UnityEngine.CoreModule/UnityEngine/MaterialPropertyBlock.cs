// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[NativeHeader("Runtime/Math/SphericalHarmonicsL2.h")]
[NativeHeader("Runtime/Shaders/ComputeShader.h")]
[NativeHeader("Runtime/Graphics/ShaderScriptBindings.h")]
[NativeHeader("Runtime/Shaders/ShaderPropertySheet.h")]
public sealed class MaterialPropertyBlock // TypeDefIndex: 42281
{

	// Fields
	internal IntPtr m_Ptr; // 0x10

	// Properties
	public bool isEmpty { get; }

	// Methods

	[ThreadSafe]
	[NativeName("GetFloatFromScript")]
	// RVA: 0x8D5A0F8 Offset: 0x8D5A0F8 VA: 0x8D5A0F8
	private float GetFloatImpl(int name) { }

	[ThreadSafe]
	[NativeName("GetVectorFromScript")]
	// RVA: 0x8D5A15C Offset: 0x8D5A15C VA: 0x8D5A15C
	private Vector4 GetVectorImpl(int name) { }

	[ThreadSafe]
	[NativeName("GetColorFromScript")]
	// RVA: 0x8D5A238 Offset: 0x8D5A238 VA: 0x8D5A238
	private Color GetColorImpl(int name) { }

	[NativeName("GetTextureFromScript")]
	[ThreadSafe]
	// RVA: 0x8D5A314 Offset: 0x8D5A314 VA: 0x8D5A314
	private Texture GetTextureImpl(int name) { }

	[ThreadSafe]
	[NativeName("SetFloatFromScript")]
	// RVA: 0x8D5A378 Offset: 0x8D5A378 VA: 0x8D5A378
	private void SetFloatImpl(int name, float value) { }

	[ThreadSafe]
	[NativeName("SetVectorFromScript")]
	// RVA: 0x8D5A3F0 Offset: 0x8D5A3F0 VA: 0x8D5A3F0
	private void SetVectorImpl(int name, Vector4 value) { }

	[ThreadSafe]
	[NativeName("SetColorFromScript")]
	// RVA: 0x8D5A4C8 Offset: 0x8D5A4C8 VA: 0x8D5A4C8
	private void SetColorImpl(int name, Color value) { }

	[ThreadSafe]
	[NativeName("SetMatrixFromScript")]
	// RVA: 0x8D5A5A0 Offset: 0x8D5A5A0 VA: 0x8D5A5A0
	private void SetMatrixImpl(int name, Matrix4x4 value) { }

	[NativeName("SetTextureFromScript")]
	[ThreadSafe]
	// RVA: 0x8D5A678 Offset: 0x8D5A678 VA: 0x8D5A678
	private void SetTextureImpl(int name, Texture value) { }

	[ThreadSafe]
	[NativeName("SetVectorArrayFromScript")]
	// RVA: 0x8D5A6E4 Offset: 0x8D5A6E4 VA: 0x8D5A6E4
	private void SetVectorArrayImpl(int name, Vector4[] values, int count) { }

	[NativeMethod(Name = "MaterialPropertyBlockScripting::Create", IsFreeFunction = true)]
	// RVA: 0x8D5A764 Offset: 0x8D5A764 VA: 0x8D5A764
	private static IntPtr CreateImpl() { }

	[NativeMethod(Name = "MaterialPropertyBlockScripting::Destroy", IsFreeFunction = true, IsThreadSafe = true)]
	// RVA: 0x8D5A7A4 Offset: 0x8D5A7A4 VA: 0x8D5A7A4
	private static void DestroyImpl(IntPtr mpb) { }

	[NativeName("IsEmpty")]
	[ThreadSafe]
	// RVA: 0x8D5A7F4 Offset: 0x8D5A7F4 VA: 0x8D5A7F4
	public bool get_isEmpty() { }

	[ThreadSafe]
	// RVA: 0x8D5A844 Offset: 0x8D5A844 VA: 0x8D5A844
	private void Clear(bool keepMemory) { }

	// RVA: 0x8D5A8A8 Offset: 0x8D5A8A8 VA: 0x8D5A8A8
	public void Clear() { }

	// RVA: 0x8D5A900 Offset: 0x8D5A900 VA: 0x8D5A900
	private void SetVectorArray(int name, Vector4[] values, int count) { }

	// RVA: 0x8D5AA44 Offset: 0x8D5AA44 VA: 0x8D5AA44
	public void .ctor() { }

	// RVA: 0x8D5AAA0 Offset: 0x8D5AAA0 VA: 0x8D5AAA0 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x8D5ABC0 Offset: 0x8D5ABC0 VA: 0x8D5ABC0
	private void Dispose() { }

	// RVA: 0x8D5AC8C Offset: 0x8D5AC8C VA: 0x8D5AC8C
	public void SetInt(string name, int value) { }

	// RVA: 0x8D5AD7C Offset: 0x8D5AD7C VA: 0x8D5AD7C
	public void SetFloat(string name, float value) { }

	// RVA: 0x8D5AE24 Offset: 0x8D5AE24 VA: 0x8D5AE24
	public void SetFloat(int nameID, float value) { }

	// RVA: 0x8D5AE9C Offset: 0x8D5AE9C VA: 0x8D5AE9C
	public void SetVector(string name, Vector4 value) { }

	// RVA: 0x8D5AF50 Offset: 0x8D5AF50 VA: 0x8D5AF50
	public void SetVector(int nameID, Vector4 value) { }

	// RVA: 0x8D5AFBC Offset: 0x8D5AFBC VA: 0x8D5AFBC
	public void SetColor(string name, Color value) { }

	// RVA: 0x8D5B070 Offset: 0x8D5B070 VA: 0x8D5B070
	public void SetColor(int nameID, Color value) { }

	// RVA: 0x8D5B0DC Offset: 0x8D5B0DC VA: 0x8D5B0DC
	public void SetMatrix(string name, Matrix4x4 value) { }

	// RVA: 0x8D5B17C Offset: 0x8D5B17C VA: 0x8D5B17C
	public void SetMatrix(int nameID, Matrix4x4 value) { }

	// RVA: 0x8D5B1F0 Offset: 0x8D5B1F0 VA: 0x8D5B1F0
	public void SetTexture(string name, Texture value) { }

	// RVA: 0x8D5B290 Offset: 0x8D5B290 VA: 0x8D5B290
	public void SetTexture(int nameID, Texture value) { }

	// RVA: 0x8D5B2FC Offset: 0x8D5B2FC VA: 0x8D5B2FC
	public void SetVectorArray(string name, Vector4[] values) { }

	// RVA: 0x8D5B368 Offset: 0x8D5B368 VA: 0x8D5B368
	public void SetVectorArray(int nameID, Vector4[] values) { }

	// RVA: 0x8D5B380 Offset: 0x8D5B380 VA: 0x8D5B380
	public float GetFloat(int nameID) { }

	// RVA: 0x8D5B3E4 Offset: 0x8D5B3E4 VA: 0x8D5B3E4
	public int GetInt(int nameID) { }

	// RVA: 0x8D5B454 Offset: 0x8D5B454 VA: 0x8D5B454
	public Vector4 GetVector(int nameID) { }

	// RVA: 0x8D5B4C4 Offset: 0x8D5B4C4 VA: 0x8D5B4C4
	public Color GetColor(int nameID) { }

	// RVA: 0x8D5B534 Offset: 0x8D5B534 VA: 0x8D5B534
	public Texture GetTexture(int nameID) { }

	// RVA: 0x8D5A1CC Offset: 0x8D5A1CC VA: 0x8D5A1CC
	private void GetVectorImpl_Injected(int name, out Vector4 ret) { }

	// RVA: 0x8D5A2A8 Offset: 0x8D5A2A8 VA: 0x8D5A2A8
	private void GetColorImpl_Injected(int name, out Color ret) { }

	// RVA: 0x8D5A45C Offset: 0x8D5A45C VA: 0x8D5A45C
	private void SetVectorImpl_Injected(int name, ref Vector4 value) { }

	// RVA: 0x8D5A534 Offset: 0x8D5A534 VA: 0x8D5A534
	private void SetColorImpl_Injected(int name, ref Color value) { }

	// RVA: 0x8D5A60C Offset: 0x8D5A60C VA: 0x8D5A60C
	private void SetMatrixImpl_Injected(int name, ref Matrix4x4 value) { }
}
