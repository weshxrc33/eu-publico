// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CustomCardInfo // TypeDefIndex: 9289
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public uint num; // 0x14
	[ProtoMember(3)]
	public CustomCardInfo.WishState state; // 0x18

	// Methods

	// RVA: 0x3CB1074 Offset: 0x3CB1074 VA: 0x3CB1074
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum WishState // TypeDefIndex: 9288
{

	// Fields
	public int value__; // 0x0
	public const CustomCardInfo.WishState NONE = 0;
	public const CustomCardInfo.WishState WISH = 1;
	public const CustomCardInfo.WishState RECEIVE = 2;
}
