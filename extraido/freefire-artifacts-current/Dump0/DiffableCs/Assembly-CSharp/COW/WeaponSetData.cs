// Dll : Assembly-CSharp.dll
// Namespace: COW
public class WeaponSetData : CSVBaseData, IGetId // TypeDefIndex: 12041
{

	// Fields
	[CompilerGenerated]
	private int <weaponSetID>k__BackingField; // 0x10
	[CompilerGenerated]
	private int <evoWeaponType>k__BackingField; // 0x14
	[CompilerGenerated]
	private EWeaponSetPopUpId <PopUpId>k__BackingField; // 0x18
	[CompilerGenerated]
	private string <Name>k__BackingField; // 0x20
	[CompilerGenerated]
	private int <prevWeaponSetID>k__BackingField; // 0x28
	[CompilerGenerated]
	private int[] <Counter>k__BackingField; // 0x30
	[CompilerGenerated]
	private Color32 <CounterFontActiveColor>k__BackingField; // 0x38
	[CompilerGenerated]
	private Color32 <CounterFontDeactiveColor>k__BackingField; // 0x3C
	[CompilerGenerated]
	private Color32 <CounterFontShadowColor>k__BackingField; // 0x40
	[CompilerGenerated]
	private uint[] <CounterFontShadowPos>k__BackingField; // 0x48
	[CompilerGenerated]
	private string <CounterStyleLobby>k__BackingField; // 0x50
	[CompilerGenerated]
	private string <CounterStyleIngame>k__BackingField; // 0x58
	[CompilerGenerated]
	private ResourceID <CounterVFXLobby>k__BackingField; // 0x60
	[CompilerGenerated]
	private ResourceID <CounterVFXIngame>k__BackingField; // 0x64
	[CompilerGenerated]
	private ResourceID <BgVFXStyle>k__BackingField; // 0x68
	[CompilerGenerated]
	private ResourceID <RenameHighLightVFX>k__BackingField; // 0x6C
	[CompilerGenerated]
	private ResourceID <KillCountHighLightVFX>k__BackingField; // 0x70
	[CompilerGenerated]
	private string <TabStyle>k__BackingField; // 0x78
	[CompilerGenerated]
	private string <TabTipKey>k__BackingField; // 0x80
	[CompilerGenerated]
	private string <TabStyle2>k__BackingField; // 0x88
	[CompilerGenerated]
	private ResourceID <InfoStyle>k__BackingField; // 0x90
	[CompilerGenerated]
	private ResourceID <InfoStyle2>k__BackingField; // 0x94
	[CompilerGenerated]
	private Color32 <InfoStyle3>k__BackingField; // 0x98
	[CompilerGenerated]
	private Color32 <InfoStyle4>k__BackingField; // 0x9C
	[CompilerGenerated]
	private ResourceID <LevelStyle1>k__BackingField; // 0xA0
	[CompilerGenerated]
	private ResourceID <LevelStyle2>k__BackingField; // 0xA4
	[CompilerGenerated]
	private ResourceID <LevelStyle3>k__BackingField; // 0xA8
	[CompilerGenerated]
	private ResourceID <LevelStyle6>k__BackingField; // 0xAC
	[CompilerGenerated]
	private ResourceID <LevelStyle7>k__BackingField; // 0xB0
	[CompilerGenerated]
	private string <BG>k__BackingField; // 0xB8
	[CompilerGenerated]
	private ResourceID <ShareStyle>k__BackingField; // 0xC0
	private Vector3 m_NaviPosition; // 0xC4
	private Vector3 m_NaviRotation; // 0xD0
	private Vector3 m_NaviScale; // 0xDC
	private Vector3 m_DetailPosition; // 0xE8
	private Vector3 m_DetailRotation; // 0xF4
	private Vector3 m_DetailScale; // 0x100
	private Vector3 m_DefaultAvatarPosition; // 0x10C
	private Vector3 m_DefaultAvatarRotation; // 0x118
	private Vector3 m_DefaultAvatarScale; // 0x124
	private Vector3 m_GunTracePosition; // 0x130
	private Vector3 m_GunTraceRotation; // 0x13C
	private Vector3 m_GunTraceScale; // 0x148
	[CompilerGenerated]
	private Color32 <IngameKillCounterBackLightBottom>k__BackingField; // 0x154
	[CompilerGenerated]
	private Color32 <IngameKillCounterBackLightTop>k__BackingField; // 0x158
	[CompilerGenerated]
	private Color32 <CustomCustomizePopupButtonColor>k__BackingField; // 0x15C
	[CompilerGenerated]
	private Color32 <WeaponNameVer2ColorTop>k__BackingField; // 0x160
	[CompilerGenerated]
	private Color32 <WeaponNameVer2ColorBottom>k__BackingField; // 0x164
	[CompilerGenerated]
	private Color32 <WeaponNameVer2ShadowColor>k__BackingField; // 0x168
	[CompilerGenerated]
	private Color32 <WeaponNameVer2EffectShadowColor>k__BackingField; // 0x16C
	[CompilerGenerated]
	private Vector2 <WeaponNameVer2EffectShadowPos>k__BackingField; // 0x170
	[CompilerGenerated]
	private bool <HasWeaponNameVer2ColorTopConfig>k__BackingField; // 0x178
	[CompilerGenerated]
	private bool <HasWeaponNameVer2ColorBottomConfig>k__BackingField; // 0x179
	[CompilerGenerated]
	private bool <HasWeaponNameVer2ShadowColorConfig>k__BackingField; // 0x17A
	[CompilerGenerated]
	private bool <HasWeaponNameVer2EffectShadowColorConfig>k__BackingField; // 0x17B
	[CompilerGenerated]
	private bool <HasWeaponNameVer2EffectShadowPosConfig>k__BackingField; // 0x17C
	[CompilerGenerated]
	private ResourceID <WeaponNameVer2VFX>k__BackingField; // 0x180
	[CompilerGenerated]
	private string <IPTagCDN>k__BackingField; // 0x188
	[CompilerGenerated]
	private bool <HideNewPrivilegeHint>k__BackingField; // 0x190
	[CompilerGenerated]
	private ResourceID <CustomCustomizePopupVFX>k__BackingField; // 0x194
	[CompilerGenerated]
	private string <BGExchange>k__BackingField; // 0x198
	[CompilerGenerated]
	private Vector3 <BgVFXStyleArmoryPosition>k__BackingField; // 0x1A0
	[CompilerGenerated]
	private Vector3 <BgVFXStyleArmoryScale>k__BackingField; // 0x1AC
	private Dictionary<int, float> BannerInfo; // 0x1B8

	// Properties
	public int weaponSetID { get; set; }
	public int evoWeaponType { get; set; }
	public EWeaponSetPopUpId PopUpId { get; set; }
	public string Name { get; set; }
	public int prevWeaponSetID { get; set; }
	public int[] Counter { get; set; }
	public Color32 CounterFontActiveColor { get; set; }
	public Color32 CounterFontDeactiveColor { get; set; }
	public Color32 CounterFontShadowColor { get; set; }
	public uint[] CounterFontShadowPos { get; set; }
	public string CounterStyleLobby { get; set; }
	public string CounterStyleIngame { get; set; }
	public ResourceID CounterVFXLobby { get; set; }
	public ResourceID CounterVFXIngame { get; set; }
	public ResourceID BgVFXStyle { get; set; }
	public ResourceID RenameHighLightVFX { get; set; }
	public ResourceID KillCountHighLightVFX { get; set; }
	public string TabStyle { get; set; }
	public string TabTipKey { get; set; }
	public string TabStyle2 { get; set; }
	public ResourceID InfoStyle { get; set; }
	public ResourceID InfoStyle2 { get; set; }
	public Color32 InfoStyle3 { get; set; }
	public Color32 InfoStyle4 { get; set; }
	public ResourceID LevelStyle1 { get; set; }
	public ResourceID LevelStyle2 { get; set; }
	public ResourceID LevelStyle3 { get; set; }
	public ResourceID LevelStyle6 { get; set; }
	public ResourceID LevelStyle7 { get; set; }
	public string BG { get; set; }
	public ResourceID ShareStyle { get; set; }
	public Vector3 NaviPosition { get; }
	public Vector3 NaviRotation { get; }
	public Vector3 NaviScale { get; }
	public Vector3 DetailPosition { get; }
	public Vector3 DetailRotation { get; }
	public Vector3 DetailScale { get; }
	public Vector3 DefaultAvatarPosition { get; }
	public Vector3 DefaultAvatarRotation { get; }
	public Vector3 DefaultAvatarScale { get; }
	public Vector3 GunTracePosition { get; }
	public Vector3 GunTraceRotation { get; }
	public Vector3 GunTraceScale { get; }
	public Color32 IngameKillCounterBackLightBottom { get; set; }
	public Color32 IngameKillCounterBackLightTop { get; set; }
	public Color32 CustomCustomizePopupButtonColor { get; set; }
	public Color32 WeaponNameVer2ColorTop { get; set; }
	public Color32 WeaponNameVer2ColorBottom { get; set; }
	public Color32 WeaponNameVer2ShadowColor { get; set; }
	public Color32 WeaponNameVer2EffectShadowColor { get; set; }
	public Vector2 WeaponNameVer2EffectShadowPos { get; set; }
	public bool HasWeaponNameVer2ColorTopConfig { get; set; }
	public bool HasWeaponNameVer2ColorBottomConfig { get; set; }
	public bool HasWeaponNameVer2ShadowColorConfig { get; set; }
	public bool HasWeaponNameVer2EffectShadowColorConfig { get; set; }
	public bool HasWeaponNameVer2EffectShadowPosConfig { get; set; }
	public ResourceID WeaponNameVer2VFX { get; set; }
	public string IPTagCDN { get; set; }
	public bool HideNewPrivilegeHint { get; set; }
	public ResourceID CustomCustomizePopupVFX { get; set; }
	public string BGExchange { get; set; }
	public Vector3 BgVFXStyleArmoryPosition { get; set; }
	public Vector3 BgVFXStyleArmoryScale { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x519E57C Offset: 0x519E57C VA: 0x519E57C
	public int get_weaponSetID() { }

	[CompilerGenerated]
	// RVA: 0x519E584 Offset: 0x519E584 VA: 0x519E584
	private void set_weaponSetID(int value) { }

	[CompilerGenerated]
	// RVA: 0x519E58C Offset: 0x519E58C VA: 0x519E58C
	public int get_evoWeaponType() { }

	[CompilerGenerated]
	// RVA: 0x519E594 Offset: 0x519E594 VA: 0x519E594
	private void set_evoWeaponType(int value) { }

	[CompilerGenerated]
	// RVA: 0x519E59C Offset: 0x519E59C VA: 0x519E59C
	public EWeaponSetPopUpId get_PopUpId() { }

	[CompilerGenerated]
	// RVA: 0x519E5A4 Offset: 0x519E5A4 VA: 0x519E5A4
	private void set_PopUpId(EWeaponSetPopUpId value) { }

	[CompilerGenerated]
	// RVA: 0x519E5AC Offset: 0x519E5AC VA: 0x519E5AC
	public string get_Name() { }

	[CompilerGenerated]
	// RVA: 0x519E5B4 Offset: 0x519E5B4 VA: 0x519E5B4
	private void set_Name(string value) { }

	[CompilerGenerated]
	// RVA: 0x519E5BC Offset: 0x519E5BC VA: 0x519E5BC
	public int get_prevWeaponSetID() { }

	[CompilerGenerated]
	// RVA: 0x519E5C4 Offset: 0x519E5C4 VA: 0x519E5C4
	public void set_prevWeaponSetID(int value) { }

	[CompilerGenerated]
	// RVA: 0x519E5CC Offset: 0x519E5CC VA: 0x519E5CC
	public int[] get_Counter() { }

	[CompilerGenerated]
	// RVA: 0x519E5D4 Offset: 0x519E5D4 VA: 0x519E5D4
	private void set_Counter(int[] value) { }

	[CompilerGenerated]
	// RVA: 0x519E5DC Offset: 0x519E5DC VA: 0x519E5DC
	public Color32 get_CounterFontActiveColor() { }

	[CompilerGenerated]
	// RVA: 0x519E5E4 Offset: 0x519E5E4 VA: 0x519E5E4
	private void set_CounterFontActiveColor(Color32 value) { }

	[CompilerGenerated]
	// RVA: 0x519E5EC Offset: 0x519E5EC VA: 0x519E5EC
	public Color32 get_CounterFontDeactiveColor() { }

	[CompilerGenerated]
	// RVA: 0x519E5F4 Offset: 0x519E5F4 VA: 0x519E5F4
	private void set_CounterFontDeactiveColor(Color32 value) { }

	[CompilerGenerated]
	// RVA: 0x519E5FC Offset: 0x519E5FC VA: 0x519E5FC
	public Color32 get_CounterFontShadowColor() { }

	[CompilerGenerated]
	// RVA: 0x519E604 Offset: 0x519E604 VA: 0x519E604
	private void set_CounterFontShadowColor(Color32 value) { }

	[CompilerGenerated]
	// RVA: 0x519E60C Offset: 0x519E60C VA: 0x519E60C
	public uint[] get_CounterFontShadowPos() { }

	[CompilerGenerated]
	// RVA: 0x519E614 Offset: 0x519E614 VA: 0x519E614
	private void set_CounterFontShadowPos(uint[] value) { }

	[CompilerGenerated]
	// RVA: 0x519E61C Offset: 0x519E61C VA: 0x519E61C
	public string get_CounterStyleLobby() { }

	[CompilerGenerated]
	// RVA: 0x519E624 Offset: 0x519E624 VA: 0x519E624
	private void set_CounterStyleLobby(string value) { }

	[CompilerGenerated]
	// RVA: 0x519E62C Offset: 0x519E62C VA: 0x519E62C
	public string get_CounterStyleIngame() { }

	[CompilerGenerated]
	// RVA: 0x519E634 Offset: 0x519E634 VA: 0x519E634
	private void set_CounterStyleIngame(string value) { }

	[CompilerGenerated]
	// RVA: 0x519E63C Offset: 0x519E63C VA: 0x519E63C
	public ResourceID get_CounterVFXLobby() { }

	[CompilerGenerated]
	// RVA: 0x519E644 Offset: 0x519E644 VA: 0x519E644
	private void set_CounterVFXLobby(ResourceID value) { }

	[CompilerGenerated]
	// RVA: 0x519E64C Offset: 0x519E64C VA: 0x519E64C
	public ResourceID get_CounterVFXIngame() { }

	[CompilerGenerated]
	// RVA: 0x519E654 Offset: 0x519E654 VA: 0x519E654
	private void set_CounterVFXIngame(ResourceID value) { }

	[CompilerGenerated]
	// RVA: 0x519E65C Offset: 0x519E65C VA: 0x519E65C
	public ResourceID get_BgVFXStyle() { }

	[CompilerGenerated]
	// RVA: 0x519E664 Offset: 0x519E664 VA: 0x519E664
	private void set_BgVFXStyle(ResourceID value) { }

	[CompilerGenerated]
	// RVA: 0x519E66C Offset: 0x519E66C VA: 0x519E66C
	public ResourceID get_RenameHighLightVFX() { }

	[CompilerGenerated]
	// RVA: 0x519E674 Offset: 0x519E674 VA: 0x519E674
	private void set_RenameHighLightVFX(ResourceID value) { }

	[CompilerGenerated]
	// RVA: 0x519E67C Offset: 0x519E67C VA: 0x519E67C
	public ResourceID get_KillCountHighLightVFX() { }

	[CompilerGenerated]
	// RVA: 0x519E684 Offset: 0x519E684 VA: 0x519E684
	private void set_KillCountHighLightVFX(ResourceID value) { }

	[CompilerGenerated]
	// RVA: 0x519E68C Offset: 0x519E68C VA: 0x519E68C
	public string get_TabStyle() { }

	[CompilerGenerated]
	// RVA: 0x519E694 Offset: 0x519E694 VA: 0x519E694
	private void set_TabStyle(string value) { }

	[CompilerGenerated]
	// RVA: 0x519E69C Offset: 0x519E69C VA: 0x519E69C
	public string get_TabTipKey() { }

	[CompilerGenerated]
	// RVA: 0x519E6A4 Offset: 0x519E6A4 VA: 0x519E6A4
	private void set_TabTipKey(string value) { }

	[CompilerGenerated]
	// RVA: 0x519E6AC Offset: 0x519E6AC VA: 0x519E6AC
	public string get_TabStyle2() { }

	[CompilerGenerated]
	// RVA: 0x519E6B4 Offset: 0x519E6B4 VA: 0x519E6B4
	private void set_TabStyle2(string value) { }

	[CompilerGenerated]
	// RVA: 0x519E6BC Offset: 0x519E6BC VA: 0x519E6BC
	public ResourceID get_InfoStyle() { }

	[CompilerGenerated]
	// RVA: 0x519E6C4 Offset: 0x519E6C4 VA: 0x519E6C4
	private void set_InfoStyle(ResourceID value) { }

	[CompilerGenerated]
	// RVA: 0x519E6CC Offset: 0x519E6CC VA: 0x519E6CC
	public ResourceID get_InfoStyle2() { }

	[CompilerGenerated]
	// RVA: 0x519E6D4 Offset: 0x519E6D4 VA: 0x519E6D4
	private void set_InfoStyle2(ResourceID value) { }

	[CompilerGenerated]
	// RVA: 0x519E6DC Offset: 0x519E6DC VA: 0x519E6DC
	public Color32 get_InfoStyle3() { }

	[CompilerGenerated]
	// RVA: 0x519E6E4 Offset: 0x519E6E4 VA: 0x519E6E4
	private void set_InfoStyle3(Color32 value) { }

	[CompilerGenerated]
	// RVA: 0x519E6EC Offset: 0x519E6EC VA: 0x519E6EC
	public Color32 get_InfoStyle4() { }

	[CompilerGenerated]
	// RVA: 0x519E6F4 Offset: 0x519E6F4 VA: 0x519E6F4
	private void set_InfoStyle4(Color32 value) { }

	[CompilerGenerated]
	// RVA: 0x519E6FC Offset: 0x519E6FC VA: 0x519E6FC
	public ResourceID get_LevelStyle1() { }

	[CompilerGenerated]
	// RVA: 0x519E704 Offset: 0x519E704 VA: 0x519E704
	private void set_LevelStyle1(ResourceID value) { }

	[CompilerGenerated]
	// RVA: 0x519E70C Offset: 0x519E70C VA: 0x519E70C
	public ResourceID get_LevelStyle2() { }

	[CompilerGenerated]
	// RVA: 0x519E714 Offset: 0x519E714 VA: 0x519E714
	private void set_LevelStyle2(ResourceID value) { }

	[CompilerGenerated]
	// RVA: 0x519E71C Offset: 0x519E71C VA: 0x519E71C
	public ResourceID get_LevelStyle3() { }

	[CompilerGenerated]
	// RVA: 0x519E724 Offset: 0x519E724 VA: 0x519E724
	private void set_LevelStyle3(ResourceID value) { }

	[CompilerGenerated]
	// RVA: 0x519E72C Offset: 0x519E72C VA: 0x519E72C
	public ResourceID get_LevelStyle6() { }

	[CompilerGenerated]
	// RVA: 0x519E734 Offset: 0x519E734 VA: 0x519E734
	private void set_LevelStyle6(ResourceID value) { }

	[CompilerGenerated]
	// RVA: 0x519E73C Offset: 0x519E73C VA: 0x519E73C
	public ResourceID get_LevelStyle7() { }

	[CompilerGenerated]
	// RVA: 0x519E744 Offset: 0x519E744 VA: 0x519E744
	private void set_LevelStyle7(ResourceID value) { }

	[CompilerGenerated]
	// RVA: 0x519E74C Offset: 0x519E74C VA: 0x519E74C
	public string get_BG() { }

	[CompilerGenerated]
	// RVA: 0x519E754 Offset: 0x519E754 VA: 0x519E754
	private void set_BG(string value) { }

	[CompilerGenerated]
	// RVA: 0x519E75C Offset: 0x519E75C VA: 0x519E75C
	public ResourceID get_ShareStyle() { }

	[CompilerGenerated]
	// RVA: 0x519E764 Offset: 0x519E764 VA: 0x519E764
	private void set_ShareStyle(ResourceID value) { }

	// RVA: 0x519E76C Offset: 0x519E76C VA: 0x519E76C
	public Vector3 get_NaviPosition() { }

	// RVA: 0x519E8AC Offset: 0x519E8AC VA: 0x519E8AC
	public Vector3 get_NaviRotation() { }

	// RVA: 0x519E9EC Offset: 0x519E9EC VA: 0x519E9EC
	public Vector3 get_NaviScale() { }

	// RVA: 0x519EB2C Offset: 0x519EB2C VA: 0x519EB2C
	public Vector3 get_DetailPosition() { }

	// RVA: 0x519EC6C Offset: 0x519EC6C VA: 0x519EC6C
	public Vector3 get_DetailRotation() { }

	// RVA: 0x519EDAC Offset: 0x519EDAC VA: 0x519EDAC
	public Vector3 get_DetailScale() { }

	// RVA: 0x519EEF0 Offset: 0x519EEF0 VA: 0x519EEF0
	public Vector3 get_DefaultAvatarPosition() { }

	// RVA: 0x519F038 Offset: 0x519F038 VA: 0x519F038
	public Vector3 get_DefaultAvatarRotation() { }

	// RVA: 0x519F17C Offset: 0x519F17C VA: 0x519F17C
	public Vector3 get_DefaultAvatarScale() { }

	// RVA: 0x519F2C4 Offset: 0x519F2C4 VA: 0x519F2C4
	public Vector3 get_GunTracePosition() { }

	// RVA: 0x519F328 Offset: 0x519F328 VA: 0x519F328
	public Vector3 get_GunTraceRotation() { }

	// RVA: 0x519F38C Offset: 0x519F38C VA: 0x519F38C
	public Vector3 get_GunTraceScale() { }

	[CompilerGenerated]
	// RVA: 0x519F3F0 Offset: 0x519F3F0 VA: 0x519F3F0
	public Color32 get_IngameKillCounterBackLightBottom() { }

	[CompilerGenerated]
	// RVA: 0x519F3F8 Offset: 0x519F3F8 VA: 0x519F3F8
	private void set_IngameKillCounterBackLightBottom(Color32 value) { }

	[CompilerGenerated]
	// RVA: 0x519F400 Offset: 0x519F400 VA: 0x519F400
	public Color32 get_IngameKillCounterBackLightTop() { }

	[CompilerGenerated]
	// RVA: 0x519F408 Offset: 0x519F408 VA: 0x519F408
	private void set_IngameKillCounterBackLightTop(Color32 value) { }

	[CompilerGenerated]
	// RVA: 0x519F410 Offset: 0x519F410 VA: 0x519F410
	public Color32 get_CustomCustomizePopupButtonColor() { }

	[CompilerGenerated]
	// RVA: 0x519F418 Offset: 0x519F418 VA: 0x519F418
	private void set_CustomCustomizePopupButtonColor(Color32 value) { }

	[CompilerGenerated]
	// RVA: 0x519F420 Offset: 0x519F420 VA: 0x519F420
	public Color32 get_WeaponNameVer2ColorTop() { }

	[CompilerGenerated]
	// RVA: 0x519F428 Offset: 0x519F428 VA: 0x519F428
	private void set_WeaponNameVer2ColorTop(Color32 value) { }

	[CompilerGenerated]
	// RVA: 0x519F430 Offset: 0x519F430 VA: 0x519F430
	public Color32 get_WeaponNameVer2ColorBottom() { }

	[CompilerGenerated]
	// RVA: 0x519F438 Offset: 0x519F438 VA: 0x519F438
	private void set_WeaponNameVer2ColorBottom(Color32 value) { }

	[CompilerGenerated]
	// RVA: 0x519F440 Offset: 0x519F440 VA: 0x519F440
	public Color32 get_WeaponNameVer2ShadowColor() { }

	[CompilerGenerated]
	// RVA: 0x519F448 Offset: 0x519F448 VA: 0x519F448
	private void set_WeaponNameVer2ShadowColor(Color32 value) { }

	[CompilerGenerated]
	// RVA: 0x519F450 Offset: 0x519F450 VA: 0x519F450
	public Color32 get_WeaponNameVer2EffectShadowColor() { }

	[CompilerGenerated]
	// RVA: 0x519F458 Offset: 0x519F458 VA: 0x519F458
	private void set_WeaponNameVer2EffectShadowColor(Color32 value) { }

	[CompilerGenerated]
	// RVA: 0x519F460 Offset: 0x519F460 VA: 0x519F460
	public Vector2 get_WeaponNameVer2EffectShadowPos() { }

	[CompilerGenerated]
	// RVA: 0x519F46C Offset: 0x519F46C VA: 0x519F46C
	private void set_WeaponNameVer2EffectShadowPos(Vector2 value) { }

	[CompilerGenerated]
	// RVA: 0x519F478 Offset: 0x519F478 VA: 0x519F478
	public bool get_HasWeaponNameVer2ColorTopConfig() { }

	[CompilerGenerated]
	// RVA: 0x519F480 Offset: 0x519F480 VA: 0x519F480
	private void set_HasWeaponNameVer2ColorTopConfig(bool value) { }

	[CompilerGenerated]
	// RVA: 0x519F488 Offset: 0x519F488 VA: 0x519F488
	public bool get_HasWeaponNameVer2ColorBottomConfig() { }

	[CompilerGenerated]
	// RVA: 0x519F490 Offset: 0x519F490 VA: 0x519F490
	private void set_HasWeaponNameVer2ColorBottomConfig(bool value) { }

	[CompilerGenerated]
	// RVA: 0x519F498 Offset: 0x519F498 VA: 0x519F498
	public bool get_HasWeaponNameVer2ShadowColorConfig() { }

	[CompilerGenerated]
	// RVA: 0x519F4A0 Offset: 0x519F4A0 VA: 0x519F4A0
	private void set_HasWeaponNameVer2ShadowColorConfig(bool value) { }

	[CompilerGenerated]
	// RVA: 0x519F4A8 Offset: 0x519F4A8 VA: 0x519F4A8
	public bool get_HasWeaponNameVer2EffectShadowColorConfig() { }

	[CompilerGenerated]
	// RVA: 0x519F4B0 Offset: 0x519F4B0 VA: 0x519F4B0
	private void set_HasWeaponNameVer2EffectShadowColorConfig(bool value) { }

	[CompilerGenerated]
	// RVA: 0x519F4B8 Offset: 0x519F4B8 VA: 0x519F4B8
	public bool get_HasWeaponNameVer2EffectShadowPosConfig() { }

	[CompilerGenerated]
	// RVA: 0x519F4C0 Offset: 0x519F4C0 VA: 0x519F4C0
	private void set_HasWeaponNameVer2EffectShadowPosConfig(bool value) { }

	[CompilerGenerated]
	// RVA: 0x519F4C8 Offset: 0x519F4C8 VA: 0x519F4C8
	public ResourceID get_WeaponNameVer2VFX() { }

	[CompilerGenerated]
	// RVA: 0x519F4D0 Offset: 0x519F4D0 VA: 0x519F4D0
	private void set_WeaponNameVer2VFX(ResourceID value) { }

	[CompilerGenerated]
	// RVA: 0x519F4D8 Offset: 0x519F4D8 VA: 0x519F4D8
	public string get_IPTagCDN() { }

	[CompilerGenerated]
	// RVA: 0x519F4E0 Offset: 0x519F4E0 VA: 0x519F4E0
	private void set_IPTagCDN(string value) { }

	[CompilerGenerated]
	// RVA: 0x519F4EC Offset: 0x519F4EC VA: 0x519F4EC
	public bool get_HideNewPrivilegeHint() { }

	[CompilerGenerated]
	// RVA: 0x519F4F4 Offset: 0x519F4F4 VA: 0x519F4F4
	private void set_HideNewPrivilegeHint(bool value) { }

	[CompilerGenerated]
	// RVA: 0x519F4FC Offset: 0x519F4FC VA: 0x519F4FC
	public ResourceID get_CustomCustomizePopupVFX() { }

	[CompilerGenerated]
	// RVA: 0x519F504 Offset: 0x519F504 VA: 0x519F504
	private void set_CustomCustomizePopupVFX(ResourceID value) { }

	[CompilerGenerated]
	// RVA: 0x519F50C Offset: 0x519F50C VA: 0x519F50C
	public string get_BGExchange() { }

	[CompilerGenerated]
	// RVA: 0x519F514 Offset: 0x519F514 VA: 0x519F514
	private void set_BGExchange(string value) { }

	[CompilerGenerated]
	// RVA: 0x519F520 Offset: 0x519F520 VA: 0x519F520
	public Vector3 get_BgVFXStyleArmoryPosition() { }

	[CompilerGenerated]
	// RVA: 0x519F530 Offset: 0x519F530 VA: 0x519F530
	private void set_BgVFXStyleArmoryPosition(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x519F540 Offset: 0x519F540 VA: 0x519F540
	public Vector3 get_BgVFXStyleArmoryScale() { }

	[CompilerGenerated]
	// RVA: 0x519F550 Offset: 0x519F550 VA: 0x519F550
	private void set_BgVFXStyleArmoryScale(Vector3 value) { }

	// RVA: 0x519F560 Offset: 0x519F560 VA: 0x519F560 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x51A0D4C Offset: 0x51A0D4C VA: 0x51A0D4C Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x51A0DC0 Offset: 0x51A0DC0 VA: 0x51A0DC0 Slot: 14
	public uint GetId() { }

	// RVA: 0x51A04B0 Offset: 0x51A04B0 VA: 0x51A04B0
	public Dictionary<int, float> ConvertBannerInfoToDict(string input) { }

	// RVA: 0x51A0E18 Offset: 0x51A0E18 VA: 0x51A0E18
	public float GetBannerInfoDataTimeByRewardID(int rewardID) { }

	// RVA: 0x51A08A4 Offset: 0x51A08A4 VA: 0x51A08A4
	public Vector3 TransStringToVector3(string head, string[] headers, string[] values, Nullable<Vector3> defaultValue) { }

	// RVA: 0x51A0B50 Offset: 0x51A0B50 VA: 0x51A0B50
	public Vector2 TransStringToVector2(string head, string[] headers, string[] values) { }

	// RVA: 0x51A0EF0 Offset: 0x51A0EF0 VA: 0x51A0EF0
	public bool IsEvoGunVer2() { }

	// RVA: 0x51A0F50 Offset: 0x51A0F50 VA: 0x51A0F50
	public bool IsEvoGunVer1() { }

	// RVA: 0x51A0FB0 Offset: 0x51A0FB0 VA: 0x51A0FB0
	public void .ctor() { }

	// RVA: 0x51A1068 Offset: 0x51A1068 VA: 0x51A1068
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }

	// RVA: 0x51A1070 Offset: 0x51A1070 VA: 0x51A1070
	public string <>iFixBaseProxy_GetPrimaryKey() { }
}
