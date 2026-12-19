// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class RoomBPOrderInfo // TypeDefIndex: 2184
{

	// Fields
	[ProtoMember(1)]
	public uint team_index; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public ulong[] account_ids; // 0x18

	// Methods

	// RVA: 0x220DA34 Offset: 0x220DA34 VA: 0x220DA34
	public void .ctor() { }
}
