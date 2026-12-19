// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSConsumeNinthSysTokenRes // TypeDefIndex: 10078
{

	// Fields
	[ProtoMember(1)]
	public uint cur_progress; // 0x10
	[ProtoMember(2)]
	public ExchangeChangeData rewards; // 0x18
	[ProtoMember(3, IsPacked = true)]
	public uint[] claimed_privilege_ids; // 0x20
	[ProtoMember(4)]
	public uint guaranteed_draw_count; // 0x28

	// Methods

	// RVA: 0x3DBA3E4 Offset: 0x3DBA3E4 VA: 0x3DBA3E4
	public void .ctor() { }
}
