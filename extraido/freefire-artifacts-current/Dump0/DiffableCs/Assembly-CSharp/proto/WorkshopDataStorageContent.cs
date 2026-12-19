// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WorkshopDataStorageContent // TypeDefIndex: 7100
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string key; // 0x10
	[ProtoMember(2)]
	public uint key_size; // 0x18
	[ProtoMember(3)]
	public byte[] value; // 0x20
	[ProtoMember(4)]
	public uint value_size; // 0x28
	[ProtoMember(5)]
	public long update_time; // 0x30
	[ProtoMember(6)]
	[DefaultValue("")]
	public string account_id; // 0x38
	[ProtoMember(7)]
	[DefaultValue("")]
	public string index_id; // 0x40
	[ProtoMember(8)]
	public byte[] old_value; // 0x48
	[ProtoMember(9)]
	public long old_update_time; // 0x50

	// Methods

	// RVA: 0x3A8C4D8 Offset: 0x3A8C4D8 VA: 0x3A8C4D8
	public void .ctor() { }
}
