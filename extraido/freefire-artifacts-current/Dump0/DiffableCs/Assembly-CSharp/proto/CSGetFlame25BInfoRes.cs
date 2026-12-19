// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetFlame25BInfoRes // TypeDefIndex: 9800
{

	// Fields
	[ProtoMember(1)]
	public uint cur_progress; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] claimed_progress; // 0x18
	[ProtoMember(3)]
	public Flame25BAccountInfo self_info; // 0x20
	[ProtoMember(4)]
	public Flame25BGlobalInfo global_info; // 0x28
	[ProtoMember(5)]
	public Flame25BFFWSEventInfo ffws_events; // 0x30

	// Methods

	// RVA: 0x3DB39B8 Offset: 0x3DB39B8 VA: 0x3DB39B8
	public void .ctor() { }
}
