// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class EPresence // TypeDefIndex: 2053
{

	// Methods

	// RVA: 0x220BA4C Offset: 0x220BA4C VA: 0x220BA4C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Proto // TypeDefIndex: 2050
{

	// Fields
	public int value__; // 0x0
	public const EPresence.Proto Proto_NONE = 0;
	public const EPresence.Proto Proto_PRESENCELIST = 1;
	public const EPresence.Proto Proto_CHANGESOCIALSTATUS = 2;
	public const EPresence.Proto Proto_CHANGESOCIALSTATUS_SUCCESS_NTF = 3;
	public const EPresence.Proto Proto_CHANGECRAFTLANDEDITMAPSTATUS = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ErrCode // TypeDefIndex: 2051
{

	// Fields
	public int value__; // 0x0
	public const EPresence.ErrCode ErrCode_SUSS = 0;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum PresenceListType // TypeDefIndex: 2052
{

	// Fields
	public int value__; // 0x0
	public const EPresence.PresenceListType PresenceListType_NONE = 0;
	public const EPresence.PresenceListType PresenceListType_FRIEND = 1;
	public const EPresence.PresenceListType PresenceListType_CLAN = 2;
}
