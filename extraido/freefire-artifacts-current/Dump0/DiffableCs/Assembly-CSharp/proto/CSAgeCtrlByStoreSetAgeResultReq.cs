// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSAgeCtrlByStoreSetAgeResultReq // TypeDefIndex: 9964
{

	// Fields
	[ProtoMember(1)]
	public EAntiAddiction.AgeCtrlResult age_result; // 0x10
	[ProtoMember(2)]
	public uint min_age; // 0x14
	[ProtoMember(3)]
	public uint max_age; // 0x18
	[ProtoMember(4)]
	[DefaultValue("")]
	public string install_id; // 0x20

	// Methods

	// RVA: 0x3DB6958 Offset: 0x3DB6958 VA: 0x3DB6958
	public void .ctor() { }
}
