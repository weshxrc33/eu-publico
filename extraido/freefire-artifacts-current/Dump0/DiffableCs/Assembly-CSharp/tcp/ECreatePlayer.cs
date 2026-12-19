// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class ECreatePlayer // TypeDefIndex: 2335
{

	// Methods

	// RVA: 0x22109FC Offset: 0x22109FC VA: 0x22109FC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ErrCode // TypeDefIndex: 2334
{

	// Fields
	public int value__; // 0x0
	public const ECreatePlayer.ErrCode ErrCode_NORMAL = 0;
	public const ECreatePlayer.ErrCode ErrCode_NEGATIVE_GEMS = 1;
	public const ECreatePlayer.ErrCode ErrCode_CSRANKING_BANNED = 2;
	public const ECreatePlayer.ErrCode ErrCode_RANKING_BANNED = 3;
	public const ECreatePlayer.ErrCode ErrCode_GROUP_BANNED = 4;
	public const ECreatePlayer.ErrCode ErrCode_HIPPO_IN_GAMESERVER = 5;
	public const ECreatePlayer.ErrCode ErrCode_HIPPO_BAG_CAPACITY = 6;
	public const ECreatePlayer.ErrCode ErrCode_CS_PEAK_HACKER_BANNED = 7;
}
