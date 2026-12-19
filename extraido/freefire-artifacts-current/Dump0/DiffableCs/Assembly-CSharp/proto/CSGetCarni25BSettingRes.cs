// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetCarni25BSettingRes // TypeDefIndex: 9889
{

	// Fields
	[ProtoMember(1)]
	public List<BigEventProgressAwardDesc> progress_awards; // 0x10
	[ProtoMember(2)]
	public BigEventProgressCycleAwardDesc cycle_award; // 0x18
	[ProtoMember(3)]
	public Carni25BSettingDesc settings; // 0x20
	[ProtoMember(4)]
	public List<Carni25BPlayerEventDesc> events; // 0x28
	[ProtoMember(5)]
	public List<Carni25BProgressDesc> progresses; // 0x30
	[ProtoMember(6)]
	public List<Carni25BChatDesc> chats; // 0x38

	// Methods

	// RVA: 0x3DB54C0 Offset: 0x3DB54C0 VA: 0x3DB54C0
	public void .ctor() { }
}
