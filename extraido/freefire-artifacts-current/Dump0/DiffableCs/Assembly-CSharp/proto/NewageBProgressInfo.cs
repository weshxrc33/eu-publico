// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class NewageBProgressInfo // TypeDefIndex: 7214
{

	// Fields
	[ProtoMember(1)]
	public uint cur_progress; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] claimed_progress; // 0x18

	// Methods

	// RVA: 0x3A8E100 Offset: 0x3A8E100 VA: 0x3A8E100
	public void .ctor() { }
}
