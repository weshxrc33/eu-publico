// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class ELbs // TypeDefIndex: 1922
{

	// Methods

	// RVA: 0x220A00C Offset: 0x220A00C VA: 0x220A00C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Proto // TypeDefIndex: 1920
{

	// Fields
	public int value__; // 0x0
	public const ELbs.Proto Proto_NONE = 0;
	public const ELbs.Proto Proto_UPDATE_LBS_BAN_INFO_NTF = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum BanOperation // TypeDefIndex: 1921
{

	// Fields
	public int value__; // 0x0
	public const ELbs.BanOperation BanOperation_NONE = 0;
	public const ELbs.BanOperation BanOperation_BAN = 1;
	public const ELbs.BanOperation BanOperation_UNBAN = 2;
}
