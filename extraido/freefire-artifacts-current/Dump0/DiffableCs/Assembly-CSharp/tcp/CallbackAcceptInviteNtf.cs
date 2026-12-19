// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class CallbackAcceptInviteNtf // TypeDefIndex: 1756
{

	// Fields
	[ProtoMember(1)]
	public ulong returner_id; // 0x10
	[ProtoMember(2)]
	public uint total_points; // 0x18
	[ProtoMember(3)]
	public uint delta_points; // 0x1C

	// Methods

	// RVA: 0x22024A4 Offset: 0x22024A4 VA: 0x22024A4
	public void .ctor() { }
}
