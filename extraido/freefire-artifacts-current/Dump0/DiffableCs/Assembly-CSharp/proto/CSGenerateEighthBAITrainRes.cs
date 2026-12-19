// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGenerateEighthBAITrainRes // TypeDefIndex: 9665
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string ai_train; // 0x10
	[ProtoMember(2)]
	public List<CSGetEighthBInfoRes.AITrainsInfo> ai_trains; // 0x18
	[ProtoMember(3)]
	public uint ai_generate_times; // 0x20

	// Methods

	// RVA: 0x3DB091C Offset: 0x3DB091C VA: 0x3DB091C
	public void .ctor() { }
}
