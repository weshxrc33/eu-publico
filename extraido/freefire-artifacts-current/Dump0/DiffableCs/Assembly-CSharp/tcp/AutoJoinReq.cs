// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class AutoJoinReq // TypeDefIndex: 1669
{

	// Fields
	[ProtoMember(1)]
	public ulong clan_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string clan_channel_secret; // 0x18

	// Methods

	// RVA: 0x22016FC Offset: 0x22016FC VA: 0x22016FC
	public void .ctor() { }
}
