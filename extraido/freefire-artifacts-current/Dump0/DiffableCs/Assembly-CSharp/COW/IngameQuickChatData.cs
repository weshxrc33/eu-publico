// Dll : Assembly-CSharp.dll
// Namespace: COW
public class IngameQuickChatData : CSVBaseData // TypeDefIndex: 11574
{

	// Fields
	public static readonly uint Normal_ID_Request_Help_Me; // 0x0
	public static readonly uint Normal_ID_Request_Need_Medkit; // 0x4
	public static readonly uint Normal_ID_Request_Need_Gun; // 0x8
	public static readonly uint Special_ID_DeadBox; // 0xC
	public static readonly uint Special_ID_LevelObject; // 0x10
	public static readonly uint Special_ID_PickUp; // 0x14
	public static readonly uint Special_ID_Location; // 0x18
	public static readonly uint Special_ID_PlayerMeteoriteAirdrop; // 0x1C
	public static readonly uint Special_ID_NoticeEnemy; // 0x20
	public static readonly uint Special_ID_NoticeEnemyKnockDown; // 0x24
	public static readonly uint Special_ID_NoticeEnemyDead; // 0x28
	public static readonly uint Special_ID_House_Point; // 0x2C
	public static readonly uint Special_ID_House_Enemy; // 0x30
	public static readonly uint Special_ID_SafeZoneLocation; // 0x34
	public static readonly uint Special_ID_NoticeEnemyNear; // 0x38
	public static readonly uint Special_ID_NoticeEnemyFar; // 0x3C
	public static readonly uint Special_ID_TeamRally; // 0x40
	public static readonly uint Special_ID_Request_Help_Purchase; // 0x44
	public static readonly uint Special_ID_Response_Help_Purchase; // 0x48
	public static readonly uint Special_ID_Request_Friendly_Interaction; // 0x4C
	public static readonly uint Special_ID_Request_Enemy_Down; // 0x50
	public static readonly uint Special_ID_Request_Another_Down; // 0x54
	public static readonly uint Special_ID_Request_Enemy_Killed; // 0x58
	public static readonly uint Special_ID_Request_Another_Killed; // 0x5C
	public static readonly uint Special_ID_Request_AirDrop; // 0x60
	public static readonly uint Special_ID_Request_Have_Token; // 0x64
	public static readonly uint Special_ID_Request_Weapon_Equiped; // 0x68
	public static readonly uint Special_ID_Request_Need_ItemName; // 0x6C
	public static readonly uint Special_ID_Request_Has_Item; // 0x70
	public static readonly uint Special_ID_Request_ActiveSkill_In_CD; // 0x74
	public static readonly uint Special_ID_Request_ActiveSkill_OK; // 0x78
	public static readonly uint Special_ID_Request_HP_Full; // 0x7C
	public static readonly uint Special_ID_Request_HP_Not_Full; // 0x80
	public static readonly uint Special_ID_Request_Need_Token; // 0x84
	public static readonly uint Special_ID_Request_Need_Ammo; // 0x88
	public static readonly uint Special_ID_Request_Need_Equip; // 0x8C
	public static readonly uint Special_ID_Request_HasIceWallAndNeed; // 0x90
	public static readonly uint Special_ID_Request_FillIceWall; // 0x94
	public static readonly uint Special_ID_Request_FillIceWallFull; // 0x98
	public static readonly uint Special_ID_Request_CreatePortal; // 0x9C
	public static readonly uint Special_ID_Request_FirstPickupWeapon; // 0xA0
	public static readonly uint Special_ID_Request_CoinNotEnough; // 0xA4
	public static readonly uint Special_ID_Request_TreasuryOccupyProgress; // 0xA8
	public static readonly uint Special_ID_Request_LockAirDropOccupyProgress; // 0xAC
	public static readonly uint Special_ID_Request_Haved_Token; // 0xB0
	public static readonly uint Special_ID_Waiting_Thumb_Up; // 0xB4
	public static readonly uint Special_ID_Request_ItemGenerator; // 0xB8
	public static readonly string Special_ID_GoodWork; // 0xC0
	public static readonly uint Special_ID_Request_TechDevice_In_CD; // 0xC8
	public static readonly uint Special_ID_Request_TechDevice_OK; // 0xCC
	public static readonly uint Special_ID_Response_HealRobot_Rescue; // 0xD0
	public static readonly uint Special_ID_Request_GotWishCoin; // 0xD4
	public static readonly uint Special_ID_Request_Observer_ReviveMe; // 0xD8
	public static readonly uint Special_ID_PickUp_AdvancedWeapon; // 0xDC
	public static readonly uint Special_ID_PickUp_AdvancedArmor; // 0xE0
	public static readonly uint Special_ID_PickUp_AdvancedHelmet; // 0xE4
	public static readonly uint Special_ID_NearbyEnemySnowOwl; // 0xE8
	public static readonly uint Special_ID_Location_TreasureHuntMap; // 0xEC
	public static readonly uint Special_ID_Location_ParachutingPOI; // 0xF0
	public static readonly uint Special_ID_TreasureHunt_UnderTreasuryOpen; // 0xF4
	public uint m_ID; // 0x10
	public EQuickChatBasicTab m_Tab; // 0x14
	public EQuickChatCategory m_Category; // 0x18
	public string m_MessageKey; // 0x20
	public string m_SoundResourceName; // 0x28
	public uint SamoOrder; // 0x30
	public string ResponseIcon; // 0x38
	public string ResponseKey; // 0x40
	public uint ResponseMessageId; // 0x48
	public int[] ResponseForwardArr; // 0x50
	public int SoundDistance; // 0x58

	// Methods

	// RVA: 0x4B39DA0 Offset: 0x4B39DA0 VA: 0x4B39DA0
	public static bool IsMarkPickupItemQuickChat(uint chatId) { }

	// RVA: 0x4B39EF8 Offset: 0x4B39EF8 VA: 0x4B39EF8 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4B39F54 Offset: 0x4B39F54 VA: 0x4B39F54 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x4B3A360 Offset: 0x4B3A360 VA: 0x4B3A360
	public static EQuickChatCategory IntToCategory(uint categoryInt) { }

	// RVA: 0x4B3A3DC Offset: 0x4B3A3DC VA: 0x4B3A3DC
	public void .ctor() { }

	// RVA: 0x4B3A464 Offset: 0x4B3A464 VA: 0x4B3A464
	private static void .cctor() { }

	// RVA: 0x4B3A584 Offset: 0x4B3A584 VA: 0x4B3A584
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4B3A5D0 Offset: 0x4B3A5D0 VA: 0x4B3A5D0
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ResponseForwardType // TypeDefIndex: 11573
{

	// Fields
	public int value__; // 0x0
	public const IngameQuickChatData.ResponseForwardType None = 0;
	public const IngameQuickChatData.ResponseForwardType IsDead = 1;
	public const IngameQuickChatData.ResponseForwardType IsKnockDown = 2;
}
