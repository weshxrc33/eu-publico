// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UITakePhotoController : UIBaseController, ITakePhotoSettingObserver // TypeDefIndex: 23518
{

	// Fields
	private UIAnchor[] m_UIAnchors; // 0xB0
	private Coroutine m_RefreshAnchorsCoroutine; // 0xB8
	private uint m_PreBackpakItemId; // 0xC0
	private UIHudPetAnimLobbyController m_PetAnimController; // 0xC8
	private UITakePhotoEmoteListPanelController m_UITakePhotoEmoteListPanelController; // 0xD0
	public int BackpakCollectionId; // 0xD8
	public WeaponSkinData weaponSkinData; // 0xE0
	private UIAvatarWindowController m_AvatarWnd; // 0xE8
	public Nullable<bool> ShowTeammate; // 0xF0
	public Nullable<bool> ShowPlayerName; // 0xF2
	public Nullable<bool> ShowBackpack; // 0xF4
	public Nullable<bool> ShowWeapon; // 0xF6
	public Nullable<bool> ShowPet; // 0xF8
	public Nullable<bool> ShowSparkPet; // 0xFA
	private const string TakePhotoShowSparkPetPrefsKey = "TakePhotoShowSparkPet_";
	private UITakePhotoSettingController m_SettingWnd; // 0x100
	private UITakePhotoView m_View; // 0x108
	private UIHudCameraOperationBtnOutInGameController m_CameraOperationCtrl; // 0x110
	private UIBaseNavigationController m_NavCtrl; // 0x118
	private UIModelTakePhoto m_modelTakePhoto; // 0x120
	private UIModelCollectionCustom m_ModelCollectionCustom; // 0x128
	private UIMaleAvatar m_Avatar; // 0x130
	private UITipsNormalController m_TipsCtrl; // 0x138
	private UITakePhotoFilterController m_FilterCtrl; // 0x140
	private bool m_IsClosed; // 0x148

	// Methods

	// RVA: 0x3FF6F70 Offset: 0x3FF6F70 VA: 0x3FF6F70
	public static ResourceID GetResourceID() { }

	// RVA: 0x3FF701C Offset: 0x3FF701C VA: 0x3FF701C
	public UIHudCameraOperationBtnOutInGameController GetCameraOpCtrl() { }

	// RVA: 0x3FF7074 Offset: 0x3FF7074 VA: 0x3FF7074 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3FF80CC Offset: 0x3FF80CC VA: 0x3FF80CC Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3FF8D5C Offset: 0x3FF8D5C VA: 0x3FF8D5C
	public void ResetAvatar(UIMaleAvatar avatar) { }

	// RVA: 0x3FF8F90 Offset: 0x3FF8F90 VA: 0x3FF8F90
	public void SetAvatar(UIMaleAvatar avatar) { }

	// RVA: 0x3FF99EC Offset: 0x3FF99EC VA: 0x3FF99EC
	private void OnVideoBtnEnd(int secs) { }

	// RVA: 0x3FFA0BC Offset: 0x3FFA0BC VA: 0x3FFA0BC
	private void OnVideoStart() { }

	// RVA: 0x3FFA16C Offset: 0x3FFA16C VA: 0x3FFA16C
	private void OnTakePhotoBtnClick() { }

	// RVA: 0x3FF9DE8 Offset: 0x3FF9DE8 VA: 0x3FF9DE8
	private EventLogger.EEventTypeTakePhotoSource GetLogSource() { }

	// RVA: 0x3FFA588 Offset: 0x3FFA588 VA: 0x3FFA588
	private void OnGroupBtnClick() { }

	// RVA: 0x3FFAD70 Offset: 0x3FFAD70 VA: 0x3FFAD70
	private void OnEmoteBtnClick() { }

	// RVA: 0x3FFB2A0 Offset: 0x3FFB2A0 VA: 0x3FFB2A0
	private void OnFilterBtnClick() { }

	// RVA: 0x3FF8520 Offset: 0x3FF8520 VA: 0x3FF8520
	private void ShowFilterWnd() { }

	// RVA: 0x3FFB77C Offset: 0x3FFB77C VA: 0x3FFB77C
	private void OnCloseBtn() { }

	// RVA: 0x3FFB7E0 Offset: 0x3FFB7E0 VA: 0x3FFB7E0 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3FFBC48 Offset: 0x3FFBC48 VA: 0x3FFBC48
	private void OnPortraitCloseupBtnClick() { }

	// RVA: 0x3FFBE14 Offset: 0x3FFBE14 VA: 0x3FFBE14 Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x3FFBEEC Offset: 0x3FFBEEC VA: 0x3FFBEEC Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x3FFBFC4 Offset: 0x3FFBFC4 VA: 0x3FFBFC4 Slot: 49
	public override void AfterSharePreview() { }

	// RVA: 0x3FFC030 Offset: 0x3FFC030 VA: 0x3FFC030
	private void OnRefreshSparkPetVisibility() { }

	// RVA: 0x3FFC090 Offset: 0x3FFC090 VA: 0x3FFC090
	private void OnSettingBtnClick() { }

	// RVA: 0x3FFC6E4 Offset: 0x3FFC6E4 VA: 0x3FFC6E4 Slot: 62
	public void HideSettingIsOpen() { }

	// RVA: 0x3FFC794 Offset: 0x3FFC794 VA: 0x3FFC794 Slot: 56
	public void OnPlayerNameSettingBtn() { }

	// RVA: 0x3FFC938 Offset: 0x3FFC938 VA: 0x3FFC938 Slot: 57
	public void OnTeammateSettingBtn() { }

	// RVA: 0x3FFCADC Offset: 0x3FFCADC VA: 0x3FFCADC Slot: 60
	public void OnPetSettingBtn() { }

	// RVA: 0x3FFCF38 Offset: 0x3FFCF38 VA: 0x3FFCF38 Slot: 61
	public void OnSparkPetSettingBtn() { }

	// RVA: 0x3FFD378 Offset: 0x3FFD378 VA: 0x3FFD378 Slot: 58
	public void OnWeaponSettingBtn() { }

	// RVA: 0x3FFD670 Offset: 0x3FFD670 VA: 0x3FFD670 Slot: 59
	public void OnBackpakSettingBtn() { }

	// RVA: 0x3FFBAD4 Offset: 0x3FFBAD4 VA: 0x3FFBAD4
	private void RefreshBackpak(bool show, bool force = false) { }

	// RVA: 0x3FFB960 Offset: 0x3FFB960 VA: 0x3FFB960
	private void RefreshWeapon(bool show, bool force = false) { }

	// RVA: 0x3FF9710 Offset: 0x3FF9710 VA: 0x3FF9710
	private void RefreshSparkPetVisibilityInTakePhoto() { }

	// RVA: 0x3FF9538 Offset: 0x3FF9538 VA: 0x3FF9538
	private void InitSparkPetSetting() { }

	// RVA: 0x3FFD274 Offset: 0x3FFD274 VA: 0x3FFD274
	private void SaveSparkPetSetting() { }

	// RVA: 0x3FFD968 Offset: 0x3FFD968 VA: 0x3FFD968
	private string GetTakePhotoShowSparkPetPrefsKey() { }

	// RVA: 0x3FFDA30 Offset: 0x3FFDA30 VA: 0x3FFDA30
	public void SetAvatarWnd(UIAvatarWindowController avatarWindowController) { }

	// RVA: 0x3FFDAA0 Offset: 0x3FFDAA0 VA: 0x3FFDAA0 Slot: 38
	protected override void OnDestroy() { }

	// RVA: 0x3FFDDFC Offset: 0x3FFDDFC VA: 0x3FFDDFC
	public void RefreshCameraOpCtrl() { }

	// RVA: 0x3FFDED4 Offset: 0x3FFDED4 VA: 0x3FFDED4
	public void OnLobbyShow() { }

	// RVA: 0x3FFE28C Offset: 0x3FFE28C VA: 0x3FFE28C
	public void OnLobbyHide() { }

	// RVA: 0x3FFE44C Offset: 0x3FFE44C VA: 0x3FFE44C
	public void ClearFilter() { }

	// RVA: 0x3FFE0F4 Offset: 0x3FFE0F4 VA: 0x3FFE0F4
	public void RecoverFilter() { }

	// RVA: 0x3FFEA6C Offset: 0x3FFEA6C VA: 0x3FFEA6C
	public Vector3 GetQuitBtnPos() { }

	// RVA: 0x3FFEAD4 Offset: 0x3FFEAD4 VA: 0x3FFEAD4 Slot: 63
	public bool IsShowTeammate() { }

	// RVA: 0x3FFEB88 Offset: 0x3FFEB88 VA: 0x3FFEB88 Slot: 64
	public bool IsShowPlayerName() { }

	// RVA: 0x3FF8E28 Offset: 0x3FF8E28 VA: 0x3FF8E28 Slot: 65
	public bool IsShowBackpack() { }

	// RVA: 0x3FF8EDC Offset: 0x3FF8EDC VA: 0x3FF8EDC Slot: 66
	public bool IsShowWeapon() { }

	// RVA: 0x3FFEC3C Offset: 0x3FFEC3C VA: 0x3FFEC3C Slot: 67
	public bool IsShowPet() { }

	// RVA: 0x3FFECF0 Offset: 0x3FFECF0 VA: 0x3FFECF0 Slot: 68
	public bool IsShowSparkPet() { }

	// RVA: 0x3FFED9C Offset: 0x3FFED9C VA: 0x3FFED9C
	public bool IsClosed() { }

	// RVA: 0x3FFB1DC Offset: 0x3FFB1DC VA: 0x3FFB1DC
	public void SetVisibleEmotePanel(bool show) { }

	// RVA: 0x3FF832C Offset: 0x3FF832C VA: 0x3FF832C
	public void RefreshBackgroundTabRedDot() { }

	// RVA: 0x3FFEDF4 Offset: 0x3FFEDF4 VA: 0x3FFEDF4
	private void OnPetShowActionClick(UiPetAnimationShowContext data) { }

	// RVA: 0x3FFF178 Offset: 0x3FFF178 VA: 0x3FFF178
	private void OnPetHideActionPanel() { }

	// RVA: 0x3FFF304 Offset: 0x3FFF304 VA: 0x3FFF304
	public void OnLocalAvatarPlayInviterDuoEmotion(EmoteData emoteData) { }

	// RVA: 0x3FFF65C Offset: 0x3FFF65C VA: 0x3FFF65C
	public void OnUpdateAvatarByDownLoadAvatarAsset(bool beforeplayemote) { }

	// RVA: 0x3FFF9E0 Offset: 0x3FFF9E0 VA: 0x3FFF9E0
	public void HideFilterIsOpen() { }

	// RVA: 0x3FF83DC Offset: 0x3FF83DC VA: 0x3FF83DC
	private void ShowFilterGuide() { }

	// RVA: 0x3FFFA90 Offset: 0x3FFFA90 VA: 0x3FFFA90
	private void OnScreenResizeRefreshAnchors() { }

	[IteratorStateMachine]
	// RVA: 0x3FFFC30 Offset: 0x3FFFC30 VA: 0x3FFFC30
	private IEnumerator DelayRefreshAnchors() { }

	// RVA: 0x3FFFD0C Offset: 0x3FFFD0C VA: 0x3FFFD0C
	public void .ctor() { }

	// RVA: 0x3FFFD94 Offset: 0x3FFFD94 VA: 0x3FFFD94
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3FFFD9C Offset: 0x3FFFD9C VA: 0x3FFFD9C
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x3FFFDA4 Offset: 0x3FFFDA4 VA: 0x3FFFDA4
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x3FFFDAC Offset: 0x3FFFDAC VA: 0x3FFFDAC
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x3FFFDB4 Offset: 0x3FFFDB4 VA: 0x3FFFDB4
	public void <>iFixBaseProxy_AfterScreenshot() { }

	// RVA: 0x3FFFDBC Offset: 0x3FFFDBC VA: 0x3FFFDBC
	public void <>iFixBaseProxy_AfterSharePreview() { }

	// RVA: 0x3FFFDC4 Offset: 0x3FFFDC4 VA: 0x3FFFDC4
	public void <>iFixBaseProxy_OnDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayRefreshAnchors>d__84 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23517
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UITakePhotoController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3FFFCE0 Offset: 0x3FFFCE0 VA: 0x3FFFCE0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3FFFDCC Offset: 0x3FFFDCC VA: 0x3FFFDCC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3FFFDD0 Offset: 0x3FFFDD0 VA: 0x3FFFDD0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3FFFFA0 Offset: 0x3FFFFA0 VA: 0x3FFFFA0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3FFFFA8 Offset: 0x3FFFFA8 VA: 0x3FFFFA8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3FFFFE8 Offset: 0x3FFFFE8 VA: 0x3FFFFE8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
