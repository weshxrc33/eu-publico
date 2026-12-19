// Dll : Assembly-CSharp.dll
// Namespace: GCommon
[Serializable]
public abstract class CSVBaseData // TypeDefIndex: 38870
{

	// Fields
	private static readonly object m_ObjCommonStringsSync; // 0x0
	private static Dictionary<string, string> s_CommonStrings; // 0x8

	// Properties
	public virtual bool UsingIndexedParseData { get; }

	// Methods

	// RVA: 0x717CA7C Offset: 0x717CA7C VA: 0x717CA7C
	public static bool IsDefaultEmptyStringArray(string[] array) { }

	// RVA: 0x717CAA0 Offset: 0x717CAA0 VA: 0x717CAA0
	public static bool IsDefaultEmptyResourceIDArray(ResourceID[] array) { }

	// RVA: 0x717CB2C Offset: 0x717CB2C VA: 0x717CB2C
	public static bool IsDefaultEmptyUIntArray(uint[] array) { }

	// RVA: 0x717CB54 Offset: 0x717CB54 VA: 0x717CB54 Slot: 4
	public virtual void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x717CB58 Offset: 0x717CB58 VA: 0x717CB58 Slot: 5
	public virtual bool AfterParseData() { }

	// RVA: 0x717CB60 Offset: 0x717CB60 VA: 0x717CB60 Slot: 6
	public virtual int GetIntKey() { }

	// RVA: 0x717CB68 Offset: 0x717CB68 VA: 0x717CB68 Slot: 7
	public virtual uint GetUIntKey() { }

	// RVA: 0x717CB70 Offset: 0x717CB70 VA: 0x717CB70 Slot: 8
	public virtual string GetPrimaryKey() { }

	// RVA: 0x717CBBC Offset: 0x717CBBC VA: 0x717CBBC Slot: 9
	public virtual bool get_UsingIndexedParseData() { }

	// RVA: 0x717CBC4 Offset: 0x717CBC4 VA: 0x717CBC4 Slot: 10
	public virtual string[] GetHeadColNames() { }

	// RVA: 0x717CBCC Offset: 0x717CBCC VA: 0x717CBCC Slot: 11
	public virtual void ParseData(IIndexString ss, int[] index) { }

	// RVA: 0x717CBD0 Offset: 0x717CBD0 VA: 0x717CBD0 Slot: 12
	public virtual void DeserializeData(MutableStringBinaryReader br) { }

	// RVA: 0x717CCC8 Offset: 0x717CCC8 VA: 0x717CCC8 Slot: 13
	public virtual void PostDeserializeData() { }

	// RVA: 0x717CCCC Offset: 0x717CCCC VA: 0x717CCCC
	protected static Color32 ReadHexColor(string hex) { }

	// RVA: 0x717CE4C Offset: 0x717CE4C VA: 0x717CE4C
	protected static Color ReadColor(string fieldName, string[] headers, string[] values) { }

	// RVA: 0x717D02C Offset: 0x717D02C VA: 0x717D02C
	protected static Color ReadColor(string value) { }

	// RVA: 0x717D2D4 Offset: 0x717D2D4 VA: 0x717D2D4
	protected static float ReadFloat(string fieldName, string[] headers, string[] values, float defaultValue = 0) { }

	// RVA: 0x717D3F4 Offset: 0x717D3F4 VA: 0x717D3F4
	protected static int ReadInt(string fieldName, string[] headers, string[] values, int defaultValue = 0) { }

	// RVA: 0x717D514 Offset: 0x717D514 VA: 0x717D514
	protected static int ReadInt(string value, int defaultValue = 0) { }

	// RVA: 0x717D51C Offset: 0x717D51C VA: 0x717D51C
	protected static uint ReadUInt(string fieldName, string[] headers, string[] values, uint defaultValue = 0) { }

	// RVA: 0x717D63C Offset: 0x717D63C VA: 0x717D63C
	protected static uint ReadUInt(string value, uint defaultValue) { }

	// RVA: 0x717D644 Offset: 0x717D644 VA: 0x717D644
	protected static uint ReadUInt(string value) { }

	// RVA: 0x717D6D8 Offset: 0x717D6D8 VA: 0x717D6D8
	protected static byte ReadByte(string value) { }

	// RVA: 0x717D7B4 Offset: 0x717D7B4 VA: 0x717D7B4
	public static void ClearCommonStrings() { }

	// RVA: 0x717D858 Offset: 0x717D858 VA: 0x717D858
	protected static string ReadCommonString(string value) { }

	// RVA: 0x717DA60 Offset: 0x717DA60 VA: 0x717DA60
	protected static string ReadCommonString(string fieldName, string[] headers, string[] values, string defaultValue) { }

	// RVA: 0x717DB74 Offset: 0x717DB74 VA: 0x717DB74
	protected static string ReadString(string fieldName, string[] headers, string[] values, string defaultValue) { }

	// RVA: 0x717DC88 Offset: 0x717DC88 VA: 0x717DC88
	protected static string[] ReadStringArray(string fieldName, string[] headers, string[] values, string defaultValue, char InSplitChar = ',') { }

	// RVA: 0x717DDCC Offset: 0x717DDCC VA: 0x717DDCC
	protected static uint[] ReadUIntArray(string fieldName, string[] headers, string[] values, uint defaultValue = 0, char InSplitChar = ',') { }

	// RVA: 0x717DF7C Offset: 0x717DF7C VA: 0x717DF7C
	protected static int[] ReadIntArray(string fieldName, string[] headers, string[] values, int defaultValue = 0, char InSplitChar = ',', bool IsEmptyLengthOne = true) { }

	// RVA: 0x717E1D8 Offset: 0x717E1D8 VA: 0x717E1D8
	protected static long[] ReadLongArray(string fieldName, string[] headers, string[] values, int defaultValue = 0, char InSplitChar = ',') { }

	// RVA: 0x717E3D8 Offset: 0x717E3D8 VA: 0x717E3D8
	protected static float[] ReadFloatArray(string value, char InSplitChar = '#', bool IsEmptyLengthOne = true) { }

	// RVA: 0x717E52C Offset: 0x717E52C VA: 0x717E52C
	protected static float[] ReadFloatArray(string fieldName, string[] headers, string[] values, char InSplitChar = '#', bool IsEmptyLengthOne = true) { }

	// RVA: 0x717E73C Offset: 0x717E73C VA: 0x717E73C
	protected static bool ReadBoolean(string fieldName, string[] headers, string[] values, bool defaultValue = false) { }

	// RVA: 0x717E85C Offset: 0x717E85C VA: 0x717E85C
	protected static bool[] ReadBooleanArray(string fieldName, string[] headers, string[] values, char InSplitChar = ',') { }

	// RVA: 0x717EA0C Offset: 0x717EA0C VA: 0x717EA0C
	protected static bool ReadBoolean(string value) { }

	// RVA: 0x717EABC Offset: 0x717EABC VA: 0x717EABC
	protected static ResourceID ReadResourceID(string fieldName, string[] headers, string[] values, Type resVarType, bool needReflect = true) { }

	// RVA: 0x717EBDC Offset: 0x717EBDC VA: 0x717EBDC
	protected static ResourceID ReadResourceID(string strResID, Type resVarType, bool needReflect = true) { }

	// RVA: 0x717ECBC Offset: 0x717ECBC VA: 0x717ECBC
	protected static ResourceID[] ReadResourceIDArray(string fieldName, string[] headers, string[] values, Type resVarType, char InSplitChar = ',') { }

	// RVA: 0x717CF68 Offset: 0x717CF68 VA: 0x717CF68
	protected static string GetFieldValueWithFieldName(string fieldName, string[] headers, string[] values, string defaultValue) { }

	// RVA: 0x717EED8 Offset: 0x717EED8 VA: 0x717EED8
	public static bool op_Implicit(CSVBaseData exists) { }

	// RVA: 0x717CA74 Offset: 0x717CA74 VA: 0x717CA74
	protected void .ctor() { }

	// RVA: 0x717EEE4 Offset: 0x717EEE4 VA: 0x717EEE4
	private static void .cctor() { }
}
