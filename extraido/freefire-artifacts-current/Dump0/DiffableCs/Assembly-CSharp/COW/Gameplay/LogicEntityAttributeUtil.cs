// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay
[Extension]
public static class LogicEntityAttributeUtil // TypeDefIndex: 32744
{

	// Fields
	public const float VectorEqualThreshold = 0.001;
	public static LogicEntityAttributeUtil.LogicSetAttributeEvent LogicSetAttrEvt; // 0x0
	private static StringBuilder sb; // 0x8

	// Methods

	// RVA: 0x56F3170 Offset: 0x56F3170 VA: 0x56F3170
	public static void RemoveAttribute(OJHNAENLBIO entity, long index) { }

	// RVA: 0x56F3384 Offset: 0x56F3384 VA: 0x56F3384
	public static void SetAttribute(OJHNAENLBIO entity, long index, UGCVarValueDataV2 value) { }

	// RVA: 0x56F3550 Offset: 0x56F3550 VA: 0x56F3550
	internal static bool TrySetAttributeEntityValueFromDataStore(OJHNAENLBIO entity, long index, UGCSimpleValue value) { }

	[IDTag(1)]
	// RVA: 0x56F41C0 Offset: 0x56F41C0 VA: 0x56F41C0
	private static bool TryCreateVarValueData(UGCSimpleValue value, out UGCVarValueDataV2 varValue) { }

	[IDTag(0)]
	// RVA: 0x56F4848 Offset: 0x56F4848 VA: 0x56F4848
	private static bool TryCreateVarValueData(object value, out UGCVarValueDataV2 varValue) { }

	// RVA: 0x56F4600 Offset: 0x56F4600 VA: 0x56F4600
	private static MELOBFDJIPM CreateProtoBuffVector2(Vector2 value) { }

	// RVA: 0x56F46B0 Offset: 0x56F46B0 VA: 0x56F46B0
	private static LDPLKBOAPJG CreateProtoBuffVector3(Vector3 value) { }

	// RVA: 0x56F4778 Offset: 0x56F4778 VA: 0x56F4778
	private static NPDLHBLLKAP CreateProtoBuffQuaternion(Quaternion value) { }

	// RVA: 0x56F53BC Offset: 0x56F53BC VA: 0x56F53BC
	public static void SetAttributeString(OJHNAENLBIO entity, long index, string value, bool needLog = true) { }

	// RVA: 0x56F585C Offset: 0x56F585C VA: 0x56F585C
	public static string GetAttributeString(OJHNAENLBIO entity, int index) { }

	// RVA: 0x56F595C Offset: 0x56F595C VA: 0x56F595C
	public static void SetAttributeInt(OJHNAENLBIO entity, long index, int value, bool needLog = true) { }

	// RVA: 0x56F5D5C Offset: 0x56F5D5C VA: 0x56F5D5C
	public static long GetAttributeInt64(OJHNAENLBIO entity, int index) { }

	// RVA: 0x56F5E34 Offset: 0x56F5E34 VA: 0x56F5E34
	public static void SetAttributeInt64(OJHNAENLBIO entity, long index, long value, bool needLog = true) { }

	// RVA: 0x56F620C Offset: 0x56F620C VA: 0x56F620C
	public static int GetAttributeInt(OJHNAENLBIO entity, int index) { }

	// RVA: 0x56F62F0 Offset: 0x56F62F0 VA: 0x56F62F0
	public static void SetAttributeFloat(OJHNAENLBIO entity, long index, float value) { }

	// RVA: 0x56F66FC Offset: 0x56F66FC VA: 0x56F66FC
	public static void SetAttributeBool(OJHNAENLBIO entity, long index, bool value, bool needLog = true) { }

	// RVA: 0x56F6B4C Offset: 0x56F6B4C VA: 0x56F6B4C
	public static Vector2 GetVector2FromString(string value) { }

	[Extension]
	// RVA: 0x56F6C7C Offset: 0x56F6C7C VA: 0x56F6C7C
	public static bool IsUGCEquals(Vector3 v1, Vector3 v2) { }

	// RVA: 0x56F6D68 Offset: 0x56F6D68 VA: 0x56F6D68
	public static string ConvertProtoBuffVector2ToString(MELOBFDJIPM vec) { }

	// RVA: 0x56F6E5C Offset: 0x56F6E5C VA: 0x56F6E5C
	public static void SetAttributeVector2(OJHNAENLBIO entity, long index, Vector2 value) { }

	// RVA: 0x56F7280 Offset: 0x56F7280 VA: 0x56F7280
	public static Vector3 GetVector3FromString(string value) { }

	// RVA: 0x56F73C8 Offset: 0x56F73C8 VA: 0x56F73C8
	public static Quaternion GetQuaternionFromString(string value) { }

	// RVA: 0x56F752C Offset: 0x56F752C VA: 0x56F752C
	public static string ConvertProtoBuffQuaternionToString(NPDLHBLLKAP vec) { }

	// RVA: 0x56F7780 Offset: 0x56F7780 VA: 0x56F7780
	public static string ConvertProtoBuffVector3ToString(LDPLKBOAPJG vec) { }

	// RVA: 0x56F78BC Offset: 0x56F78BC VA: 0x56F78BC
	public static void SetAttributeVector3(OJHNAENLBIO entity, long index, Vector3 value) { }

	// RVA: 0x56F7D14 Offset: 0x56F7D14 VA: 0x56F7D14
	public static Vector3 GetAttributeVector3(OJHNAENLBIO entity, int index) { }

	// RVA: 0x56F7E8C Offset: 0x56F7E8C VA: 0x56F7E8C
	public static void SetAttributeQuaternion(OJHNAENLBIO entity, long index, Quaternion value) { }

	// RVA: 0x56F8400 Offset: 0x56F8400 VA: 0x56F8400
	public static Quaternion GetAttributeQuaternion(OJHNAENLBIO entity, int index) { }

	// RVA: 0x56F859C Offset: 0x56F859C VA: 0x56F859C
	public static void InitAttributeMap(OJHNAENLBIO entity, int index) { }

	// RVA: 0x56F881C Offset: 0x56F881C VA: 0x56F881C
	public static void InitAttributeList(OJHNAENLBIO entity, int index) { }

	// RVA: 0x56F8AE8 Offset: 0x56F8AE8 VA: 0x56F8AE8
	public static void SetAttributeEntityRefValue(OJHNAENLBIO entity, long index, string value) { }

	// RVA: 0x56F8E44 Offset: 0x56F8E44 VA: 0x56F8E44
	public static void SetAttributeListEntityRefValue(OJHNAENLBIO entity, long index, string value) { }

	// RVA: 0x56F9188 Offset: 0x56F9188 VA: 0x56F9188
	public static void SetAttributeListEntityIntValue(OJHNAENLBIO entity, int index, int value) { }

	// RVA: 0x56F9394 Offset: 0x56F9394 VA: 0x56F9394
	public static void SetAttributeListEntityListFloatValue(OJHNAENLBIO entity, int index, List<float> value) { }

	// RVA: 0x56F96AC Offset: 0x56F96AC VA: 0x56F96AC
	public static List<UGCVarValueDataV2> GetAttributeListValue(OJHNAENLBIO entity, int index) { }

	// RVA: 0x56F3268 Offset: 0x56F3268 VA: 0x56F3268
	public static ODCPFJOCICM GetAttribute(OJHNAENLBIO entity, long index) { }

	[IDTag(0)]
	// RVA: 0x56F97F0 Offset: 0x56F97F0 VA: 0x56F97F0
	public static EUGCMutableValueType GetMutableValueType(DCJIINBALOC valueType) { }

	[IDTag(1)]
	// RVA: 0x56F98C0 Offset: 0x56F98C0 VA: 0x56F98C0
	public static EUGCMutableValueType GetMutableValueType(string valueTypeName) { }

	[IDTag(1)]
	// RVA: 0x56F9968 Offset: 0x56F9968 VA: 0x56F9968
	public static DCJIINBALOC GetFinalDataValueType(string typeName) { }

	[IDTag(0)]
	// RVA: 0x56F36D4 Offset: 0x56F36D4 VA: 0x56F36D4
	public static DCJIINBALOC GetFinalDataValueType(long propID) { }

	[IDTag(1)]
	// RVA: 0x56F3B58 Offset: 0x56F3B58 VA: 0x56F3B58
	public static void SetAttributeEntityValue(OJHNAENLBIO entity, long index, UGCSimpleValue value) { }

	[IDTag(0)]
	// RVA: 0x56F9E78 Offset: 0x56F9E78 VA: 0x56F9E78
	public static void SetAttributeEntityValue(OJHNAENLBIO entity, long index, MutableValue value) { }

	// RVA: 0x56FA4F8 Offset: 0x56FA4F8 VA: 0x56FA4F8
	public static void CopyAttributeEntityValue(OJHNAENLBIO fromEntity, OJHNAENLBIO toEntity) { }

	// RVA: 0x56FA76C Offset: 0x56FA76C VA: 0x56FA76C
	public static string GetAttributeEntityValue(ODCPFJOCICM data, long index) { }

	[Extension]
	[IDTag(0)]
	// RVA: 0x56FAAB0 Offset: 0x56FAAB0 VA: 0x56FAAB0
	internal static string Print(MFIFPHKCDAB v) { }

	[Extension]
	[IDTag(1)]
	// RVA: 0x56FABEC Offset: 0x56FABEC VA: 0x56FABEC
	internal static string Print(PODAPNCBMCL v) { }

	[Extension]
	[IDTag(2)]
	// RVA: 0x56FAD04 Offset: 0x56FAD04 VA: 0x56FAD04
	internal static string Print(EIAKNGOKEOJ v) { }

	[Extension]
	[IDTag(3)]
	// RVA: 0x56FAF7C Offset: 0x56FAF7C VA: 0x56FAF7C
	internal static string Print(CICPACFMFDC v) { }

	[IDTag(4)]
	[Extension]
	// RVA: 0x56FB028 Offset: 0x56FB028 VA: 0x56FB028
	internal static string Print(IDLNLEKCHBA v) { }

	[IDTag(7)]
	// RVA: 0x56FB0D4 Offset: 0x56FB0D4 VA: 0x56FB0D4
	public static void SetRepItemToDataStore(string logicEntityID, long propID, MutableValue value, bool autoCreateProperty = false) { }

	[IDTag(4)]
	// RVA: 0x56FBAFC Offset: 0x56FBAFC VA: 0x56FBAFC
	public static void SetRepItemToDataStore(string logicEntityID, long propID, bool value, bool autoCreateProperty = false) { }

	[IDTag(3)]
	// RVA: 0x56FB6BC Offset: 0x56FB6BC VA: 0x56FB6BC
	public static void SetRepItemToDataStore(string logicEntityID, long propID, int value, bool autoCreateProperty = false) { }

	[IDTag(5)]
	// RVA: 0x56FB8D4 Offset: 0x56FB8D4 VA: 0x56FB8D4
	public static void SetRepItemToDataStore(string logicEntityID, long propID, float value, bool autoCreateProperty = false) { }

	[IDTag(2)]
	// RVA: 0x56FBD38 Offset: 0x56FBD38 VA: 0x56FBD38
	public static void SetRepItemToDataStore(string logicEntityID, long propID, string value, bool autoCreateProperty = false) { }

	[IDTag(6)]
	// RVA: 0x56FBF40 Offset: 0x56FBF40 VA: 0x56FBF40
	public static void SetRepItemToDataStore(string logicEntityID, long propID, Vector2 value, bool autoCreateProperty = false) { }

	[IDTag(0)]
	// RVA: 0x56FC1C0 Offset: 0x56FC1C0 VA: 0x56FC1C0
	public static void SetRepItemToDataStore(string logicEntityID, long propID, Vector3 value, bool autoCreateProperty = false) { }

	[IDTag(1)]
	// RVA: 0x56FC468 Offset: 0x56FC468 VA: 0x56FC468
	public static void SetRepItemToDataStore(string logicEntityID, long propID, Quaternion value, bool autoCreateProperty = false) { }

	// RVA: 0x56FC7C4 Offset: 0x56FC7C4 VA: 0x56FC7C4
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class LogicSetAttributeEvent : GEvent // TypeDefIndex: 32739
{

	// Fields
	public string LogicEntityID; // 0x10
	public long PropID; // 0x18
	public string Value; // 0x20

	// Methods

	// RVA: 0x56F57C4 Offset: 0x56F57C4 VA: 0x56F57C4
	public void Reset(string id, long propid, string value) { }

	// RVA: 0x56FC880 Offset: 0x56FC880 VA: 0x56FC880
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 32740
{

	// Fields
	public static readonly LogicEntityAttributeUtil.<>c <>9; // 0x0
	public static Converter<float, UGCVarValueDataV2> <>9__34_0; // 0x8

	// Methods

	// RVA: 0x56FC888 Offset: 0x56FC888 VA: 0x56FC888
	private static void .cctor() { }

	// RVA: 0x56FC8EC Offset: 0x56FC8EC VA: 0x56FC8EC
	public void .ctor() { }

	// RVA: 0x56FC8F4 Offset: 0x56FC8F4 VA: 0x56FC8F4
	internal UGCVarValueDataV2 <SetAttributeListEntityListFloatValue>b__34_0(float item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass30_0 // TypeDefIndex: 32741
{

	// Fields
	public int index; // 0x10

	// Methods

	// RVA: 0x56F8AE0 Offset: 0x56F8AE0 VA: 0x56F8AE0
	public void .ctor() { }

	// RVA: 0x56FC970 Offset: 0x56FC970 VA: 0x56FC970
	internal bool <InitAttributeList>b__0(ODCPFJOCICM e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass36_0 // TypeDefIndex: 32742
{

	// Fields
	public long index; // 0x10

	// Methods

	// RVA: 0x56F97E8 Offset: 0x56F97E8 VA: 0x56F97E8
	public void .ctor() { }

	// RVA: 0x56FC994 Offset: 0x56FC994 VA: 0x56FC994
	internal bool <GetAttribute>b__0(ODCPFJOCICM e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass5_0 // TypeDefIndex: 32743
{

	// Fields
	public OOAEJJAGBLC mapValue; // 0x10

	// Methods

	// RVA: 0x56F53B4 Offset: 0x56F53B4 VA: 0x56F53B4
	public void .ctor() { }

	// RVA: 0x56FC9B8 Offset: 0x56FC9B8 VA: 0x56FC9B8
	internal void <TryCreateVarValueData>b__0(object key, object mapItemValue) { }
}
