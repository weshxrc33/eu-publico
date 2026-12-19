// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[DefaultMember("Item")]
[UsedByNativeCode]
[Il2CppEagerStaticClassConstruction]
public struct Vector3Int : IEquatable<Vector3Int>, IFormattable // TypeDefIndex: 42377
{

	// Fields
	private int m_X; // 0x0
	private int m_Y; // 0x4
	private int m_Z; // 0x8
	private static readonly Vector3Int s_Zero; // 0x0
	private static readonly Vector3Int s_One; // 0xC
	private static readonly Vector3Int s_Up; // 0x18
	private static readonly Vector3Int s_Down; // 0x24
	private static readonly Vector3Int s_Left; // 0x30
	private static readonly Vector3Int s_Right; // 0x3C
	private static readonly Vector3Int s_Forward; // 0x48
	private static readonly Vector3Int s_Back; // 0x54

	// Properties
	public int x { get; set; }
	public int y { get; set; }
	public int z { get; set; }
	public static Vector3Int zero { get; }
	public static Vector3Int one { get; }

	// Methods

	// RVA: 0x8D938C4 Offset: 0x8D938C4 VA: 0x8D938C4
	public int get_x() { }

	// RVA: 0x8D938D4 Offset: 0x8D938D4 VA: 0x8D938D4
	public void set_x(int value) { }

	// RVA: 0x8D938E4 Offset: 0x8D938E4 VA: 0x8D938E4
	public int get_y() { }

	// RVA: 0x8D938F4 Offset: 0x8D938F4 VA: 0x8D938F4
	public void set_y(int value) { }

	// RVA: 0x8D93904 Offset: 0x8D93904 VA: 0x8D93904
	public int get_z() { }

	// RVA: 0x8D93914 Offset: 0x8D93914 VA: 0x8D93914
	public void set_z(int value) { }

	// RVA: 0x8D93924 Offset: 0x8D93924 VA: 0x8D93924
	public void .ctor(int x, int y, int z) { }

	// RVA: 0x8D9393C Offset: 0x8D9393C VA: 0x8D9393C
	public static Vector3Int op_Multiply(Vector3Int a, int b) { }

	// RVA: 0x8D93954 Offset: 0x8D93954 VA: 0x8D93954
	public static bool op_Equality(Vector3Int lhs, Vector3Int rhs) { }

	// RVA: 0x8D93974 Offset: 0x8D93974 VA: 0x8D93974 Slot: 0
	public override bool Equals(object other) { }

	// RVA: 0x8D93AF4 Offset: 0x8D93AF4 VA: 0x8D93AF4 Slot: 4
	public bool Equals(Vector3Int other) { }

	// RVA: 0x8D93B54 Offset: 0x8D93B54 VA: 0x8D93B54 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8D93C5C Offset: 0x8D93C5C VA: 0x8D93C5C Slot: 3
	public override string ToString() { }

	// RVA: 0x8D93C80 Offset: 0x8D93C80 VA: 0x8D93C80 Slot: 5
	public string ToString(string format, IFormatProvider formatProvider) { }

	// RVA: 0x8D93E8C Offset: 0x8D93E8C VA: 0x8D93E8C
	public static Vector3Int get_zero() { }

	// RVA: 0x8D93EDC Offset: 0x8D93EDC VA: 0x8D93EDC
	public static Vector3Int get_one() { }

	// RVA: 0x8D93F2C Offset: 0x8D93F2C VA: 0x8D93F2C
	private static void .cctor() { }
}
