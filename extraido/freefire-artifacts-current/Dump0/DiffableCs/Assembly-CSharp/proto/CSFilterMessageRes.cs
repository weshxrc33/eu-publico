// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSFilterMessageRes // TypeDefIndex: 7687
{

	// Fields
	[ProtoMember(1)]
	public bool is_dirty; // 0x10
	[ProtoMember(2)]
	public List<string> dirty_words; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string filtered_text; // 0x20

	// Methods

	// RVA: 0x3A98E24 Offset: 0x3A98E24 VA: 0x3A98E24
	public void .ctor() { }
}
