// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSHelpTrea25BGridReq // TypeDefIndex: 9925
{

	// Fields
	[ProtoMember(1)]
	public ulong target_account_id; // 0x10
	[ProtoMember(2)]
	public uint map_id; // 0x18
	[ProtoMember(3)]
	public int grid_index; // 0x1C
	[ProtoMember(4)]
	[DefaultValue("")]
	public string self_nickname; // 0x20

	// Methods

	// RVA: 0x3DB5EF0 Offset: 0x3DB5EF0 VA: 0x3DB5EF0
	public void .ctor() { }
}
