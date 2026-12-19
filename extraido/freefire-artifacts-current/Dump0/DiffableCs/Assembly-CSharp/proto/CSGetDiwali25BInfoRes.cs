// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetDiwali25BInfoRes // TypeDefIndex: 9715
{

	// Fields
	[ProtoMember(1)]
	public uint cur_progress; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] claimed_progress; // 0x18
	[ProtoMember(3)]
	public Diwali25BAccountInfo account_info; // 0x20

	// Methods

	// RVA: 0x3DB1FD0 Offset: 0x3DB1FD0 VA: 0x3DB1FD0
	public void .ctor() { }
}
