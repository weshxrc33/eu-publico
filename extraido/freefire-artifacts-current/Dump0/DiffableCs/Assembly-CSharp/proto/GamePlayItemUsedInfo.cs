// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class GamePlayItemUsedInfo // TypeDefIndex: 7392
{

	// Fields
	[ProtoMember(1)]
	public uint used_item_id; // 0x10
	[ProtoMember(2)]
	public GamePlayItemUsedInfo.ItemType used_item_type; // 0x14
	[ProtoMember(3)]
	public uint effect_value; // 0x18

	// Methods

	// RVA: 0x3A91F24 Offset: 0x3A91F24 VA: 0x3A91F24
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ItemType // TypeDefIndex: 7391
{

	// Fields
	public int value__; // 0x0
	public const GamePlayItemUsedInfo.ItemType None = 0;
	public const GamePlayItemUsedInfo.ItemType UsedCount = 1;
	public const GamePlayItemUsedInfo.ItemType InflictDamage = 2;
	public const GamePlayItemUsedInfo.ItemType BlockDamage = 3;
	public const GamePlayItemUsedInfo.ItemType GetIIVItemCount = 4;
	public const GamePlayItemUsedInfo.ItemType KillCount = 5;
	public const GamePlayItemUsedInfo.ItemType AssistCount = 6;
	public const GamePlayItemUsedInfo.ItemType EarnCoins = 7;
}
