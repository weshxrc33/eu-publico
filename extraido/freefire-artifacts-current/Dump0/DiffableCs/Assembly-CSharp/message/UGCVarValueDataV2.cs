// Dll : Assembly-CSharp.dll
// Namespace: message
[ProtoContract]
public class UGCVarValueDataV2 // TypeDefIndex: 6112
{

	// Fields
	private DiscriminatedUnion32Object __pbn__Value; // 0x10
	[ProtoMember(2)]
	public List<UGCVarValueDataV2> ListValue; // 0x20
	[ProtoMember(14)]
	public OOAEJJAGBLC MapValue; // 0x28
	[ProtoMember(17)]
	public long Int64Value; // 0x30

	// Properties
	[ProtoMember(1)]
	public bool IsList { get; set; }
	[ProtoMember(3)]
	public HJOMBGEIKCP FuncValue { get; set; }
	[ProtoMember(4)]
	public bool BoolValue { get; set; }
	[ProtoMember(5)]
	public int IntValue { get; set; }
	[ProtoMember(6)]
	public float FloatValue { get; set; }
	[ProtoMember(7)]
	[DefaultValue("")]
	public string StringValue { get; set; }
	[ProtoMember(8)]
	public LDPLKBOAPJG Vector3Value { get; set; }
	[DefaultValue("")]
	[ProtoMember(9)]
	public string EntityRefValue { get; set; }
	[ProtoMember(10)]
	public NPDLHBLLKAP QuaternionValue { get; set; }
	[ProtoMember(11)]
	public MELOBFDJIPM Vector2Value { get; set; }
	[ProtoMember(12)]
	[DefaultValue("")]
	public string LocStringValue { get; set; }
	[ProtoMember(13)]
	public bool IsMap { get; set; }
	[ProtoMember(15)]
	public bool IsFuncPoint { get; set; }
	[ProtoMember(16)]
	public bool IsInt64 { get; set; }
	[ProtoMember(18)]
	public PEMBJICGCGE BigFloatValue { get; set; }

	// Methods

	// RVA: 0x3974A74 Offset: 0x3974A74 VA: 0x3974A74
	public void .ctor() { }

	// RVA: 0x3974B00 Offset: 0x3974B00 VA: 0x3974B00
	public bool get_IsList() { }

	// RVA: 0x3974B4C Offset: 0x3974B4C VA: 0x3974B4C
	public void set_IsList(bool value) { }

	// RVA: 0x3974BC8 Offset: 0x3974BC8 VA: 0x3974BC8
	public bool ShouldSerializeIsList() { }

	// RVA: 0x3974BD8 Offset: 0x3974BD8 VA: 0x3974BD8
	public void ResetIsList() { }

	// RVA: 0x3974BE8 Offset: 0x3974BE8 VA: 0x3974BE8
	public HJOMBGEIKCP get_FuncValue() { }

	// RVA: 0x3974C88 Offset: 0x3974C88 VA: 0x3974C88
	public void set_FuncValue(HJOMBGEIKCP value) { }

	// RVA: 0x3974D04 Offset: 0x3974D04 VA: 0x3974D04
	public bool ShouldSerializeFuncValue() { }

	// RVA: 0x3974D14 Offset: 0x3974D14 VA: 0x3974D14
	public void ResetFuncValue() { }

	// RVA: 0x3974D24 Offset: 0x3974D24 VA: 0x3974D24
	public bool get_BoolValue() { }

	// RVA: 0x3974D70 Offset: 0x3974D70 VA: 0x3974D70
	public void set_BoolValue(bool value) { }

	// RVA: 0x3974DEC Offset: 0x3974DEC VA: 0x3974DEC
	public bool ShouldSerializeBoolValue() { }

	// RVA: 0x3974DFC Offset: 0x3974DFC VA: 0x3974DFC
	public void ResetBoolValue() { }

	// RVA: 0x3974E0C Offset: 0x3974E0C VA: 0x3974E0C
	public int get_IntValue() { }

	// RVA: 0x3974E40 Offset: 0x3974E40 VA: 0x3974E40
	public void set_IntValue(int value) { }

	// RVA: 0x3974EBC Offset: 0x3974EBC VA: 0x3974EBC
	public bool ShouldSerializeIntValue() { }

	// RVA: 0x3974ECC Offset: 0x3974ECC VA: 0x3974ECC
	public void ResetIntValue() { }

	// RVA: 0x3974EDC Offset: 0x3974EDC VA: 0x3974EDC
	public float get_FloatValue() { }

	// RVA: 0x3974F14 Offset: 0x3974F14 VA: 0x3974F14
	public void set_FloatValue(float value) { }

	// RVA: 0x3974F8C Offset: 0x3974F8C VA: 0x3974F8C
	public bool ShouldSerializeFloatValue() { }

	// RVA: 0x3974F9C Offset: 0x3974F9C VA: 0x3974F9C
	public void ResetFloatValue() { }

	// RVA: 0x3974FAC Offset: 0x3974FAC VA: 0x3974FAC
	public string get_StringValue() { }

	// RVA: 0x3975044 Offset: 0x3975044 VA: 0x3975044
	public void set_StringValue(string value) { }

	// RVA: 0x39750C0 Offset: 0x39750C0 VA: 0x39750C0
	public bool ShouldSerializeStringValue() { }

	// RVA: 0x39750D0 Offset: 0x39750D0 VA: 0x39750D0
	public void ResetStringValue() { }

	// RVA: 0x39750E0 Offset: 0x39750E0 VA: 0x39750E0
	public LDPLKBOAPJG get_Vector3Value() { }

	// RVA: 0x3975180 Offset: 0x3975180 VA: 0x3975180
	public void set_Vector3Value(LDPLKBOAPJG value) { }

	// RVA: 0x39751FC Offset: 0x39751FC VA: 0x39751FC
	public bool ShouldSerializeVector3Value() { }

	// RVA: 0x397520C Offset: 0x397520C VA: 0x397520C
	public void ResetVector3Value() { }

	// RVA: 0x397521C Offset: 0x397521C VA: 0x397521C
	public string get_EntityRefValue() { }

	// RVA: 0x39752B4 Offset: 0x39752B4 VA: 0x39752B4
	public void set_EntityRefValue(string value) { }

	// RVA: 0x3975330 Offset: 0x3975330 VA: 0x3975330
	public bool ShouldSerializeEntityRefValue() { }

	// RVA: 0x3975340 Offset: 0x3975340 VA: 0x3975340
	public void ResetEntityRefValue() { }

	// RVA: 0x3975350 Offset: 0x3975350 VA: 0x3975350
	public NPDLHBLLKAP get_QuaternionValue() { }

	// RVA: 0x39753F0 Offset: 0x39753F0 VA: 0x39753F0
	public void set_QuaternionValue(NPDLHBLLKAP value) { }

	// RVA: 0x397546C Offset: 0x397546C VA: 0x397546C
	public bool ShouldSerializeQuaternionValue() { }

	// RVA: 0x397547C Offset: 0x397547C VA: 0x397547C
	public void ResetQuaternionValue() { }

	// RVA: 0x397548C Offset: 0x397548C VA: 0x397548C
	public MELOBFDJIPM get_Vector2Value() { }

	// RVA: 0x397552C Offset: 0x397552C VA: 0x397552C
	public void set_Vector2Value(MELOBFDJIPM value) { }

	// RVA: 0x39755A8 Offset: 0x39755A8 VA: 0x39755A8
	public bool ShouldSerializeVector2Value() { }

	// RVA: 0x39755B8 Offset: 0x39755B8 VA: 0x39755B8
	public void ResetVector2Value() { }

	// RVA: 0x39755C8 Offset: 0x39755C8 VA: 0x39755C8
	public string get_LocStringValue() { }

	// RVA: 0x3975660 Offset: 0x3975660 VA: 0x3975660
	public void set_LocStringValue(string value) { }

	// RVA: 0x39756DC Offset: 0x39756DC VA: 0x39756DC
	public bool ShouldSerializeLocStringValue() { }

	// RVA: 0x39756EC Offset: 0x39756EC VA: 0x39756EC
	public void ResetLocStringValue() { }

	// RVA: 0x39756FC Offset: 0x39756FC VA: 0x39756FC
	public bool get_IsMap() { }

	// RVA: 0x3975748 Offset: 0x3975748 VA: 0x3975748
	public void set_IsMap(bool value) { }

	// RVA: 0x39757C4 Offset: 0x39757C4 VA: 0x39757C4
	public bool ShouldSerializeIsMap() { }

	// RVA: 0x39757D4 Offset: 0x39757D4 VA: 0x39757D4
	public void ResetIsMap() { }

	// RVA: 0x39757E4 Offset: 0x39757E4 VA: 0x39757E4
	public bool get_IsFuncPoint() { }

	// RVA: 0x3975830 Offset: 0x3975830 VA: 0x3975830
	public void set_IsFuncPoint(bool value) { }

	// RVA: 0x39758AC Offset: 0x39758AC VA: 0x39758AC
	public bool ShouldSerializeIsFuncPoint() { }

	// RVA: 0x39758BC Offset: 0x39758BC VA: 0x39758BC
	public void ResetIsFuncPoint() { }

	// RVA: 0x39758CC Offset: 0x39758CC VA: 0x39758CC
	public bool get_IsInt64() { }

	// RVA: 0x3975918 Offset: 0x3975918 VA: 0x3975918
	public void set_IsInt64(bool value) { }

	// RVA: 0x3975994 Offset: 0x3975994 VA: 0x3975994
	public bool ShouldSerializeIsInt64() { }

	// RVA: 0x39759A4 Offset: 0x39759A4 VA: 0x39759A4
	public void ResetIsInt64() { }

	// RVA: 0x39759B4 Offset: 0x39759B4 VA: 0x39759B4
	public PEMBJICGCGE get_BigFloatValue() { }

	// RVA: 0x3975A54 Offset: 0x3975A54 VA: 0x3975A54
	public void set_BigFloatValue(PEMBJICGCGE value) { }

	// RVA: 0x3975AD0 Offset: 0x3975AD0 VA: 0x3975AD0
	public bool ShouldSerializeBigFloatValue() { }

	// RVA: 0x3975AE0 Offset: 0x3975AE0 VA: 0x3975AE0
	public void ResetBigFloatValue() { }
}
