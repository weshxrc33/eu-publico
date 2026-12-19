// Dll : Assembly-CSharp.dll
// Namespace: Cinemachine.Utility
internal abstract class GaussianWindow1d<T> // TypeDefIndex: 1510
{

	// Fields
	protected T[] mData; // 0x0
	protected float[] mKernel; // 0x0
	protected float mKernelSum; // 0x0
	protected int mCurrentPos; // 0x0
	[CompilerGenerated]
	private float <Sigma>k__BackingField; // 0x0

	// Properties
	public float Sigma { get; set; }
	public int KernelSize { get; }
	public int BufferLength { get; }

	// Methods

	[CompilerGenerated]
	// RVA: -1 Offset: -1
	public float get_Sigma() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80BAE44 Offset: 0x80BAE44 VA: 0x80BAE44
	|-GaussianWindow1d<Quaternion>.get_Sigma
	|
	|-RVA: 0x80BB3D8 Offset: 0x80BB3D8 VA: 0x80BB3D8
	|-GaussianWindow1d<Vector2>.get_Sigma
	|
	|-RVA: 0x80BB954 Offset: 0x80BB954 VA: 0x80BB954
	|-GaussianWindow1d<Vector3>.get_Sigma
	|
	|-RVA: 0x80BBEE8 Offset: 0x80BBEE8 VA: 0x80BBEE8
	|-GaussianWindow1d<__Il2CppFullySharedGenericType>.get_Sigma
	*/

	[CompilerGenerated]
	// RVA: -1 Offset: -1
	private void set_Sigma(float value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80BAE4C Offset: 0x80BAE4C VA: 0x80BAE4C
	|-GaussianWindow1d<Quaternion>.set_Sigma
	|
	|-RVA: 0x80BB3E0 Offset: 0x80BB3E0 VA: 0x80BB3E0
	|-GaussianWindow1d<Vector2>.set_Sigma
	|
	|-RVA: 0x80BB95C Offset: 0x80BB95C VA: 0x80BB95C
	|-GaussianWindow1d<Vector3>.set_Sigma
	|
	|-RVA: 0x80BBEF0 Offset: 0x80BBEF0 VA: 0x80BBEF0
	|-GaussianWindow1d<__Il2CppFullySharedGenericType>.set_Sigma
	*/

	// RVA: -1 Offset: -1
	public int get_KernelSize() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80BAE54 Offset: 0x80BAE54 VA: 0x80BAE54
	|-GaussianWindow1d<Quaternion>.get_KernelSize
	|
	|-RVA: 0x80BB3E8 Offset: 0x80BB3E8 VA: 0x80BB3E8
	|-GaussianWindow1d<Vector2>.get_KernelSize
	|
	|-RVA: 0x80BB964 Offset: 0x80BB964 VA: 0x80BB964
	|-GaussianWindow1d<Vector3>.get_KernelSize
	|
	|-RVA: 0x80BBEF8 Offset: 0x80BBEF8 VA: 0x80BBEF8
	|-GaussianWindow1d<__Il2CppFullySharedGenericType>.get_KernelSize
	*/

	// RVA: -1 Offset: -1
	private void GenerateKernel(float sigma, int maxKernelRadius) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80BAE70 Offset: 0x80BAE70 VA: 0x80BAE70
	|-GaussianWindow1d<Quaternion>.GenerateKernel
	|
	|-RVA: 0x80BB404 Offset: 0x80BB404 VA: 0x80BB404
	|-GaussianWindow1d<Vector2>.GenerateKernel
	|
	|-RVA: 0x80BB980 Offset: 0x80BB980 VA: 0x80BB980
	|-GaussianWindow1d<Vector3>.GenerateKernel
	|
	|-RVA: 0x80BBF14 Offset: 0x80BBF14 VA: 0x80BBF14
	|-GaussianWindow1d<__Il2CppFullySharedGenericType>.GenerateKernel
	*/

	//  Slot: 4
	protected abstract T Compute(int windowPos);
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-GaussianWindow1d<__Il2CppFullySharedGenericType>.Compute
	*/

	// RVA: -1 Offset: -1
	public void .ctor(float sigma, int maxKernelRadius = 10) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80BB12C Offset: 0x80BB12C VA: 0x80BB12C
	|-GaussianWindow1d<Quaternion>..ctor
	|
	|-RVA: 0x80BB6C0 Offset: 0x80BB6C0 VA: 0x80BB6C0
	|-GaussianWindow1d<Vector2>..ctor
	|
	|-RVA: 0x80BBC3C Offset: 0x80BBC3C VA: 0x80BBC3C
	|-GaussianWindow1d<Vector3>..ctor
	|
	|-RVA: 0x80BC214 Offset: 0x80BC214 VA: 0x80BC214
	|-GaussianWindow1d<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	public void Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80BB218 Offset: 0x80BB218 VA: 0x80BB218
	|-GaussianWindow1d<Quaternion>.Reset
	|
	|-RVA: 0x80BB7AC Offset: 0x80BB7AC VA: 0x80BB7AC
	|-GaussianWindow1d<Vector2>.Reset
	|
	|-RVA: 0x80BBD28 Offset: 0x80BBD28 VA: 0x80BBD28
	|-GaussianWindow1d<Vector3>.Reset
	|
	|-RVA: 0x80BC358 Offset: 0x80BC358 VA: 0x80BC358
	|-GaussianWindow1d<__Il2CppFullySharedGenericType>.Reset
	*/

	// RVA: -1 Offset: -1
	public bool IsEmpty() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80BB224 Offset: 0x80BB224 VA: 0x80BB224
	|-GaussianWindow1d<Quaternion>.IsEmpty
	|
	|-RVA: 0x80BB7B8 Offset: 0x80BB7B8 VA: 0x80BB7B8
	|-GaussianWindow1d<Vector2>.IsEmpty
	|
	|-RVA: 0x80BBD34 Offset: 0x80BBD34 VA: 0x80BBD34
	|-GaussianWindow1d<Vector3>.IsEmpty
	|
	|-RVA: 0x80BC364 Offset: 0x80BC364 VA: 0x80BC364
	|-GaussianWindow1d<__Il2CppFullySharedGenericType>.IsEmpty
	*/

	// RVA: -1 Offset: -1
	public void AddValue(T v) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80BB230 Offset: 0x80BB230 VA: 0x80BB230
	|-GaussianWindow1d<Quaternion>.AddValue
	|
	|-RVA: 0x80BB7C4 Offset: 0x80BB7C4 VA: 0x80BB7C4
	|-GaussianWindow1d<Vector2>.AddValue
	|
	|-RVA: 0x80BBD40 Offset: 0x80BBD40 VA: 0x80BBD40
	|-GaussianWindow1d<Vector3>.AddValue
	|
	|-RVA: 0x80BC370 Offset: 0x80BC370 VA: 0x80BC370
	|-GaussianWindow1d<__Il2CppFullySharedGenericType>.AddValue
	*/

	// RVA: -1 Offset: -1
	public T Value() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80BB384 Offset: 0x80BB384 VA: 0x80BB384
	|-GaussianWindow1d<Quaternion>.Value
	|
	|-RVA: 0x80BB900 Offset: 0x80BB900 VA: 0x80BB900
	|-GaussianWindow1d<Vector2>.Value
	|
	|-RVA: 0x80BBE94 Offset: 0x80BBE94 VA: 0x80BBE94
	|-GaussianWindow1d<Vector3>.Value
	|
	|-RVA: 0x80BC760 Offset: 0x80BC760 VA: 0x80BC760
	|-GaussianWindow1d<__Il2CppFullySharedGenericType>.Value
	*/

	// RVA: -1 Offset: -1
	public int get_BufferLength() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80BB3BC Offset: 0x80BB3BC VA: 0x80BB3BC
	|-GaussianWindow1d<Quaternion>.get_BufferLength
	|
	|-RVA: 0x80BB938 Offset: 0x80BB938 VA: 0x80BB938
	|-GaussianWindow1d<Vector2>.get_BufferLength
	|
	|-RVA: 0x80BBECC Offset: 0x80BBECC VA: 0x80BBECC
	|-GaussianWindow1d<Vector3>.get_BufferLength
	|
	|-RVA: 0x80BC838 Offset: 0x80BC838 VA: 0x80BC838
	|-GaussianWindow1d<__Il2CppFullySharedGenericType>.get_BufferLength
	*/
}
