// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetSeventhBInfoRes // TypeDefIndex: 9443
{

	// Fields
	[ProtoMember(1)]
	public uint cur_progress; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] claimed_progress; // 0x18
	[ProtoMember(3)]
	public SeventhBAccountInfo info; // 0x20

	// Methods

	// RVA: 0x3DAC2A0 Offset: 0x3DAC2A0 VA: 0x3DAC2A0
	public void .ctor() { }
}
