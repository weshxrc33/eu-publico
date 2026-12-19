// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AutoQuickChat : SingletonModule<AutoQuickChat> // TypeDefIndex: 24365
{

	// Fields
	public const uint CS_MAXEP_ITEMID = 8013;
	public const uint CS_EPSPEEDUP_ITEMID = 8014;
	public const uint CS_SPEEDUP_ITEMID = 8015;
	public const uint CS_EXTRA_MEDKIT = 8016;
	private Dictionary<uint, float> m_ChatCDMap; // 0x18
	private Dictionary<uint, float> m_AutoEventCDMap; // 0x20

	// Methods

	// RVA: 0x437CEE4 Offset: 0x437CEE4 VA: 0x437CEE4 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x437CF40 Offset: 0x437CF40 VA: 0x437CF40 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x437CFF4 Offset: 0x437CFF4 VA: 0x437CFF4
	public void SendAutoQuickChatAnyMode(NBMFIBOGNDN actionIndex, uint targetId) { }

	// RVA: 0x437D360 Offset: 0x437D360 VA: 0x437D360
	public void SendAutoQuickChat(NBMFIBOGNDN actionIndex, CJBEPEOJHAE gameMode, uint itemDataID = 0, uint param4 = 0) { }

	// RVA: 0x437D584 Offset: 0x437D584 VA: 0x437D584
	public void RefreshAutoQuickChatCD(NBMFIBOGNDN autoChatId) { }

	// RVA: 0x437D7E4 Offset: 0x437D7E4 VA: 0x437D7E4
	public bool IsSyncAutoQuickChatInCD(NBMFIBOGNDN quickChatID) { }

	// RVA: 0x437D108 Offset: 0x437D108 VA: 0x437D108
	public bool IsAutoQuickChatInCD(NBMFIBOGNDN quickChatID) { }

	// RVA: 0x437D8CC Offset: 0x437D8CC VA: 0x437D8CC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EAutoChatEventType // TypeDefIndex: 24364
{

	// Fields
	public int value__; // 0x0
	public const AutoQuickChat.EAutoChatEventType None = 0;
	public const AutoQuickChat.EAutoChatEventType PersonPassive = 1;
	public const AutoQuickChat.EAutoChatEventType PersonActive = 2;
	public const AutoQuickChat.EAutoChatEventType TeamCommon = 3;
}
