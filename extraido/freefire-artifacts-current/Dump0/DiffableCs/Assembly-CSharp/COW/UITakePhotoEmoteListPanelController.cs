// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UITakePhotoEmoteListPanelController : UIHudCameraEmotePanelController // TypeDefIndex: 23521
{

	// Fields
	private bool IsPlayingTransformerFirstHalf_Lobby; // 0xD4
	public UIClickMask m_ClickMask; // 0xD8
	public bool IsContinuousPlay; // 0xE0
	public bool IsContinuousPlayBreakByItemClick; // 0xE1
	public bool IsPlayEmoteByList; // 0xE2
	public bool IsBreakByDuoEmote; // 0xE3
	public bool IsBreakByDelayCall; // 0xE4
	private uint m_DelayCallId; // 0xE8
	private UITakePhotoController ParentCtrl; // 0xF0

	// Methods

	// RVA: 0x4000A50 Offset: 0x4000A50 VA: 0x4000A50
	public static ResourceID GetResourceID() { }

	// RVA: 0x4000AFC Offset: 0x4000AFC VA: 0x4000AFC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x4000BF4 Offset: 0x4000BF4 VA: 0x4000BF4 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3FFB17C Offset: 0x3FFB17C VA: 0x3FFB17C
	public UIClickMask GetClickMask() { }

	// RVA: 0x4000D98 Offset: 0x4000D98 VA: 0x4000D98 Slot: 56
	protected override void RegisterEvents() { }

	// RVA: 0x4000ECC Offset: 0x4000ECC VA: 0x4000ECC
	private void OnEmotePanelShow() { }

	// RVA: 0x4000F40 Offset: 0x4000F40 VA: 0x4000F40 Slot: 57
	protected override bool HasBp() { }

	// RVA: 0x4000FFC Offset: 0x4000FFC VA: 0x4000FFC Slot: 58
	protected override uint GetTransfromId() { }

	// RVA: 0x40010BC Offset: 0x40010BC VA: 0x40010BC
	private void HideAllPlayVFX() { }

	// RVA: 0x40012CC Offset: 0x40012CC VA: 0x40012CC Slot: 62
	protected override bool PlayEmote(int index, bool isItemClick = false) { }

	// RVA: 0x40018B8 Offset: 0x40018B8 VA: 0x40018B8
	private void StartDelayCall() { }

	// RVA: 0x4001AB8 Offset: 0x4001AB8 VA: 0x4001AB8 Slot: 65
	protected override void BeforeDoEmoteListReplay() { }

	// RVA: 0x4001CA4 Offset: 0x4001CA4 VA: 0x4001CA4
	public void ClearParamCache() { }

	// RVA: 0x4001774 Offset: 0x4001774 VA: 0x4001774
	public void CancelDelayCall() { }

	// RVA: 0x4001D90 Offset: 0x4001D90 VA: 0x4001D90
	private void OnLocalAvatarEmotionExist(float normalizedTime) { }

	// RVA: 0x400238C Offset: 0x400238C VA: 0x400238C Slot: 64
	public override void OnBtnCloseClick() { }

	// RVA: 0x40023F0 Offset: 0x40023F0 VA: 0x40023F0 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x40025A8 Offset: 0x40025A8 VA: 0x40025A8 Slot: 38
	protected override void OnDestroy() { }

	// RVA: 0x4002778 Offset: 0x4002778 VA: 0x4002778 Slot: 29
	protected override void OnUIOpenAsChild() { }

	// RVA: 0x40028AC Offset: 0x40028AC VA: 0x40028AC Slot: 66
	protected override void DoEmoteListReplay() { }

	// RVA: 0x4002918 Offset: 0x4002918 VA: 0x4002918 Slot: 60
	public override void AddToPlayList(UIHudCameraEmoteItemController item, bool isItemClick = false) { }

	// RVA: 0x3FFF3EC Offset: 0x3FFF3EC VA: 0x3FFF3EC
	public void OnLocalAvatarPlayInviterDuoEmotion(EmoteData emoteData) { }

	// RVA: 0x3FFF744 Offset: 0x3FFF744 VA: 0x3FFF744
	public void OnStopEmotionByDownLoadAvatarAsset(bool beforeplayemote) { }

	// RVA: 0x4002AD4 Offset: 0x4002AD4 VA: 0x4002AD4 Slot: 63
	protected override void Update() { }

	// RVA: 0x4002B30 Offset: 0x4002B30 VA: 0x4002B30
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x4002B38 Offset: 0x4002B38 VA: 0x4002B38
	private void <StartDelayCall>b__19_0() { }

	// RVA: 0x4002D20 Offset: 0x4002D20 VA: 0x4002D20
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x4002D28 Offset: 0x4002D28 VA: 0x4002D28
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x4002D30 Offset: 0x4002D30 VA: 0x4002D30
	public void <>iFixBaseProxy_RegisterEvents() { }

	// RVA: 0x4002D38 Offset: 0x4002D38 VA: 0x4002D38
	public bool <>iFixBaseProxy_HasBp() { }

	// RVA: 0x4002D40 Offset: 0x4002D40 VA: 0x4002D40
	public uint <>iFixBaseProxy_GetTransfromId() { }

	// RVA: 0x4002D48 Offset: 0x4002D48 VA: 0x4002D48
	public bool <>iFixBaseProxy_PlayEmote(int P0, bool P1) { }

	// RVA: 0x4002D50 Offset: 0x4002D50 VA: 0x4002D50
	public void <>iFixBaseProxy_BeforeDoEmoteListReplay() { }

	// RVA: 0x4002D58 Offset: 0x4002D58 VA: 0x4002D58
	public void <>iFixBaseProxy_OnBtnCloseClick() { }

	// RVA: 0x4002D60 Offset: 0x4002D60 VA: 0x4002D60
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x4002D68 Offset: 0x4002D68 VA: 0x4002D68
	public void <>iFixBaseProxy_OnDestroy() { }

	// RVA: 0x4002D70 Offset: 0x4002D70 VA: 0x4002D70
	public void <>iFixBaseProxy_OnUIOpenAsChild() { }

	// RVA: 0x4002D78 Offset: 0x4002D78 VA: 0x4002D78
	public void <>iFixBaseProxy_DoEmoteListReplay() { }

	// RVA: 0x4002D80 Offset: 0x4002D80 VA: 0x4002D80
	public void <>iFixBaseProxy_AddToPlayList(UIHudCameraEmoteItemController P0, bool P1) { }

	// RVA: 0x4002D88 Offset: 0x4002D88 VA: 0x4002D88
	public void <>iFixBaseProxy_Update() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 23520
{

	// Fields
	public static readonly UITakePhotoEmoteListPanelController.<>c <>9; // 0x0
	public static Func<bool> <>9__11_0; // 0x8

	// Methods

	// RVA: 0x4002D90 Offset: 0x4002D90 VA: 0x4002D90
	private static void .cctor() { }

	// RVA: 0x4002DF4 Offset: 0x4002DF4 VA: 0x4002DF4
	public void .ctor() { }

	// RVA: 0x4002DFC Offset: 0x4002DFC VA: 0x4002DFC
	internal bool <OnUIOpen>b__11_0() { }
}
