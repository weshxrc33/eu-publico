// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetJSSysSettingRes // TypeDefIndex: 10146
{

	// Fields
	[ProtoMember(1)]
	public List<BigEventProgressAwardDesc> progress_awards; // 0x10
	[ProtoMember(2)]
	public BigEventProgressCycleAwardDesc cycle_award; // 0x18
	[ProtoMember(3)]
	public JSSysSettingDesc settings; // 0x20
	[ProtoMember(4)]
	public List<JSSysEventSettingDesc> events; // 0x28
	[ProtoMember(5)]
	public List<JSSysCollectionSettingDesc> collection_events; // 0x30

	// Methods

	// RVA: 0x3DBB100 Offset: 0x3DBB100 VA: 0x3DBB100
	public void .ctor() { }
}
