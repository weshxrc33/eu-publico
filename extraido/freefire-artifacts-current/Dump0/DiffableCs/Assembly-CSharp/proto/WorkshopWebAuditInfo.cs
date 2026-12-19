// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WorkshopWebAuditInfo // TypeDefIndex: 7127
{

	// Fields
	[ProtoMember(1, IsPacked = true)]
	public uint[] toxic_idx; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string toxic_content; // 0x18
	[ProtoMember(3)]
	public List<string> toxic_reasons; // 0x20
	[ProtoMember(4)]
	public uint toxic_location; // 0x28

	// Methods

	// RVA: 0x3A8D304 Offset: 0x3A8D304 VA: 0x3A8D304
	public void .ctor() { }
}
