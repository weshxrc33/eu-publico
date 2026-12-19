// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelVBadgeBroadcast : UIBaseModel // TypeDefIndex: 27413
{

	// Fields
	public const uint PropID_PlayerLikeCountUpdated = 4;
	public const uint PropID_CurrentBroadcastChanged = 8;
	private Dictionary<uint, UIModelVBadgeBroadcast.VBadgeBroadcastData> m_VBadgePlayerDict; // 0x20
	private UIModelVBadgeBroadcast.VBadgeBroadcastData m_CurrentBroadcast; // 0x28
	private const float BROADCAST_DISPLAY_DURATION = 4;

	// Properties
	public UIModelVBadgeBroadcast.VBadgeBroadcastData CurrentBroadcast { get; }
	public float BroadcastDuration { get; }

	// Methods

	// RVA: 0x4DC82F0 Offset: 0x4DC82F0 VA: 0x4DC82F0
	public UIModelVBadgeBroadcast.VBadgeBroadcastData get_CurrentBroadcast() { }

	// RVA: 0x4DC8350 Offset: 0x4DC8350 VA: 0x4DC8350
	public float get_BroadcastDuration() { }

	// RVA: 0x4DC83B0 Offset: 0x4DC83B0 VA: 0x4DC83B0 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4DC8410 Offset: 0x4DC8410 VA: 0x4DC8410 Slot: 4
	public override void Init() { }

	// RVA: 0x4DC8474 Offset: 0x4DC8474 VA: 0x4DC8474 Slot: 8
	public override void Login(object[] data) { }

	// RVA: 0x4DC858C Offset: 0x4DC858C VA: 0x4DC858C Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4DC8604 Offset: 0x4DC8604 VA: 0x4DC8604 Slot: 12
	protected override void OnSceneChange(object[] data) { }

	// RVA: 0x4DC866C Offset: 0x4DC866C VA: 0x4DC866C
	public void OnReceiveVBadgeBroadcast(uint playerID, string playerName, uint role, uint badgeType, uint badgeSubType) { }

	// RVA: 0x4DC89D8 Offset: 0x4DC89D8 VA: 0x4DC89D8
	public void ClearCurrentBroadcast() { }

	// RVA: 0x4DC84EC Offset: 0x4DC84EC VA: 0x4DC84EC
	private void ClearAllData() { }

	// RVA: 0x4DC8A40 Offset: 0x4DC8A40 VA: 0x4DC8A40
	public void .ctor() { }

	// RVA: 0x4DC8ACC Offset: 0x4DC8ACC VA: 0x4DC8ACC
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x4DC8AD4 Offset: 0x4DC8AD4 VA: 0x4DC8AD4
	public void <>iFixBaseProxy_Login(object[] P0) { }

	// RVA: 0x4DC8ADC Offset: 0x4DC8ADC VA: 0x4DC8ADC
	public void <>iFixBaseProxy_Logout(object[] P0) { }

	// RVA: 0x4DC8AE4 Offset: 0x4DC8AE4 VA: 0x4DC8AE4
	public void <>iFixBaseProxy_OnSceneChange(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class VBadgeBroadcastData // TypeDefIndex: 27412
{

	// Fields
	public uint PlayerID; // 0x10
	public string PlayerName; // 0x18
	public uint BadgeType; // 0x20
	public uint BadgeSubType; // 0x24
	public uint LikeCount; // 0x28
	public float ReceiveTime; // 0x2C
	public uint Role; // 0x30

	// Methods

	// RVA: 0x4DC89D0 Offset: 0x4DC89D0 VA: 0x4DC89D0
	public void .ctor() { }
}
