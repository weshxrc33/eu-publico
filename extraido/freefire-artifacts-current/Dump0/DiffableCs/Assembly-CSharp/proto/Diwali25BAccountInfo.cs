// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class Diwali25BAccountInfo // TypeDefIndex: 9713
{

	// Fields
	[ProtoMember(1)]
	public List<Diwali25BAccountInfo.Rangoli> rangoli_list; // 0x10
	[ProtoMember(2)]
	public uint apply_rangoli_id; // 0x18

	// Methods

	// RVA: 0x3DB1EB0 Offset: 0x3DB1EB0 VA: 0x3DB1EB0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class Rangoli // TypeDefIndex: 9712
{

	// Fields
	[ProtoMember(1)]
	public uint pattern_type; // 0x10
	[ProtoMember(2)]
	public uint id; // 0x14

	// Methods

	// RVA: 0x3DB1F3C Offset: 0x3DB1F3C VA: 0x3DB1F3C
	public void .ctor() { }
}
