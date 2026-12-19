// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class BPExpShareInfo // TypeDefIndex: 8274
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public uint receive_times; // 0x18
	[ProtoMember(3)]
	public bool can_send; // 0x1C
	[ProtoMember(4)]
	public bool can_claim; // 0x1D

	// Methods

	// RVA: 0x3BB08B8 Offset: 0x3BB08B8 VA: 0x3BB08B8
	public void .ctor() { }
}
