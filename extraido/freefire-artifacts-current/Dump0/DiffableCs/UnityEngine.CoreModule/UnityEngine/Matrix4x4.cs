// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[RequiredByNativeCode(Optional = true, GenerateProxy = true)]
[NativeClass("Matrix4x4f")]
[Il2CppEagerStaticClassConstruction]
[NativeType(Header = "Runtime/Math/Matrix4x4.h")]
[NativeHeader("Runtime/Math/MathScripting.h")]
[DefaultMember("Item")]
public struct Matrix4x4 : IEquatable<Matrix4x4>, IFormattable // TypeDefIndex: 42371
{

	// Fields
	[NativeName("m_Data[0]")]
	public float m00; // 0x0
	[NativeName("m_Data[1]")]
	public float m10; // 0x4
	[NativeName("m_Data[2]")]
	public float m20; // 0x8
	[NativeName("m_Data[3]")]
	public float m30; // 0xC
	[NativeName("m_Data[4]")]
	public float m01; // 0x10
	[NativeName("m_Data[5]")]
	public float m11; // 0x14
	[NativeName("m_Data[6]")]
	public float m21; // 0x18
	[NativeName("m_Data[7]")]
	public float m31; // 0x1C
	[NativeName("m_Data[8]")]
	public float m02; // 0x20
	[NativeName("m_Data[9]")]
	public float m12; // 0x24
	[NativeName("m_Data[10]")]
	public float m22; // 0x28
	[NativeName("m_Data[11]")]
	public float m32; // 0x2C
	[NativeName("m_Data[12]")]
	public float m03; // 0x30
	[NativeName("m_Data[13]")]
	public float m13; // 0x34
	[NativeName("m_Data[14]")]
	public float m23; // 0x38
	[NativeName("m_Data[15]")]
	public float m33; // 0x3C
	private static readonly Matrix4x4 zeroMatrix; // 0x0
	private static readonly Matrix4x4 identityMatrix; // 0x40

	// Properties
	public Quaternion rotation { get; }
	public Vector3 lossyScale { get; }
	public float determinant { get; }
	public Matrix4x4 inverse { get; }
	public Matrix4x4 transpose { get; }
	public float Item { get; set; }
	public float Item { get; set; }
	public static Matrix4x4 zero { get; }
	public static Matrix4x4 identity { get; }

	// Methods

	[ThreadSafe]
	// RVA: 0x8D8A1BC Offset: 0x8D8A1BC VA: 0x8D8A1BC
	private Quaternion GetRotation() { }

	[ThreadSafe]
	// RVA: 0x8D8A2DC Offset: 0x8D8A2DC VA: 0x8D8A2DC
	private Vector3 GetLossyScale() { }

	[ThreadSafe]
	// RVA: 0x8D8A404 Offset: 0x8D8A404 VA: 0x8D8A404
	private float GetDeterminant() { }

	// RVA: 0x8D8A4F4 Offset: 0x8D8A4F4 VA: 0x8D8A4F4
	public Quaternion get_rotation() { }

	// RVA: 0x8D8A5B0 Offset: 0x8D8A5B0 VA: 0x8D8A5B0
	public Vector3 get_lossyScale() { }

	// RVA: 0x8D8A674 Offset: 0x8D8A674 VA: 0x8D8A674
	public float get_determinant() { }

	[FreeFunction("MatrixScripting::TRS", IsThreadSafe = true)]
	// RVA: 0x8D8A714 Offset: 0x8D8A714 VA: 0x8D8A714
	public static Matrix4x4 TRS(Vector3 pos, Quaternion q, Vector3 s) { }

	// RVA: 0x8D8A828 Offset: 0x8D8A828 VA: 0x8D8A828
	public void SetTRS(Vector3 pos, Quaternion q, Vector3 s) { }

	[FreeFunction("MatrixScripting::Inverse", IsThreadSafe = true)]
	// RVA: 0x8D8A960 Offset: 0x8D8A960 VA: 0x8D8A960
	public static Matrix4x4 Inverse(Matrix4x4 m) { }

	// RVA: 0x8D8AA40 Offset: 0x8D8AA40 VA: 0x8D8AA40
	public Matrix4x4 get_inverse() { }

	[FreeFunction("MatrixScripting::Transpose", IsThreadSafe = true)]
	// RVA: 0x8D8AB40 Offset: 0x8D8AB40 VA: 0x8D8AB40
	public static Matrix4x4 Transpose(Matrix4x4 m) { }

	// RVA: 0x8D8AC20 Offset: 0x8D8AC20 VA: 0x8D8AC20
	public Matrix4x4 get_transpose() { }

	[FreeFunction("MatrixScripting::Ortho", IsThreadSafe = true)]
	// RVA: 0x8D8AD20 Offset: 0x8D8AD20 VA: 0x8D8AD20
	public static Matrix4x4 Ortho(float left, float right, float bottom, float top, float zNear, float zFar) { }

	[FreeFunction("MatrixScripting::Perspective", IsThreadSafe = true)]
	// RVA: 0x8D8AE74 Offset: 0x8D8AE74 VA: 0x8D8AE74
	public static Matrix4x4 Perspective(float fov, float aspect, float zNear, float zFar) { }

	// RVA: 0x8D8AF94 Offset: 0x8D8AF94 VA: 0x8D8AF94
	public void .ctor(Vector4 column0, Vector4 column1, Vector4 column2, Vector4 column3) { }

	// RVA: 0x8D8AFCC Offset: 0x8D8AFCC VA: 0x8D8AFCC
	public float get_Item(int row, int column) { }

	// RVA: 0x8D8B0D4 Offset: 0x8D8B0D4 VA: 0x8D8B0D4
	public void set_Item(int row, int column, float value) { }

	// RVA: 0x8D8AFD4 Offset: 0x8D8AFD4 VA: 0x8D8AFD4
	public float get_Item(int index) { }

	// RVA: 0x8D8B0DC Offset: 0x8D8B0DC VA: 0x8D8B0DC
	public void set_Item(int index, float value) { }

	// RVA: 0x8D8B1EC Offset: 0x8D8B1EC VA: 0x8D8B1EC Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8D8B498 Offset: 0x8D8B498 VA: 0x8D8B498 Slot: 0
	public override bool Equals(object other) { }

	// RVA: 0x8D8B6B0 Offset: 0x8D8B6B0 VA: 0x8D8B6B0 Slot: 4
	public bool Equals(Matrix4x4 other) { }

	// RVA: 0x8D8B7C8 Offset: 0x8D8B7C8 VA: 0x8D8B7C8
	public static Matrix4x4 op_Multiply(Matrix4x4 lhs, Matrix4x4 rhs) { }

	// RVA: 0x8D8B86C Offset: 0x8D8B86C VA: 0x8D8B86C
	public static Vector4 op_Multiply(Matrix4x4 lhs, Vector4 vector) { }

	// RVA: 0x8D8B8A0 Offset: 0x8D8B8A0 VA: 0x8D8B8A0
	public static bool op_Equality(Matrix4x4 lhs, Matrix4x4 rhs) { }

	// RVA: 0x8D8B994 Offset: 0x8D8B994 VA: 0x8D8B994
	public static bool op_Inequality(Matrix4x4 lhs, Matrix4x4 rhs) { }

	// RVA: 0x8D8B38C Offset: 0x8D8B38C VA: 0x8D8B38C
	public Vector4 GetColumn(int index) { }

	// RVA: 0x8D8BA90 Offset: 0x8D8BA90 VA: 0x8D8BA90
	public Vector4 GetRow(int index) { }

	// RVA: 0x8D8BB9C Offset: 0x8D8BB9C VA: 0x8D8BB9C
	public void SetColumn(int index, Vector4 column) { }

	// RVA: 0x8D8BC98 Offset: 0x8D8BC98 VA: 0x8D8BC98
	public void SetRow(int index, Vector4 row) { }

	// RVA: 0x8D8BD74 Offset: 0x8D8BD74 VA: 0x8D8BD74
	public Vector3 MultiplyPoint(Vector3 point) { }

	// RVA: 0x8D8BE74 Offset: 0x8D8BE74 VA: 0x8D8BE74
	public Vector3 MultiplyPoint3x4(Vector3 point) { }

	// RVA: 0x8D8BF2C Offset: 0x8D8BF2C VA: 0x8D8BF2C
	public Vector3 MultiplyVector(Vector3 vector) { }

	// RVA: 0x8D8BFC4 Offset: 0x8D8BFC4 VA: 0x8D8BFC4
	public static Matrix4x4 Scale(Vector3 vector) { }

	// RVA: 0x8D8BFF0 Offset: 0x8D8BFF0 VA: 0x8D8BFF0
	public static Matrix4x4 Translate(Vector3 vector) { }

	// RVA: 0x8D8C024 Offset: 0x8D8C024 VA: 0x8D8C024
	public static Matrix4x4 get_zero() { }

	// RVA: 0x8D8C088 Offset: 0x8D8C088 VA: 0x8D8C088
	public static Matrix4x4 get_identity() { }

	// RVA: 0x8D8C0EC Offset: 0x8D8C0EC VA: 0x8D8C0EC Slot: 3
	public override string ToString() { }

	// RVA: 0x8D8C6F8 Offset: 0x8D8C6F8 VA: 0x8D8C6F8 Slot: 5
	public string ToString(string format, IFormatProvider formatProvider) { }

	// RVA: 0x8D8CCE8 Offset: 0x8D8CCE8 VA: 0x8D8CCE8
	private static void .cctor() { }

	// RVA: 0x8D8A21C Offset: 0x8D8A21C VA: 0x8D8A21C
	private static void GetRotation_Injected(ref Matrix4x4 _unity_self, out Quaternion ret) { }

	// RVA: 0x8D8A340 Offset: 0x8D8A340 VA: 0x8D8A340
	private static void GetLossyScale_Injected(ref Matrix4x4 _unity_self, out Vector3 ret) { }

	// RVA: 0x8D8A454 Offset: 0x8D8A454 VA: 0x8D8A454
	private static float GetDeterminant_Injected(ref Matrix4x4 _unity_self) { }

	// RVA: 0x8D8A7A8 Offset: 0x8D8A7A8 VA: 0x8D8A7A8
	private static void TRS_Injected(ref Vector3 pos, ref Quaternion q, ref Vector3 s, out Matrix4x4 ret) { }

	// RVA: 0x8D8A9DC Offset: 0x8D8A9DC VA: 0x8D8A9DC
	private static void Inverse_Injected(ref Matrix4x4 m, out Matrix4x4 ret) { }

	// RVA: 0x8D8ABBC Offset: 0x8D8ABBC VA: 0x8D8ABBC
	private static void Transpose_Injected(ref Matrix4x4 m, out Matrix4x4 ret) { }

	// RVA: 0x8D8ADD0 Offset: 0x8D8ADD0 VA: 0x8D8ADD0
	private static void Ortho_Injected(float left, float right, float bottom, float top, float zNear, float zFar, out Matrix4x4 ret) { }

	// RVA: 0x8D8AF0C Offset: 0x8D8AF0C VA: 0x8D8AF0C
	private static void Perspective_Injected(float fov, float aspect, float zNear, float zFar, out Matrix4x4 ret) { }
}
