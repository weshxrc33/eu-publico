// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCPlayerRepItem // TypeDefIndex: 14084
{

	// Fields
	public const int PROP_ID_HP = -14000;
	public const int PROP_ID_HPMAX = -14001;
	public const int PROP_ID_ISAI = -14002;
	public const int PROP_ID_STATE = -14003;
	public const int PROP_ID_LASTSURVIVALTIME = -14004;
	public const int PROP_ID_GODSTATE = -14005;
	public const int PROP_ID_HOSTTEAMENTITY = -14006;
	public const int PROP_ID_LASTCHECKPOINTID = -14007;
	public const int PROP_ID_NEXTCHECKPOINTID = -14008;
	public const int PROP_ID_BORNPOSITION = -14009;
	public const int PROP_ID_REVIVEPOSITION = -14010;
	public const int PROP_ID_FACTION = -14011;
	public const int PROP_ID_UGCWEAPONDAMAGERATE = -14012;
	public const int PROP_ID_HUMANMODEL = -14013;
	public const int PROP_ID_RUNSPEEDSCALE = -14014;
	public const int PROP_ID_JUMPHEIGHTSCALE = -14015;
	public const int PROP_ID_IDENTITY = -14016;
	public const int PROP_ID_ZOMBIELEVEL = -14017;
	public const int PROP_ID_DIRECTPOSITION = -14018;
	public const int PROP_ID_NICKNAME = -14019;
	public const int PROP_ID_INJUREDSCALE = -14020;
	public const int PROP_ID_EP = -14021;
	public const int PROP_ID_EPMAX = -14022;
	public const int PROP_ID_WEAPONINHAND = -14023;
	public const int PROP_ID_REMOVEALLEQUIPMENTONDEATH = -14024;
	public const int PROP_ID_SKIPKNOCKDOWN = -14025;
	public const int PROP_ID_AIMASSISTTYPE = -14026;
	public const int PROP_ID_CANBELOCKEDBYAIMASSIST = -14027;
	public const int PROP_ID_MUTEVOICE = -14028;
	public const int PROP_ID_MUTEQUICKCHAT = -14029;
	public const int PROP_ID_CHATCHANNEL = -14030;
	public const int PROP_ID_MOVEMENTSTATUS = -14031;
	public const int PROP_ID_SPRINTSTATUS = -14032;
	public const int PROP_ID_ATTACKSTATUS = -14033;
	public const int PROP_ID_JUMPSTATUS = -14034;
	public const int PROP_ID_PICKUPITEMDISABLED = -14035;
	public const int PROP_ID_DROPITEMDISABLED = -14036;
	public const int PROP_ID_HOSTILEPLAYERS = -14037;
	public const int PROP_ID_FRIENDLYPLAYERS = -14038;
	public const int PROP_ID_FACTIONENTITY = -14039;
	public const int PROP_ID_FACTIONINDEX = -14040;
	public const int PROP_ID_CURRENTCAMERACONFIG = -14041;
	public const int PROP_ID_CUSTOMGRAVITY = -14042;
	public const int PROP_ID_HELMET = -14043;
	public const int PROP_ID_VEST = -14044;
	public const int PROP_ID_CROUCHSPEEDSCALE = -14045;
	public const int PROP_ID_DASHSPEEDSCALE = -14046;
	public const int PROP_ID_KNOCKDOWNSPEEDSCALE = -14047;
	public const int PROP_ID_CREEPSPEEDSCALE = -14048;
	public const int PROP_ID_HEADBONESSCALE = -14049;
	public const int PROP_ID_BODYBONESSCALE = -14050;
	public const int PROP_ID_LIMBBONESSCALE = -14051;
	public const int PROP_ID_USERUID = -14052;
	public const int PROP_ID_UGCHEADSHOTDAMAGEDECREASESCALE = -14053;
	public const int PROP_ID_PLAYERAVATAR = -14054;
	public const int PROP_ID_GENDER = -14055;
	public const int PROP_ID_WEAPONSKINID = -14056;
	public const int PROP_ID_BORNPOSITIONVEC3 = -14057;
	public const int PROP_ID_REVIVEPOSITIONVEC3 = -14058;
	public const int PROP_ID_DIRECTPOSITIONVEC3 = -14059;
	public const int PROP_ID_DIRECTFORWARDVEC3 = -14060;
	public const int PROP_ID_BONES = -14061;
	public const int PROP_ID_PLAYERBAGENTITY = -14062;
	public const int PROP_ID_TEMPORARYSHIELD = -14063;
	public const int PROP_ID_VEHICLESKINIDS = -14064;
	public const int PROP_ID_ANIMSKIPFALLINGLAND = -14065;
	public const int PROP_ID_FALLDAMAGEDISABLED = -14066;
	public const int PROP_ID_HANDHELDITEM = -14067;
	public const int PROP_ID_DISABLEPICKUPITEMS = -14068;
	public const int PROP_ID_RESPLAYERUUID = -14069;
	public const int PROP_ID_ASKBUYTARGET = -14070;
	public const int PROP_ID_CURRENTEMOTECLIP = -14071;
	public const int PROP_ID_ISCURRENTEMOTELOOP = -14072;
	public const int PROP_ID_KNOCKDOWN = -14073;
	public const int PROP_ID_SHOWDAMAGENUM = -14074;
	public const int PROP_ID_BAGSKINID = -14075;
	public const int PROP_ID_CANFREEQUIT = -14076;
	public const int PROP_ID_TRANSFORMCLOTHINFO = -14077;
	public const int PROP_ID_CURRENTNEWCAMERA = -14078;
	public const int PROP_ID_BINDEDCUSTOMPLAYER = -14079;
	public const int PROP_ID_PLATFORMPLAYERLEVEL = -14080;
	public const int PROP_ID_FALLINGANGULARSPEEDSCALE = -14081;
	public const int PROP_ID_RUNANGULARSPEEDSCALE = -14082;
	public const int PROP_ID_CROUCHANGULARSPEEDSCALE = -14083;
	public const int PROP_ID_CRAWLANGULARSPEEDSCALE = -14084;
	public const int PROP_ID_KNOCKDOWNANGULARSPEEDSCALE = -14085;
	public const int PROP_ID_CAMERASENSITIVITY = -14086;
	public const int PROP_ID_CHARACTERID = -14087;
	public const int PROP_ID_VELOCITY = -14088;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<bool> OnRemoveAllEquipmentOnDeathChangeEvent; // 0x18
	public Action<bool> OnSkipKnockdownChangeEvent; // 0x20
	public Action<int> OnAimAssistTypeChangeEvent; // 0x28
	public Action<bool> OnCanBeLockedByAimAssistChangeEvent; // 0x30
	public Action<bool> OnMuteVoiceChangeEvent; // 0x38
	public Action<bool> OnMuteQuickChatChangeEvent; // 0x40
	public Action<string> OnChatChannelChangeEvent; // 0x48
	public Action<int> OnMovementStatusChangeEvent; // 0x50
	public Action<int> OnSprintStatusChangeEvent; // 0x58
	public Action<int> OnAttackStatusChangeEvent; // 0x60
	public Action<int> OnJumpStatusChangeEvent; // 0x68
	public Action<bool> OnPickupItemDisabledChangeEvent; // 0x70
	public Action<bool> OnDropItemDisabledChangeEvent; // 0x78
	public Action<List<object>> OnHostilePlayersChangeEvent; // 0x80
	public Action<List<object>> OnFriendlyPlayersChangeEvent; // 0x88
	public Action<string> OnFactionEntityChangeEvent; // 0x90
	public Action<int> OnFactionIndexChangeEvent; // 0x98
	public Action<string> OnCurrentCameraConfigChangeEvent; // 0xA0
	public Action<float> OnCustomGravityChangeEvent; // 0xA8
	public Action<Vector3> OnHeadBonesScaleChangeEvent; // 0xB0
	public Action<Vector3> OnBodyBonesScaleChangeEvent; // 0xB8
	public Action<Vector3> OnLimbBonesScaleChangeEvent; // 0xC0
	public Action<float> OnUGCHeadshotDamageDecreaseScaleChangeEvent; // 0xC8
	public Action<string> OnPlayerAvatarChangeEvent; // 0xD0
	public Action<int> OnGenderChangeEvent; // 0xD8
	public Action<List<object>> OnWeaponSkinIDChangeEvent; // 0xE0
	public Action<Vector3> OnBornPositionVec3ChangeEvent; // 0xE8
	public Action<Vector3> OnRevivePositionVec3ChangeEvent; // 0xF0
	public Action<string> OnBonesChangeEvent; // 0xF8
	public Action<string> OnPlayerBagEntityChangeEvent; // 0x100
	public Action<List<object>> OnVehicleSkinIDsChangeEvent; // 0x108
	public Action<bool> OnAnimSkipFallingLandChangeEvent; // 0x110
	public Action<bool> OnFallDamageDisabledChangeEvent; // 0x118
	public Action<List<object>> OnDisablePickUpItemsChangeEvent; // 0x120
	public Action<string> OnResPlayerUUIDChangeEvent; // 0x128
	public Action<int> OnAskBuyTargetChangeEvent; // 0x130
	public Action<string> OnCurrentEmoteClipChangeEvent; // 0x138
	public Action<bool> OnIsCurrentEmoteLoopChangeEvent; // 0x140
	public Action<int> OnKnockDownChangeEvent; // 0x148
	public Action<bool> OnShowDamageNumChangeEvent; // 0x150
	public Action<int> OnBagSkinIDChangeEvent; // 0x158
	public Action<bool> OnCanFreeQuitChangeEvent; // 0x160
	public Action<string> OnTransformClothInfoChangeEvent; // 0x168
	public Action<string> OnCurrentNewCameraChangeEvent; // 0x170
	public Action<string> OnBindedCustomPlayerChangeEvent; // 0x178
	public Action<float> OnFallingAngularSpeedScaleChangeEvent; // 0x180
	public Action<float> OnRunAngularSpeedScaleChangeEvent; // 0x188
	public Action<float> OnCrouchAngularSpeedScaleChangeEvent; // 0x190
	public Action<float> OnCrawlAngularSpeedScaleChangeEvent; // 0x198
	public Action<float> OnKnockDownAngularSpeedScaleChangeEvent; // 0x1A0
	public Action<float> OnCameraSensitivityChangeEvent; // 0x1A8
	public Action<int> OnCharacterIDChangeEvent; // 0x1B0
	public Action<Vector3> OnVelocityChangeEvent; // 0x1B8
	[CompilerGenerated]
	private bool <RemoveAllEquipmentOnDeath>k__BackingField; // 0x1C0
	[CompilerGenerated]
	private bool <SkipKnockdown>k__BackingField; // 0x1C1
	[CompilerGenerated]
	private int <AimAssistType>k__BackingField; // 0x1C4
	[CompilerGenerated]
	private bool <CanBeLockedByAimAssist>k__BackingField; // 0x1C8
	[CompilerGenerated]
	private bool <MuteVoice>k__BackingField; // 0x1C9
	[CompilerGenerated]
	private bool <MuteQuickChat>k__BackingField; // 0x1CA
	[CompilerGenerated]
	private string <ChatChannel>k__BackingField; // 0x1D0
	[CompilerGenerated]
	private int <MovementStatus>k__BackingField; // 0x1D8
	[CompilerGenerated]
	private int <SprintStatus>k__BackingField; // 0x1DC
	[CompilerGenerated]
	private int <AttackStatus>k__BackingField; // 0x1E0
	[CompilerGenerated]
	private int <JumpStatus>k__BackingField; // 0x1E4
	[CompilerGenerated]
	private bool <PickupItemDisabled>k__BackingField; // 0x1E8
	[CompilerGenerated]
	private bool <DropItemDisabled>k__BackingField; // 0x1E9
	[CompilerGenerated]
	private List<object> <HostilePlayers>k__BackingField; // 0x1F0
	[CompilerGenerated]
	private List<object> <FriendlyPlayers>k__BackingField; // 0x1F8
	[CompilerGenerated]
	private string <FactionEntity>k__BackingField; // 0x200
	[CompilerGenerated]
	private int <FactionIndex>k__BackingField; // 0x208
	[CompilerGenerated]
	private string <CurrentCameraConfig>k__BackingField; // 0x210
	[CompilerGenerated]
	private float <CustomGravity>k__BackingField; // 0x218
	[CompilerGenerated]
	private Vector3 <HeadBonesScale>k__BackingField; // 0x21C
	[CompilerGenerated]
	private Vector3 <BodyBonesScale>k__BackingField; // 0x228
	[CompilerGenerated]
	private Vector3 <LimbBonesScale>k__BackingField; // 0x234
	[CompilerGenerated]
	private float <UGCHeadshotDamageDecreaseScale>k__BackingField; // 0x240
	[CompilerGenerated]
	private string <PlayerAvatar>k__BackingField; // 0x248
	[CompilerGenerated]
	private int <Gender>k__BackingField; // 0x250
	[CompilerGenerated]
	private List<object> <WeaponSkinID>k__BackingField; // 0x258
	[CompilerGenerated]
	private Vector3 <BornPositionVec3>k__BackingField; // 0x260
	[CompilerGenerated]
	private Vector3 <RevivePositionVec3>k__BackingField; // 0x26C
	[CompilerGenerated]
	private string <Bones>k__BackingField; // 0x278
	[CompilerGenerated]
	private string <PlayerBagEntity>k__BackingField; // 0x280
	[CompilerGenerated]
	private List<object> <VehicleSkinIDs>k__BackingField; // 0x288
	[CompilerGenerated]
	private bool <AnimSkipFallingLand>k__BackingField; // 0x290
	[CompilerGenerated]
	private bool <FallDamageDisabled>k__BackingField; // 0x291
	[CompilerGenerated]
	private List<object> <DisablePickUpItems>k__BackingField; // 0x298
	[CompilerGenerated]
	private string <ResPlayerUUID>k__BackingField; // 0x2A0
	[CompilerGenerated]
	private int <AskBuyTarget>k__BackingField; // 0x2A8
	[CompilerGenerated]
	private string <CurrentEmoteClip>k__BackingField; // 0x2B0
	[CompilerGenerated]
	private bool <IsCurrentEmoteLoop>k__BackingField; // 0x2B8
	[CompilerGenerated]
	private int <KnockDown>k__BackingField; // 0x2BC
	[CompilerGenerated]
	private bool <ShowDamageNum>k__BackingField; // 0x2C0
	[CompilerGenerated]
	private int <BagSkinID>k__BackingField; // 0x2C4
	[CompilerGenerated]
	private bool <CanFreeQuit>k__BackingField; // 0x2C8
	[CompilerGenerated]
	private string <TransformClothInfo>k__BackingField; // 0x2D0
	[CompilerGenerated]
	private string <CurrentNewCamera>k__BackingField; // 0x2D8
	[CompilerGenerated]
	private string <BindedCustomPlayer>k__BackingField; // 0x2E0
	[CompilerGenerated]
	private float <FallingAngularSpeedScale>k__BackingField; // 0x2E8
	[CompilerGenerated]
	private float <RunAngularSpeedScale>k__BackingField; // 0x2EC
	[CompilerGenerated]
	private float <CrouchAngularSpeedScale>k__BackingField; // 0x2F0
	[CompilerGenerated]
	private float <CrawlAngularSpeedScale>k__BackingField; // 0x2F4
	[CompilerGenerated]
	private float <KnockDownAngularSpeedScale>k__BackingField; // 0x2F8
	[CompilerGenerated]
	private float <CameraSensitivity>k__BackingField; // 0x2FC
	[CompilerGenerated]
	private int <CharacterID>k__BackingField; // 0x300
	[CompilerGenerated]
	private Vector3 <Velocity>k__BackingField; // 0x304
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x310

	// Properties
	public bool RemoveAllEquipmentOnDeath { get; set; }
	public bool SkipKnockdown { get; set; }
	public int AimAssistType { get; set; }
	public bool CanBeLockedByAimAssist { get; set; }
	public bool MuteVoice { get; set; }
	public bool MuteQuickChat { get; set; }
	public string ChatChannel { get; set; }
	public int MovementStatus { get; set; }
	public int SprintStatus { get; set; }
	public int AttackStatus { get; set; }
	public int JumpStatus { get; set; }
	public bool PickupItemDisabled { get; set; }
	public bool DropItemDisabled { get; set; }
	public List<object> HostilePlayers { get; set; }
	public List<object> FriendlyPlayers { get; set; }
	public string FactionEntity { get; set; }
	public int FactionIndex { get; set; }
	public string CurrentCameraConfig { get; set; }
	public float CustomGravity { get; set; }
	public Vector3 HeadBonesScale { get; set; }
	public Vector3 BodyBonesScale { get; set; }
	public Vector3 LimbBonesScale { get; set; }
	public float UGCHeadshotDamageDecreaseScale { get; set; }
	public string PlayerAvatar { get; set; }
	public int Gender { get; set; }
	public List<object> WeaponSkinID { get; set; }
	public Vector3 BornPositionVec3 { get; set; }
	public Vector3 RevivePositionVec3 { get; set; }
	public string Bones { get; set; }
	public string PlayerBagEntity { get; set; }
	public List<object> VehicleSkinIDs { get; set; }
	public bool AnimSkipFallingLand { get; set; }
	public bool FallDamageDisabled { get; set; }
	public List<object> DisablePickUpItems { get; set; }
	public string ResPlayerUUID { get; set; }
	public int AskBuyTarget { get; set; }
	public string CurrentEmoteClip { get; set; }
	public bool IsCurrentEmoteLoop { get; set; }
	public int KnockDown { get; set; }
	public bool ShowDamageNum { get; set; }
	public int BagSkinID { get; set; }
	public bool CanFreeQuit { get; set; }
	public string TransformClothInfo { get; set; }
	public string CurrentNewCamera { get; set; }
	public string BindedCustomPlayer { get; set; }
	public float FallingAngularSpeedScale { get; set; }
	public float RunAngularSpeedScale { get; set; }
	public float CrouchAngularSpeedScale { get; set; }
	public float CrawlAngularSpeedScale { get; set; }
	public float KnockDownAngularSpeedScale { get; set; }
	public float CameraSensitivity { get; set; }
	public int CharacterID { get; set; }
	public Vector3 Velocity { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x777F5B4 Offset: 0x777F5B4 VA: 0x777F5B4
	public bool get_RemoveAllEquipmentOnDeath() { }

	[CompilerGenerated]
	// RVA: 0x777F5BC Offset: 0x777F5BC VA: 0x777F5BC
	private void set_RemoveAllEquipmentOnDeath(bool value) { }

	[CompilerGenerated]
	// RVA: 0x777F5C4 Offset: 0x777F5C4 VA: 0x777F5C4
	public bool get_SkipKnockdown() { }

	[CompilerGenerated]
	// RVA: 0x777F5CC Offset: 0x777F5CC VA: 0x777F5CC
	private void set_SkipKnockdown(bool value) { }

	[CompilerGenerated]
	// RVA: 0x777F5D4 Offset: 0x777F5D4 VA: 0x777F5D4
	public int get_AimAssistType() { }

	[CompilerGenerated]
	// RVA: 0x777F5DC Offset: 0x777F5DC VA: 0x777F5DC
	private void set_AimAssistType(int value) { }

	[CompilerGenerated]
	// RVA: 0x777F5E4 Offset: 0x777F5E4 VA: 0x777F5E4
	public bool get_CanBeLockedByAimAssist() { }

	[CompilerGenerated]
	// RVA: 0x777F5EC Offset: 0x777F5EC VA: 0x777F5EC
	private void set_CanBeLockedByAimAssist(bool value) { }

	[CompilerGenerated]
	// RVA: 0x777F5F4 Offset: 0x777F5F4 VA: 0x777F5F4
	public bool get_MuteVoice() { }

	[CompilerGenerated]
	// RVA: 0x777F5FC Offset: 0x777F5FC VA: 0x777F5FC
	private void set_MuteVoice(bool value) { }

	[CompilerGenerated]
	// RVA: 0x777F604 Offset: 0x777F604 VA: 0x777F604
	public bool get_MuteQuickChat() { }

	[CompilerGenerated]
	// RVA: 0x777F60C Offset: 0x777F60C VA: 0x777F60C
	private void set_MuteQuickChat(bool value) { }

	[CompilerGenerated]
	// RVA: 0x777F614 Offset: 0x777F614 VA: 0x777F614
	public string get_ChatChannel() { }

	[CompilerGenerated]
	// RVA: 0x777F61C Offset: 0x777F61C VA: 0x777F61C
	private void set_ChatChannel(string value) { }

	[CompilerGenerated]
	// RVA: 0x777F628 Offset: 0x777F628 VA: 0x777F628
	public int get_MovementStatus() { }

	[CompilerGenerated]
	// RVA: 0x777F630 Offset: 0x777F630 VA: 0x777F630
	private void set_MovementStatus(int value) { }

	[CompilerGenerated]
	// RVA: 0x777F638 Offset: 0x777F638 VA: 0x777F638
	public int get_SprintStatus() { }

	[CompilerGenerated]
	// RVA: 0x777F640 Offset: 0x777F640 VA: 0x777F640
	private void set_SprintStatus(int value) { }

	[CompilerGenerated]
	// RVA: 0x777F648 Offset: 0x777F648 VA: 0x777F648
	public int get_AttackStatus() { }

	[CompilerGenerated]
	// RVA: 0x777F650 Offset: 0x777F650 VA: 0x777F650
	private void set_AttackStatus(int value) { }

	[CompilerGenerated]
	// RVA: 0x777F658 Offset: 0x777F658 VA: 0x777F658
	public int get_JumpStatus() { }

	[CompilerGenerated]
	// RVA: 0x777F660 Offset: 0x777F660 VA: 0x777F660
	private void set_JumpStatus(int value) { }

	[CompilerGenerated]
	// RVA: 0x777F668 Offset: 0x777F668 VA: 0x777F668
	public bool get_PickupItemDisabled() { }

	[CompilerGenerated]
	// RVA: 0x777F670 Offset: 0x777F670 VA: 0x777F670
	private void set_PickupItemDisabled(bool value) { }

	[CompilerGenerated]
	// RVA: 0x777F678 Offset: 0x777F678 VA: 0x777F678
	public bool get_DropItemDisabled() { }

	[CompilerGenerated]
	// RVA: 0x777F680 Offset: 0x777F680 VA: 0x777F680
	private void set_DropItemDisabled(bool value) { }

	[CompilerGenerated]
	// RVA: 0x777F688 Offset: 0x777F688 VA: 0x777F688
	public List<object> get_HostilePlayers() { }

	[CompilerGenerated]
	// RVA: 0x777F690 Offset: 0x777F690 VA: 0x777F690
	private void set_HostilePlayers(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x777F69C Offset: 0x777F69C VA: 0x777F69C
	public List<object> get_FriendlyPlayers() { }

	[CompilerGenerated]
	// RVA: 0x777F6A4 Offset: 0x777F6A4 VA: 0x777F6A4
	private void set_FriendlyPlayers(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x777F6B0 Offset: 0x777F6B0 VA: 0x777F6B0
	public string get_FactionEntity() { }

	[CompilerGenerated]
	// RVA: 0x777F6B8 Offset: 0x777F6B8 VA: 0x777F6B8
	private void set_FactionEntity(string value) { }

	[CompilerGenerated]
	// RVA: 0x777F6C4 Offset: 0x777F6C4 VA: 0x777F6C4
	public int get_FactionIndex() { }

	[CompilerGenerated]
	// RVA: 0x777F6CC Offset: 0x777F6CC VA: 0x777F6CC
	private void set_FactionIndex(int value) { }

	[CompilerGenerated]
	// RVA: 0x777F6D4 Offset: 0x777F6D4 VA: 0x777F6D4
	public string get_CurrentCameraConfig() { }

	[CompilerGenerated]
	// RVA: 0x777F6DC Offset: 0x777F6DC VA: 0x777F6DC
	private void set_CurrentCameraConfig(string value) { }

	[CompilerGenerated]
	// RVA: 0x777F6E8 Offset: 0x777F6E8 VA: 0x777F6E8
	public float get_CustomGravity() { }

	[CompilerGenerated]
	// RVA: 0x777F6F0 Offset: 0x777F6F0 VA: 0x777F6F0
	private void set_CustomGravity(float value) { }

	[CompilerGenerated]
	// RVA: 0x777F6F8 Offset: 0x777F6F8 VA: 0x777F6F8
	public Vector3 get_HeadBonesScale() { }

	[CompilerGenerated]
	// RVA: 0x777F708 Offset: 0x777F708 VA: 0x777F708
	private void set_HeadBonesScale(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x777F718 Offset: 0x777F718 VA: 0x777F718
	public Vector3 get_BodyBonesScale() { }

	[CompilerGenerated]
	// RVA: 0x777F728 Offset: 0x777F728 VA: 0x777F728
	private void set_BodyBonesScale(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x777F738 Offset: 0x777F738 VA: 0x777F738
	public Vector3 get_LimbBonesScale() { }

	[CompilerGenerated]
	// RVA: 0x777F748 Offset: 0x777F748 VA: 0x777F748
	private void set_LimbBonesScale(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x777F758 Offset: 0x777F758 VA: 0x777F758
	public float get_UGCHeadshotDamageDecreaseScale() { }

	[CompilerGenerated]
	// RVA: 0x777F760 Offset: 0x777F760 VA: 0x777F760
	private void set_UGCHeadshotDamageDecreaseScale(float value) { }

	[CompilerGenerated]
	// RVA: 0x777F768 Offset: 0x777F768 VA: 0x777F768
	public string get_PlayerAvatar() { }

	[CompilerGenerated]
	// RVA: 0x777F770 Offset: 0x777F770 VA: 0x777F770
	private void set_PlayerAvatar(string value) { }

	[CompilerGenerated]
	// RVA: 0x777F77C Offset: 0x777F77C VA: 0x777F77C
	public int get_Gender() { }

	[CompilerGenerated]
	// RVA: 0x777F784 Offset: 0x777F784 VA: 0x777F784
	private void set_Gender(int value) { }

	[CompilerGenerated]
	// RVA: 0x777F78C Offset: 0x777F78C VA: 0x777F78C
	public List<object> get_WeaponSkinID() { }

	[CompilerGenerated]
	// RVA: 0x777F794 Offset: 0x777F794 VA: 0x777F794
	private void set_WeaponSkinID(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x777F7A0 Offset: 0x777F7A0 VA: 0x777F7A0
	public Vector3 get_BornPositionVec3() { }

	[CompilerGenerated]
	// RVA: 0x777F7B0 Offset: 0x777F7B0 VA: 0x777F7B0
	private void set_BornPositionVec3(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x777F7C0 Offset: 0x777F7C0 VA: 0x777F7C0
	public Vector3 get_RevivePositionVec3() { }

	[CompilerGenerated]
	// RVA: 0x777F7D0 Offset: 0x777F7D0 VA: 0x777F7D0
	private void set_RevivePositionVec3(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x777F7E0 Offset: 0x777F7E0 VA: 0x777F7E0
	public string get_Bones() { }

	[CompilerGenerated]
	// RVA: 0x777F7E8 Offset: 0x777F7E8 VA: 0x777F7E8
	private void set_Bones(string value) { }

	[CompilerGenerated]
	// RVA: 0x777F7F4 Offset: 0x777F7F4 VA: 0x777F7F4
	public string get_PlayerBagEntity() { }

	[CompilerGenerated]
	// RVA: 0x777F7FC Offset: 0x777F7FC VA: 0x777F7FC
	private void set_PlayerBagEntity(string value) { }

	[CompilerGenerated]
	// RVA: 0x777F808 Offset: 0x777F808 VA: 0x777F808
	public List<object> get_VehicleSkinIDs() { }

	[CompilerGenerated]
	// RVA: 0x777F810 Offset: 0x777F810 VA: 0x777F810
	private void set_VehicleSkinIDs(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x777F81C Offset: 0x777F81C VA: 0x777F81C
	public bool get_AnimSkipFallingLand() { }

	[CompilerGenerated]
	// RVA: 0x777F824 Offset: 0x777F824 VA: 0x777F824
	private void set_AnimSkipFallingLand(bool value) { }

	[CompilerGenerated]
	// RVA: 0x777F82C Offset: 0x777F82C VA: 0x777F82C
	public bool get_FallDamageDisabled() { }

	[CompilerGenerated]
	// RVA: 0x777F834 Offset: 0x777F834 VA: 0x777F834
	private void set_FallDamageDisabled(bool value) { }

	[CompilerGenerated]
	// RVA: 0x777F83C Offset: 0x777F83C VA: 0x777F83C
	public List<object> get_DisablePickUpItems() { }

	[CompilerGenerated]
	// RVA: 0x777F844 Offset: 0x777F844 VA: 0x777F844
	private void set_DisablePickUpItems(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x777F850 Offset: 0x777F850 VA: 0x777F850
	public string get_ResPlayerUUID() { }

	[CompilerGenerated]
	// RVA: 0x777F858 Offset: 0x777F858 VA: 0x777F858
	private void set_ResPlayerUUID(string value) { }

	[CompilerGenerated]
	// RVA: 0x777F864 Offset: 0x777F864 VA: 0x777F864
	public int get_AskBuyTarget() { }

	[CompilerGenerated]
	// RVA: 0x777F86C Offset: 0x777F86C VA: 0x777F86C
	private void set_AskBuyTarget(int value) { }

	[CompilerGenerated]
	// RVA: 0x777F874 Offset: 0x777F874 VA: 0x777F874
	public string get_CurrentEmoteClip() { }

	[CompilerGenerated]
	// RVA: 0x777F87C Offset: 0x777F87C VA: 0x777F87C
	private void set_CurrentEmoteClip(string value) { }

	[CompilerGenerated]
	// RVA: 0x777F888 Offset: 0x777F888 VA: 0x777F888
	public bool get_IsCurrentEmoteLoop() { }

	[CompilerGenerated]
	// RVA: 0x777F890 Offset: 0x777F890 VA: 0x777F890
	private void set_IsCurrentEmoteLoop(bool value) { }

	[CompilerGenerated]
	// RVA: 0x777F898 Offset: 0x777F898 VA: 0x777F898
	public int get_KnockDown() { }

	[CompilerGenerated]
	// RVA: 0x777F8A0 Offset: 0x777F8A0 VA: 0x777F8A0
	private void set_KnockDown(int value) { }

	[CompilerGenerated]
	// RVA: 0x777F8A8 Offset: 0x777F8A8 VA: 0x777F8A8
	public bool get_ShowDamageNum() { }

	[CompilerGenerated]
	// RVA: 0x777F8B0 Offset: 0x777F8B0 VA: 0x777F8B0
	private void set_ShowDamageNum(bool value) { }

	[CompilerGenerated]
	// RVA: 0x777F8B8 Offset: 0x777F8B8 VA: 0x777F8B8
	public int get_BagSkinID() { }

	[CompilerGenerated]
	// RVA: 0x777F8C0 Offset: 0x777F8C0 VA: 0x777F8C0
	private void set_BagSkinID(int value) { }

	[CompilerGenerated]
	// RVA: 0x777F8C8 Offset: 0x777F8C8 VA: 0x777F8C8
	public bool get_CanFreeQuit() { }

	[CompilerGenerated]
	// RVA: 0x777F8D0 Offset: 0x777F8D0 VA: 0x777F8D0
	private void set_CanFreeQuit(bool value) { }

	[CompilerGenerated]
	// RVA: 0x777F8D8 Offset: 0x777F8D8 VA: 0x777F8D8
	public string get_TransformClothInfo() { }

	[CompilerGenerated]
	// RVA: 0x777F8E0 Offset: 0x777F8E0 VA: 0x777F8E0
	private void set_TransformClothInfo(string value) { }

	[CompilerGenerated]
	// RVA: 0x777F8EC Offset: 0x777F8EC VA: 0x777F8EC
	public string get_CurrentNewCamera() { }

	[CompilerGenerated]
	// RVA: 0x777F8F4 Offset: 0x777F8F4 VA: 0x777F8F4
	private void set_CurrentNewCamera(string value) { }

	[CompilerGenerated]
	// RVA: 0x777F900 Offset: 0x777F900 VA: 0x777F900
	public string get_BindedCustomPlayer() { }

	[CompilerGenerated]
	// RVA: 0x777F908 Offset: 0x777F908 VA: 0x777F908
	private void set_BindedCustomPlayer(string value) { }

	[CompilerGenerated]
	// RVA: 0x777F914 Offset: 0x777F914 VA: 0x777F914
	public float get_FallingAngularSpeedScale() { }

	[CompilerGenerated]
	// RVA: 0x777F91C Offset: 0x777F91C VA: 0x777F91C
	private void set_FallingAngularSpeedScale(float value) { }

	[CompilerGenerated]
	// RVA: 0x777F924 Offset: 0x777F924 VA: 0x777F924
	public float get_RunAngularSpeedScale() { }

	[CompilerGenerated]
	// RVA: 0x777F92C Offset: 0x777F92C VA: 0x777F92C
	private void set_RunAngularSpeedScale(float value) { }

	[CompilerGenerated]
	// RVA: 0x777F934 Offset: 0x777F934 VA: 0x777F934
	public float get_CrouchAngularSpeedScale() { }

	[CompilerGenerated]
	// RVA: 0x777F93C Offset: 0x777F93C VA: 0x777F93C
	private void set_CrouchAngularSpeedScale(float value) { }

	[CompilerGenerated]
	// RVA: 0x777F944 Offset: 0x777F944 VA: 0x777F944
	public float get_CrawlAngularSpeedScale() { }

	[CompilerGenerated]
	// RVA: 0x777F94C Offset: 0x777F94C VA: 0x777F94C
	private void set_CrawlAngularSpeedScale(float value) { }

	[CompilerGenerated]
	// RVA: 0x777F954 Offset: 0x777F954 VA: 0x777F954
	public float get_KnockDownAngularSpeedScale() { }

	[CompilerGenerated]
	// RVA: 0x777F95C Offset: 0x777F95C VA: 0x777F95C
	private void set_KnockDownAngularSpeedScale(float value) { }

	[CompilerGenerated]
	// RVA: 0x777F964 Offset: 0x777F964 VA: 0x777F964
	public float get_CameraSensitivity() { }

	[CompilerGenerated]
	// RVA: 0x777F96C Offset: 0x777F96C VA: 0x777F96C
	private void set_CameraSensitivity(float value) { }

	[CompilerGenerated]
	// RVA: 0x777F974 Offset: 0x777F974 VA: 0x777F974
	public int get_CharacterID() { }

	[CompilerGenerated]
	// RVA: 0x777F97C Offset: 0x777F97C VA: 0x777F97C
	private void set_CharacterID(int value) { }

	[CompilerGenerated]
	// RVA: 0x777F984 Offset: 0x777F984 VA: 0x777F984
	public Vector3 get_Velocity() { }

	[CompilerGenerated]
	// RVA: 0x777F994 Offset: 0x777F994 VA: 0x777F994
	private void set_Velocity(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x777F9A4 Offset: 0x777F9A4 VA: 0x777F9A4
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x777F9AC Offset: 0x777F9AC VA: 0x777F9AC
	private void set_UGCEntityID(string value) { }

	// RVA: 0x777F9B8 Offset: 0x777F9B8 VA: 0x777F9B8
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x7780358 Offset: 0x7780358 VA: 0x7780358
	public void OnDestroy() { }

	// RVA: 0x7780790 Offset: 0x7780790 VA: 0x7780790
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
