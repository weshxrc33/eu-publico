// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ELbs // TypeDefIndex: 7441
{

	// Methods

	// RVA: 0x3A93124 Offset: 0x3A93124 VA: 0x3A93124
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum BanOperation // TypeDefIndex: 7439
{

	// Fields
	public int value__; // 0x0
	public const ELbs.BanOperation BanOperation_None = 0;
	public const ELbs.BanOperation BanOperation_Ban = 1;
	public const ELbs.BanOperation BanOperation_UnBan = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum HideDistance // TypeDefIndex: 7440
{

	// Fields
	public int value__; // 0x0
	public const ELbs.HideDistance HideDistance_NONE = 0;
	public const ELbs.HideDistance HideDistance_HIDE = 1;
}
