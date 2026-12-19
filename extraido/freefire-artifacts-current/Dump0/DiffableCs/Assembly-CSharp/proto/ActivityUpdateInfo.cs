// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ActivityUpdateInfo // TypeDefIndex: 7224
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public uint data; // 0x14
	[ProtoMember(3)]
	public uint state; // 0x18
	[DefaultValue("")]
	[ProtoMember(4)]
	public string context; // 0x20
	[ProtoMember(5, IsPacked = true)]
	public uint[] multi_states; // 0x28

	// Methods

	// RVA: 0x3A8E9C8 Offset: 0x3A8E9C8 VA: 0x3A8E9C8
	public void .ctor() { }
}
