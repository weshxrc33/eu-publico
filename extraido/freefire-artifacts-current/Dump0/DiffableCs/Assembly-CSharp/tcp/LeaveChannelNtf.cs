// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class LeaveChannelNtf // TypeDefIndex: 1635
{

	// Fields
	[ProtoMember(1)]
	public ulong channel_id; // 0x10
	[ProtoMember(2)]
	public uint channel_type; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string channel_lang; // 0x20

	// Methods

	// RVA: 0x2201068 Offset: 0x2201068 VA: 0x2201068
	public void .ctor() { }
}
