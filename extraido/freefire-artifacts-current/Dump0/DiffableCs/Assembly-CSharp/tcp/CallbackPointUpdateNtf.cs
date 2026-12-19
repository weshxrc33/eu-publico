// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class CallbackPointUpdateNtf // TypeDefIndex: 1754
{

	// Fields
	[ProtoMember(1)]
	public uint delta_points; // 0x10
	[ProtoMember(2)]
	public uint total_points; // 0x14
	[ProtoMember(3)]
	public List<ReturnerGamePlayedInfo> returner_infos; // 0x18

	// Methods

	// RVA: 0x2202410 Offset: 0x2202410 VA: 0x2202410
	public void .ctor() { }
}
