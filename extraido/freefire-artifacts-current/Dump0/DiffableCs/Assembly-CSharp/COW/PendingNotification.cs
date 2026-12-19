// Dll : Assembly-CSharp.dll
// Namespace: COW
public class PendingNotification // TypeDefIndex: 24454
{

	// Fields
	public HMGPJFPFGNN KillerId; // 0x10
	public HMGPJFPFGNN BeKillerId; // 0x28
	public string m_KillerName; // 0x40
	public static string EllipsisName; // 0x0
	public string m_BeKilledName; // 0x48
	public string WeaponName; // 0x50
	public string KillerNameColor; // 0x58
	public string BeKilledNameColor; // 0x60
	public bool ShowKillBonus; // 0x68
	public string BattleInfo; // 0x70
	public EPendingNotificationType InfoType; // 0x78
	public uint SkinItemId; // 0x7C
	public uint WeaponID; // 0x80
	public float DefaultVisibleTime; // 0x84
	public uint KillerRole; // 0x88
	public uint BeKilledRole; // 0x8C
	public bool KillerHasEP; // 0x90
	public bool VictimHasEP; // 0x91
	public byte KillerFFWSFlag; // 0x92
	public byte BeKilledFFWSFlag; // 0x93
	public uint KillStacks; // 0x94
	public BadgeInfoInGame KillBadgeInfo; // 0x98
	public BadgeInfoInGame BeKillBadgeInfo; // 0xA0
	public string KillBadgeSpriteName; // 0xA8
	public string BeKillBadgeSpriteName; // 0xB0
	public ResourceID KillBadgeVFX; // 0xB8
	public ResourceID BeKillBadgeVFX; // 0xBC

	// Properties
	public string KillerName { get; set; }
	public string BeKilledName { get; set; }

	// Methods

	// RVA: 0x43C0328 Offset: 0x43C0328 VA: 0x43C0328
	private string GetPlayerName(string mName, HMGPJFPFGNN playerID, BadgeInfoInGame badgeInfo, bool hasEP, bool iskiller, byte flagID) { }

	// RVA: 0x43C0788 Offset: 0x43C0788 VA: 0x43C0788
	public void set_KillerName(string value) { }

	// RVA: 0x43C07F8 Offset: 0x43C07F8 VA: 0x43C07F8
	public string get_KillerName() { }

	// RVA: 0x43C0890 Offset: 0x43C0890 VA: 0x43C0890
	public void set_BeKilledName(string value) { }

	// RVA: 0x43C0900 Offset: 0x43C0900 VA: 0x43C0900
	public string get_BeKilledName() { }

	// RVA: 0x43C0998 Offset: 0x43C0998 VA: 0x43C0998
	public void Reset() { }

	// RVA: 0x43C0B94 Offset: 0x43C0B94 VA: 0x43C0B94
	public void RefreshPrimeIcon() { }

	// RVA: 0x43C0F5C Offset: 0x43C0F5C VA: 0x43C0F5C
	public static string GetFFWSNotificationIcon(int flagID) { }

	// RVA: 0x43C102C Offset: 0x43C102C VA: 0x43C102C
	public void .ctor() { }

	// RVA: 0x43C11D8 Offset: 0x43C11D8 VA: 0x43C11D8
	private static void .cctor() { }
}
