// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetWinterLand25BInfoReq // TypeDefIndex: 9767
{

	// Fields
	[ProtoMember(1)]
	public CSGetWinterLand25BInfoReq.EDreamLimitedType dlt; // 0x10

	// Methods

	// RVA: 0x3DB2C80 Offset: 0x3DB2C80 VA: 0x3DB2C80
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum EDreamLimitedType // TypeDefIndex: 9766
{

	// Fields
	public int value__; // 0x0
	public const CSGetWinterLand25BInfoReq.EDreamLimitedType DLT_HIGH = 0;
	public const CSGetWinterLand25BInfoReq.EDreamLimitedType DLT_MID = 1;
	public const CSGetWinterLand25BInfoReq.EDreamLimitedType DLT_LOW = 2;
}
