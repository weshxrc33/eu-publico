// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class UGCSimpleValue : IUGCValue, IUGCObjectPoolItem // TypeDefIndex: 38220
{

	// Fields
	private object value; // 0x10
	private float floatValue; // 0x18
	private long int64Value; // 0x20
	private Vector4 vectorValue; // 0x28
	private long valueType; // 0x38
	private long defType; // 0x40
	public static UGCSimpleValue NULL; // 0x0
	private static List<object> emptyList; // 0x8
	private static List<float> emptyListF; // 0x10
	private static Dictionary<object, object> emptyDic; // 0x18

	// Properties
	public long DefType { get; }

	// Methods

	// RVA: 0x6EDB124 Offset: 0x6EDB124 VA: 0x6EDB124
	public long get_DefType() { }

	// RVA: 0x6EDB17C Offset: 0x6EDB17C VA: 0x6EDB17C
	public static void Cleanup() { }

	[IDTag(0)]
	// RVA: 0x6ED7B60 Offset: 0x6ED7B60 VA: 0x6ED7B60
	public static bool op_Implicit(UGCSimpleValue v) { }

	[IDTag(1)]
	// RVA: 0x6ED7CC0 Offset: 0x6ED7CC0 VA: 0x6ED7CC0
	public static int op_Implicit(UGCSimpleValue v) { }

	[IDTag(2)]
	// RVA: 0x6ED7E24 Offset: 0x6ED7E24 VA: 0x6ED7E24
	public static long op_Implicit(UGCSimpleValue v) { }

	[IDTag(3)]
	// RVA: 0x6ED7F88 Offset: 0x6ED7F88 VA: 0x6ED7F88
	public static float op_Implicit(UGCSimpleValue v) { }

	[IDTag(8)]
	// RVA: 0x6ED16CC Offset: 0x6ED16CC VA: 0x6ED16CC
	public static string op_Implicit(UGCSimpleValue v) { }

	[IDTag(7)]
	// RVA: 0x6EDA0D0 Offset: 0x6EDA0D0 VA: 0x6EDA0D0
	public static UGCLogicEntity op_Implicit(UGCSimpleValue v) { }

	[IDTag(4)]
	// RVA: 0x6ED80E8 Offset: 0x6ED80E8 VA: 0x6ED80E8
	public static Vector2 op_Implicit(UGCSimpleValue v) { }

	[IDTag(5)]
	// RVA: 0x6ED82A4 Offset: 0x6ED82A4 VA: 0x6ED82A4
	public static Vector3 op_Implicit(UGCSimpleValue v) { }

	[IDTag(6)]
	// RVA: 0x6ED848C Offset: 0x6ED848C VA: 0x6ED848C
	public static Quaternion op_Implicit(UGCSimpleValue v) { }

	[IDTag(10)]
	// RVA: 0x6EDB2C0 Offset: 0x6EDB2C0 VA: 0x6EDB2C0
	public static List<object> op_Implicit(UGCSimpleValue v) { }

	[IDTag(9)]
	// RVA: 0x6EDB760 Offset: 0x6EDB760 VA: 0x6EDB760
	public static List<float> op_Implicit(UGCSimpleValue v) { }

	[IDTag(11)]
	// RVA: 0x6EDB8E0 Offset: 0x6EDB8E0 VA: 0x6EDB8E0
	public static Dictionary<object, object> op_Implicit(UGCSimpleValue v) { }

	// RVA: 0x6ED8C8C Offset: 0x6ED8C8C VA: 0x6ED8C8C Slot: 4
	public void SetBool(bool value) { }

	// RVA: 0x6ED8B9C Offset: 0x6ED8B9C VA: 0x6ED8B9C Slot: 5
	public bool GetBool() { }

	// RVA: 0x6ED8FE0 Offset: 0x6ED8FE0 VA: 0x6ED8FE0 Slot: 6
	public void SetInt(int v) { }

	// RVA: 0x6ED8DDC Offset: 0x6ED8DDC VA: 0x6ED8DDC Slot: 7
	public int GetInt() { }

	// RVA: 0x6ED91D4 Offset: 0x6ED91D4 VA: 0x6ED91D4 Slot: 9
	public long GetInt64() { }

	// RVA: 0x6EDBBCC Offset: 0x6EDBBCC VA: 0x6EDBBCC
	private static bool TryGetInteger(object raw, out long result) { }

	// RVA: 0x6EDC1B0 Offset: 0x6EDC1B0 VA: 0x6EDC1B0
	private static bool TryGetIntegerFromDouble(double number, out long result) { }

	// RVA: 0x6ED932C Offset: 0x6ED932C VA: 0x6ED932C Slot: 8
	public void SetInt64(long v) { }

	// RVA: 0x6ED9618 Offset: 0x6ED9618 VA: 0x6ED9618 Slot: 10
	public void SetFloat(float v) { }

	// RVA: 0x6ED94CC Offset: 0x6ED94CC VA: 0x6ED94CC Slot: 11
	public float GetFloat() { }

	// RVA: 0x6EDC2E0 Offset: 0x6EDC2E0 VA: 0x6EDC2E0
	public double GetDouble() { }

	[IDTag(0)]
	// RVA: 0x6ED9B24 Offset: 0x6ED9B24 VA: 0x6ED9B24 Slot: 15
	public void SetVector3(Vector3 v) { }

	[IDTag(1)]
	// RVA: 0x6EDAF70 Offset: 0x6EDAF70 VA: 0x6EDAF70 Slot: 16
	public void SetVector3(float x, float y, float z) { }

	// RVA: 0x6ED9A14 Offset: 0x6ED9A14 VA: 0x6ED9A14 Slot: 17
	public Vector3 GetVector3() { }

	// RVA: 0x6ED9DDC Offset: 0x6ED9DDC VA: 0x6ED9DDC Slot: 18
	public void SetQuaternion(Quaternion v) { }

	// RVA: 0x6ED9CCC Offset: 0x6ED9CCC VA: 0x6ED9CCC Slot: 19
	public Quaternion GetQuaternion() { }

	[IDTag(0)]
	// RVA: 0x6ED98C0 Offset: 0x6ED98C0 VA: 0x6ED98C0 Slot: 12
	public void SetVector2(Vector2 v) { }

	[IDTag(1)]
	// RVA: 0x6EDAE1C Offset: 0x6EDAE1C VA: 0x6EDAE1C Slot: 13
	public void SetVector2(float x, float y) { }

	// RVA: 0x6ED97B8 Offset: 0x6ED97B8 VA: 0x6ED97B8 Slot: 14
	public Vector2 GetVector2() { }

	// RVA: 0x6EDA390 Offset: 0x6EDA390 VA: 0x6EDA390 Slot: 20
	public void SetObj(object value) { }

	// RVA: 0x6ED726C Offset: 0x6ED726C VA: 0x6ED726C Slot: 21
	public object GetObj() { }

	// RVA: 0x6ED892C Offset: 0x6ED892C VA: 0x6ED892C Slot: 22
	public object GetValue() { }

	// RVA: 0x6ED7B08 Offset: 0x6ED7B08 VA: 0x6ED7B08 Slot: 23
	public DCJIINBALOC ValueType() { }

	// RVA: 0x6EDC70C Offset: 0x6EDC70C VA: 0x6EDC70C Slot: 24
	public void Reset() { }

	// RVA: 0x6EDC7C0 Offset: 0x6EDC7C0 VA: 0x6EDC7C0
	public void CopyTo(UGCSimpleValue other) { }

	// RVA: 0x6ED6BB8 Offset: 0x6ED6BB8 VA: 0x6ED6BB8
	public UGCSimpleValue Create(long t) { }

	// RVA: 0x6EDC858 Offset: 0x6EDC858 VA: 0x6EDC858
	public DCJIINBALOC GetCoreType() { }

	// RVA: 0x6EDC8B0 Offset: 0x6EDC8B0 VA: 0x6EDC8B0
	public bool IsInt() { }

	// RVA: 0x6EDC98C Offset: 0x6EDC98C VA: 0x6EDC98C
	public bool IsFloat() { }

	// RVA: 0x6EDCA4C Offset: 0x6EDCA4C VA: 0x6EDCA4C
	public bool IsNumber() { }

	// RVA: 0x6EDBB50 Offset: 0x6EDBB50 VA: 0x6EDBB50
	public void _SetDirectly(object value) { }

	// RVA: 0x6EDCB48 Offset: 0x6EDCB48 VA: 0x6EDCB48
	public void LoadFromVarValueData(UGCVarValueDataV2 varValueData, StackContext stackContext) { }

	// RVA: 0x6EDCDD8 Offset: 0x6EDCDD8 VA: 0x6EDCDD8
	internal void LoadFromCommonParam(FGKOEGNKFBE p) { }

	// RVA: 0x6EDB2B8 Offset: 0x6EDB2B8 VA: 0x6EDB2B8
	public void .ctor() { }

	// RVA: 0x6EDD5E4 Offset: 0x6EDD5E4 VA: 0x6EDD5E4
	private static void .cctor() { }
}
