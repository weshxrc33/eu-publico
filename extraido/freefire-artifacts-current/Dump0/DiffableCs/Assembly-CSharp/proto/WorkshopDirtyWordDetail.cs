// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WorkshopDirtyWordDetail // TypeDefIndex: 7085
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string dirty_word; // 0x10
	[ProtoMember(2)]
	public uint start; // 0x18
	[ProtoMember(3)]
	public uint end; // 0x1C
	[DefaultValue("")]
	[ProtoMember(4)]
	public string rule; // 0x20
	[ProtoMember(5)]
	[DefaultValue("")]
	public string lang; // 0x28

	// Methods

	// RVA: 0x3A8BAAC Offset: 0x3A8BAAC VA: 0x3A8BAAC
	public void .ctor() { }
}
