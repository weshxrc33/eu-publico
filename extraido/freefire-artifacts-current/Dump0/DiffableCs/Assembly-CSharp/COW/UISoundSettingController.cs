// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UISoundSettingController : UISettingContentBase // TypeDefIndex: 19132
{

	// Fields
	private UISoundSettingView m_View; // 0xC0
	private Dictionary<int, UICommonSettingContentController> m_CtrlDict; // 0xC8
	private Dictionary<int, CommonSettingContentData> m_DataDict; // 0xD0

	// Methods

	// RVA: 0x2A4BD3C Offset: 0x2A4BD3C VA: 0x2A4BD3C Slot: 58
	public override void RefreshContent() { }

	// RVA: 0x2A4BF9C Offset: 0x2A4BF9C VA: 0x2A4BF9C
	public static ResourceID GetResourceID() { }

	// RVA: 0x2A4C048 Offset: 0x2A4C048 VA: 0x2A4C048 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2A4CF88 Offset: 0x2A4CF88 VA: 0x2A4CF88
	private void Start() { }

	// RVA: 0x2A4CE54 Offset: 0x2A4CE54 VA: 0x2A4CE54
	private void ResetScrollViewWidth() { }

	// RVA: 0x2A4CFFC Offset: 0x2A4CFFC VA: 0x2A4CFFC
	private static void AddSoundSettingItem(CommonSettingContentData data, UISoundSettingController.SoundSettingKey key, CommonSettingItemDataBase itemData) { }

	// RVA: 0x2A4C91C Offset: 0x2A4C91C VA: 0x2A4C91C
	private CommonSettingContentData CreateSoundBlockData() { }

	// RVA: 0x2A4CBA4 Offset: 0x2A4CBA4 VA: 0x2A4CBA4
	private CommonSettingContentData CreateVoiceBlockData() { }

	// RVA: 0x2A4D140 Offset: 0x2A4D140 VA: 0x2A4D140
	private CommonSettingItemDataSlider CreateMusicData() { }

	// RVA: 0x2A4D3BC Offset: 0x2A4D3BC VA: 0x2A4D3BC
	private CommonSettingItemDataSlider CreateSoundEffectData() { }

	// RVA: 0x2A4D638 Offset: 0x2A4D638 VA: 0x2A4D638
	private CommonSettingItemDataToggleBtns CreateCSSafeZoneEdgeAudioData() { }

	// RVA: 0x2A4DA40 Offset: 0x2A4DA40 VA: 0x2A4DA40
	private CommonSettingItemDataSlider CreateKillSoundEffectData() { }

	// RVA: 0x2A4EDFC Offset: 0x2A4EDFC VA: 0x2A4EDFC
	private CommonSettingItemDataSlider CreateGameVoiceData() { }

	// RVA: 0x2A4E558 Offset: 0x2A4E558 VA: 0x2A4E558
	private CommonSettingItemDataToggleBtns CreatePressedVoiceBlockData() { }

	// RVA: 0x2A4E9BC Offset: 0x2A4E9BC VA: 0x2A4E9BC
	private CommonSettingItemDataToggleBtns CreatePressedVoiceIsAllBlockData() { }

	// RVA: 0x2A5038C Offset: 0x2A5038C VA: 0x2A5038C
	private void OnPressedVoiceClick(bool isEnable) { }

	// RVA: 0x2A4F078 Offset: 0x2A4F078 VA: 0x2A4F078
	private CommonSettingItemDataToggleBtns CreateGameVoiceVolumeBalanceData() { }

	// RVA: 0x2A50510 Offset: 0x2A50510 VA: 0x2A50510
	private void OnVolumeBalanceCloseClick() { }

	// RVA: 0x2A507E0 Offset: 0x2A507E0 VA: 0x2A507E0
	private void OnVolumeBalanceClick(bool isEnable) { }

	// RVA: 0x2A50694 Offset: 0x2A50694 VA: 0x2A50694
	private void ShowHideGameVoiceVolumeBalanceShowItem(bool isShow) { }

	// RVA: 0x2A4F5F0 Offset: 0x2A4F5F0 VA: 0x2A4F5F0
	private CommonSettingItemDataSlider CreateGameVoiceVolumeBalanceOpenModeData() { }

	// RVA: 0x2A50CCC Offset: 0x2A50CCC VA: 0x2A50CCC
	private void ShowSoundSettingTips(string shownStr) { }

	// RVA: 0x2A4F99C Offset: 0x2A4F99C VA: 0x2A4F99C
	private CommonSettingItemDataToggleBtns CreateGameVoiceBackgroundData() { }

	// RVA: 0x2A4FE34 Offset: 0x2A4FE34 VA: 0x2A4FE34
	private CommonSettingItemMagicVoiceData CreateMagicVoiceData() { }

	// RVA: 0x2A4FF84 Offset: 0x2A4FF84 VA: 0x2A4FF84
	private CommonSettingItemDataToggleBtns CreateMuteNonPreMatchTeammateData() { }

	// RVA: 0x2A50A54 Offset: 0x2A50A54 VA: 0x2A50A54
	private static void EnsureGameVoiceVolumeBalanceVaild() { }

	// RVA: 0x2A4DCBC Offset: 0x2A4DCBC VA: 0x2A4DCBC
	private CommonSettingItemDataToggleBtns CreateSpecialCharacterVoiceData() { }

	// RVA: 0x2A5101C Offset: 0x2A5101C VA: 0x2A5101C
	public static void OnSpecialCharacterVoiceSwitchClick(bool enable) { }

	// RVA: 0x2A51138 Offset: 0x2A51138 VA: 0x2A51138
	private int SetSpecialCharacterVoiceSetting() { }

	// RVA: 0x2A4E150 Offset: 0x2A4E150 VA: 0x2A4E150
	private CommonSettingItemDataToggleBtns CreateEmoteOnly1PAudioData() { }

	// RVA: 0x2A4BE00 Offset: 0x2A4BE00 VA: 0x2A4BE00
	private void RefreshBtnsState() { }

	// RVA: 0x2A512D0 Offset: 0x2A512D0 VA: 0x2A512D0
	private void OpenQuickMsg() { }

	// RVA: 0x2A511F0 Offset: 0x2A511F0 VA: 0x2A511F0
	private void RefreshMsgSettingEntryRedTips(uint groupId) { }

	// RVA: 0x2A51470 Offset: 0x2A51470 VA: 0x2A51470
	private float SliderMinusValue() { }

	// RVA: 0x2A514D0 Offset: 0x2A514D0 VA: 0x2A514D0
	private float SliderAddValue() { }

	// RVA: 0x2A51530 Offset: 0x2A51530 VA: 0x2A51530
	public void ScrollLastPos() { }

	// RVA: 0x2A515C4 Offset: 0x2A515C4 VA: 0x2A515C4
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2A51700 Offset: 0x2A51700 VA: 0x2A51700
	private void <OnUIInit>b__7_0() { }

	[CompilerGenerated]
	// RVA: 0x2A51708 Offset: 0x2A51708 VA: 0x2A51708
	private void <CreateCSSafeZoneEdgeAudioData>b__15_1() { }

	[CompilerGenerated]
	// RVA: 0x2A51774 Offset: 0x2A51774 VA: 0x2A51774
	private void <CreateCSSafeZoneEdgeAudioData>b__15_2() { }

	[CompilerGenerated]
	// RVA: 0x2A517E0 Offset: 0x2A517E0 VA: 0x2A517E0
	private void <CreatePressedVoiceBlockData>b__18_0() { }

	[CompilerGenerated]
	// RVA: 0x2A51838 Offset: 0x2A51838 VA: 0x2A51838
	private void <CreatePressedVoiceBlockData>b__18_2() { }

	[CompilerGenerated]
	// RVA: 0x2A51860 Offset: 0x2A51860 VA: 0x2A51860
	private void <CreatePressedVoiceBlockData>b__18_3() { }

	[CompilerGenerated]
	// RVA: 0x2A51888 Offset: 0x2A51888 VA: 0x2A51888
	private void <CreatePressedVoiceIsAllBlockData>b__19_1() { }

	[CompilerGenerated]
	// RVA: 0x2A518F4 Offset: 0x2A518F4 VA: 0x2A518F4
	private void <CreatePressedVoiceIsAllBlockData>b__19_2() { }

	[CompilerGenerated]
	// RVA: 0x2A51960 Offset: 0x2A51960 VA: 0x2A51960
	private void <CreateGameVoiceVolumeBalanceData>b__21_0() { }

	[CompilerGenerated]
	// RVA: 0x2A519B8 Offset: 0x2A519B8 VA: 0x2A519B8
	private void <CreateGameVoiceVolumeBalanceData>b__21_2() { }

	[CompilerGenerated]
	// RVA: 0x2A51A28 Offset: 0x2A51A28 VA: 0x2A51A28
	private void <CreateGameVoiceVolumeBalanceData>b__21_3() { }

	[CompilerGenerated]
	// RVA: 0x2A51A98 Offset: 0x2A51A98 VA: 0x2A51A98
	private void <CreateGameVoiceVolumeBalanceData>b__21_4() { }

	[CompilerGenerated]
	// RVA: 0x2A51A9C Offset: 0x2A51A9C VA: 0x2A51A9C
	private void <CreateGameVoiceVolumeBalanceOpenModeData>b__25_2() { }

	[CompilerGenerated]
	// RVA: 0x2A51AF4 Offset: 0x2A51AF4 VA: 0x2A51AF4
	private void <CreateGameVoiceBackgroundData>b__27_1() { }

	[CompilerGenerated]
	// RVA: 0x2A51B4C Offset: 0x2A51B4C VA: 0x2A51B4C
	private void <CreateGameVoiceBackgroundData>b__27_2() { }

	[CompilerGenerated]
	// RVA: 0x2A51E98 Offset: 0x2A51E98 VA: 0x2A51E98
	private void <CreateGameVoiceBackgroundData>b__27_4() { }

	[CompilerGenerated]
	// RVA: 0x2A51E9C Offset: 0x2A51E9C VA: 0x2A51E9C
	private void <CreateGameVoiceBackgroundData>b__27_5() { }

	[CompilerGenerated]
	// RVA: 0x2A51EA0 Offset: 0x2A51EA0 VA: 0x2A51EA0
	private void <CreateMagicVoiceData>b__28_0() { }

	[CompilerGenerated]
	// RVA: 0x2A51EF8 Offset: 0x2A51EF8 VA: 0x2A51EF8
	private void <CreateMuteNonPreMatchTeammateData>b__29_1() { }

	[CompilerGenerated]
	// RVA: 0x2A51F64 Offset: 0x2A51F64 VA: 0x2A51F64
	private void <CreateMuteNonPreMatchTeammateData>b__29_2() { }

	[CompilerGenerated]
	// RVA: 0x2A51FD0 Offset: 0x2A51FD0 VA: 0x2A51FD0
	private void <CreateEmoteOnly1PAudioData>b__34_1() { }

	[CompilerGenerated]
	// RVA: 0x2A5203C Offset: 0x2A5203C VA: 0x2A5203C
	private void <CreateEmoteOnly1PAudioData>b__34_2() { }

	// RVA: 0x2A520A8 Offset: 0x2A520A8 VA: 0x2A520A8
	public void <>iFixBaseProxy_RefreshContent() { }

	// RVA: 0x2A52114 Offset: 0x2A52114 VA: 0x2A52114
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum SoundSettingKey // TypeDefIndex: 19129
{

	// Fields
	public int value__; // 0x0
	public const UISoundSettingController.SoundSettingKey Music = 0;
	public const UISoundSettingController.SoundSettingKey SoundEffect = 1;
	public const UISoundSettingController.SoundSettingKey CSSafeZoneEdgeAudio = 2;
	public const UISoundSettingController.SoundSettingKey KillSoundEffect = 3;
	public const UISoundSettingController.SoundSettingKey GameVoice = 4;
	public const UISoundSettingController.SoundSettingKey PCFireSound = 5;
	public const UISoundSettingController.SoundSettingKey PCAchievementSound = 6;
	public const UISoundSettingController.SoundSettingKey SpecialCharacterVoice = 7;
	public const UISoundSettingController.SoundSettingKey GameVoiceVolumeBalance = 8;
	public const UISoundSettingController.SoundSettingKey GameVoiceVolumeBalanceOpenMode = 9;
	public const UISoundSettingController.SoundSettingKey GameVoiceBackground = 10;
	public const UISoundSettingController.SoundSettingKey MagicVoice = 11;
	public const UISoundSettingController.SoundSettingKey PressedVoiceOpen = 12;
	public const UISoundSettingController.SoundSettingKey PressedVoiceIsAll = 13;
	public const UISoundSettingController.SoundSettingKey MuteNonPreMatchTeammate = 14;
	public const UISoundSettingController.SoundSettingKey EmoteOnly1PAudio = 15;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum SettingBlock // TypeDefIndex: 19130
{

	// Fields
	public int value__; // 0x0
	public const UISoundSettingController.SettingBlock Sound = 0;
	public const UISoundSettingController.SettingBlock Voice = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 19131
{

	// Fields
	public static readonly UISoundSettingController.<>c <>9; // 0x0
	public static Action<float> <>9__13_0; // 0x8
	public static Action<float> <>9__14_0; // 0x10
	public static Func<int> <>9__15_0; // 0x18
	public static Action<float> <>9__16_0; // 0x20
	public static Action<float> <>9__17_0; // 0x28
	public static Func<int> <>9__18_1; // 0x30
	public static Func<int> <>9__19_0; // 0x38
	public static Func<int> <>9__21_1; // 0x40
	public static Func<float> <>9__25_0; // 0x48
	public static Action<float> <>9__25_1; // 0x50
	public static Func<int> <>9__27_0; // 0x58
	public static Action <>9__27_3; // 0x60
	public static Action <>9__27_6; // 0x68
	public static Func<int> <>9__29_0; // 0x70
	public static Action <>9__31_0; // 0x78
	public static Action <>9__31_1; // 0x80
	public static Func<int> <>9__34_0; // 0x88

	// Methods

	// RVA: 0x2A52118 Offset: 0x2A52118 VA: 0x2A52118
	private static void .cctor() { }

	// RVA: 0x2A5217C Offset: 0x2A5217C VA: 0x2A5217C
	public void .ctor() { }

	// RVA: 0x2A52184 Offset: 0x2A52184 VA: 0x2A52184
	internal void <CreateMusicData>b__13_0(float value) { }

	// RVA: 0x2A522D0 Offset: 0x2A522D0 VA: 0x2A522D0
	internal void <CreateSoundEffectData>b__14_0(float value) { }

	// RVA: 0x2A52478 Offset: 0x2A52478 VA: 0x2A52478
	internal int <CreateCSSafeZoneEdgeAudioData>b__15_0() { }

	// RVA: 0x2A524F8 Offset: 0x2A524F8 VA: 0x2A524F8
	internal void <CreateKillSoundEffectData>b__16_0(float value) { }

	// RVA: 0x2A52580 Offset: 0x2A52580 VA: 0x2A52580
	internal void <CreateGameVoiceData>b__17_0(float value) { }

	// RVA: 0x2A526E8 Offset: 0x2A526E8 VA: 0x2A526E8
	internal int <CreatePressedVoiceBlockData>b__18_1() { }

	// RVA: 0x2A52768 Offset: 0x2A52768 VA: 0x2A52768
	internal int <CreatePressedVoiceIsAllBlockData>b__19_0() { }

	// RVA: 0x2A527E8 Offset: 0x2A527E8 VA: 0x2A527E8
	internal int <CreateGameVoiceVolumeBalanceData>b__21_1() { }

	// RVA: 0x2A52884 Offset: 0x2A52884 VA: 0x2A52884
	internal float <CreateGameVoiceVolumeBalanceOpenModeData>b__25_0() { }

	// RVA: 0x2A52A18 Offset: 0x2A52A18 VA: 0x2A52A18
	internal void <CreateGameVoiceVolumeBalanceOpenModeData>b__25_1(float value) { }

	// RVA: 0x2A52C0C Offset: 0x2A52C0C VA: 0x2A52C0C
	internal int <CreateGameVoiceBackgroundData>b__27_0() { }

	// RVA: 0x2A52C8C Offset: 0x2A52C8C VA: 0x2A52C8C
	internal void <CreateGameVoiceBackgroundData>b__27_3() { }

	// RVA: 0x2A52D5C Offset: 0x2A52D5C VA: 0x2A52D5C
	internal void <CreateGameVoiceBackgroundData>b__27_6() { }

	// RVA: 0x2A52E28 Offset: 0x2A52E28 VA: 0x2A52E28
	internal int <CreateMuteNonPreMatchTeammateData>b__29_0() { }

	// RVA: 0x2A52EA8 Offset: 0x2A52EA8 VA: 0x2A52EA8
	internal void <CreateSpecialCharacterVoiceData>b__31_0() { }

	// RVA: 0x2A52EB0 Offset: 0x2A52EB0 VA: 0x2A52EB0
	internal void <CreateSpecialCharacterVoiceData>b__31_1() { }

	// RVA: 0x2A52EB8 Offset: 0x2A52EB8 VA: 0x2A52EB8
	internal int <CreateEmoteOnly1PAudioData>b__34_0() { }
}
