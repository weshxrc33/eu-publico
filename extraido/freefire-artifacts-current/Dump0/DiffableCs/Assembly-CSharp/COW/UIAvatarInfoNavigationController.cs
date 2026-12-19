// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIAvatarInfoNavigationController : UIPreviewNavigationController, IUIModelDataChangeObserver // TypeDefIndex: 19760
{

	// Fields
	private UIModelEvoPass m_ModelEvoPass; // 0x150
	private Vector3 AvatarModelPosOnExpand; // 0x158
	private Vector3 AvatarModelPosOnShrink; // 0x164
	private Vector3 PresetAgentPosOnExpand; // 0x170
	private Vector3 PresetAgentPosOnShrink; // 0x17C
	private UIPresetAgentController m_PresetAgentCtrl; // 0x188
	private uint m_CurrentShowAvatarID; // 0x190
	private uint m_LastSelectAvatarID; // 0x194
	public const string FIRST_CHARA_KEY = "HAS_SEEN_CHARACTER";
	private uint m_PlayVoiceDelayCall; // 0x198
	private UIAvatarInfoNavigationView m_View; // 0x1A0
	private UIAvatarInfoLeftController m_AvatarInfoLeftCtrl; // 0x1A8
	private UIAvatarInfoRightController m_AvatarInfoRightCtrl; // 0x1B0
	private UIModelAvatarProfile m_ModelAvatarProfile; // 0x1B8
	private UIModelLoadout m_ModelLoadout; // 0x1C0
	private TweenPosition m_TweenPosition; // 0x1C8
	private Coroutine DelayCreatAvatarInfoLeftCor; // 0x1D0
	private bool m_HasPendingPreviewAvatarRefresh; // 0x1D8
	private UiAvatarinfoDownloadUpdateContext m_PendingPreviewAvatarRefreshParam; // 0x1E0

	// Properties
	private bool m_IsLeftExtend { get; }
	public uint GetCurrentShowAvatar { get; }
	public uint GetLastSelectAvatar { get; }
	private UIAvatarInfoLeftController AvatarInfoLeftCtrl { get; }
	private UIAvatarInfoRightController AvatarInfoRightCtrl { get; }

	// Methods

	// RVA: 0x2D34494 Offset: 0x2D34494 VA: 0x2D34494
	private bool get_m_IsLeftExtend() { }

	// RVA: 0x2D28790 Offset: 0x2D28790 VA: 0x2D28790
	public uint get_GetCurrentShowAvatar() { }

	// RVA: 0x2D28954 Offset: 0x2D28954 VA: 0x2D28954
	public uint get_GetLastSelectAvatar() { }

	// RVA: 0x2D34704 Offset: 0x2D34704 VA: 0x2D34704
	public static ResourceID GetResourceID() { }

	// RVA: 0x2D34688 Offset: 0x2D34688 VA: 0x2D34688
	private UIAvatarInfoLeftController get_AvatarInfoLeftCtrl() { }

	// RVA: 0x2D3490C Offset: 0x2D3490C VA: 0x2D3490C
	private UIAvatarInfoRightController get_AvatarInfoRightCtrl() { }

	// RVA: 0x2D34A20 Offset: 0x2D34A20 VA: 0x2D34A20 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2D352D0 Offset: 0x2D352D0 VA: 0x2D352D0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2D355B4 Offset: 0x2D355B4 VA: 0x2D355B4 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x2D347B0 Offset: 0x2D347B0 VA: 0x2D347B0
	private void UrgentCreateAvatarInfoLeft() { }

	[IteratorStateMachine]
	// RVA: 0x2D35050 Offset: 0x2D35050 VA: 0x2D35050
	private IEnumerator DelayCreatAvatarInfoLeft() { }

	// RVA: 0x2D35E08 Offset: 0x2D35E08 VA: 0x2D35E08
	private void RefreshPreviewAvatar(UiAvatarinfoDownloadUpdateContext param) { }

	// RVA: 0x2D36650 Offset: 0x2D36650 VA: 0x2D36650 Slot: 60
	protected override void OnPopupWindowListChange() { }

	// RVA: 0x2D35100 Offset: 0x2D35100 VA: 0x2D35100
	private void RefreshPresetAgent() { }

	// RVA: 0x2D35CB4 Offset: 0x2D35CB4 VA: 0x2D35CB4
	private void RefreshPresetAgentPos() { }

	// RVA: 0x2D35B78 Offset: 0x2D35B78 VA: 0x2D35B78
	private void UpdateAvatarPos() { }

	// RVA: 0x2D36790 Offset: 0x2D36790 VA: 0x2D36790
	public void UpdateAvatarSkinColor(float value) { }

	// RVA: 0x2D2D4F0 Offset: 0x2D2D4F0 VA: 0x2D2D4F0
	public void LeftFolderBtnClicked(bool isExtend) { }

	// RVA: 0x2D368F4 Offset: 0x2D368F4 VA: 0x2D368F4
	private void OnOriginalOrAwakenAvatarSwitch(uint id) { }

	// RVA: 0x2D36ABC Offset: 0x2D36ABC VA: 0x2D36ABC
	private void OnSwitchShowAvatar(uint newCurShowAvatarID) { }

	// RVA: 0x2D35884 Offset: 0x2D35884 VA: 0x2D35884
	private void RefreshExpireTime() { }

	// RVA: 0x2D35AF0 Offset: 0x2D35AF0 VA: 0x2D35AF0
	private void RefreshEvopassTip() { }

	// RVA: 0x2D36B80 Offset: 0x2D36B80 VA: 0x2D36B80
	private void OnEvoPassTipClick() { }

	// RVA: 0x2D36D14 Offset: 0x2D36D14 VA: 0x2D36D14
	private void OnAvatarEquip(uint id) { }

	// RVA: 0x2D36FE4 Offset: 0x2D36FE4 VA: 0x2D36FE4
	private void OnAvatarSelect(uint id) { }

	// RVA: 0x2D3723C Offset: 0x2D3723C VA: 0x2D3723C
	private void OnVaultBtnClick() { }

	// RVA: 0x2D36DA4 Offset: 0x2D36DA4 VA: 0x2D36DA4
	private void RefreshAvatarInfoNavi(bool forceRefreshLeft = false, bool forceRefreshRight = false) { }

	// RVA: 0x2D37128 Offset: 0x2D37128 VA: 0x2D37128
	private void UploadAvatarSkinColor() { }

	// RVA: 0x2D37C44 Offset: 0x2D37C44 VA: 0x2D37C44 Slot: 73
	public override List<string> GetNeedShowUI3dObjectNames() { }

	// RVA: 0x2D37D9C Offset: 0x2D37D9C VA: 0x2D37D9C Slot: 58
	public override void OnNavigationClosed() { }

	// RVA: 0x2D38398 Offset: 0x2D38398 VA: 0x2D38398
	public void SendSelectedMsg() { }

	// RVA: 0x2D38498 Offset: 0x2D38498 VA: 0x2D38498 Slot: 120
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2D38528 Offset: 0x2D38528 VA: 0x2D38528 Slot: 119
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2D38A78 Offset: 0x2D38A78 VA: 0x2D38A78 Slot: 92
	protected override UIWidget GetFrontEndPreviewBorder() { }

	// RVA: 0x2D38AE0 Offset: 0x2D38AE0 VA: 0x2D38AE0 Slot: 93
	protected override FrontendPreviewType GetPreviewUIType() { }

	// RVA: 0x2D38B40 Offset: 0x2D38B40 VA: 0x2D38B40
	public void .ctor() { }

	// RVA: 0x2D38B6C Offset: 0x2D38B6C VA: 0x2D38B6C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2D38B74 Offset: 0x2D38B74 VA: 0x2D38B74
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x2D38B7C Offset: 0x2D38B7C VA: 0x2D38B7C
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x2D38B84 Offset: 0x2D38B84 VA: 0x2D38B84
	public void <>iFixBaseProxy_OnPopupWindowListChange() { }

	// RVA: 0x2D38B8C Offset: 0x2D38B8C VA: 0x2D38B8C
	public List<string> <>iFixBaseProxy_GetNeedShowUI3dObjectNames() { }

	// RVA: 0x2D38B94 Offset: 0x2D38B94 VA: 0x2D38B94
	public void <>iFixBaseProxy_OnNavigationClosed() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 19758
{

	// Fields
	public static readonly UIAvatarInfoNavigationController.<>c <>9; // 0x0
	public static Predicate<AvatarSuit> <>9__35_0; // 0x8
	public static Predicate<Item> <>9__44_0; // 0x10

	// Methods

	// RVA: 0x2D38B9C Offset: 0x2D38B9C VA: 0x2D38B9C
	private static void .cctor() { }

	// RVA: 0x2D38C00 Offset: 0x2D38C00 VA: 0x2D38C00
	public void .ctor() { }

	// RVA: 0x2D38C08 Offset: 0x2D38C08 VA: 0x2D38C08
	internal bool <RefreshPreviewAvatar>b__35_0(AvatarSuit x) { }

	// RVA: 0x2D38C20 Offset: 0x2D38C20 VA: 0x2D38C20
	internal bool <RefreshExpireTime>b__44_0(Item temp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayCreatAvatarInfoLeft>d__34 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 19759
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIAvatarInfoNavigationController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2D35DDC Offset: 0x2D35DDC VA: 0x2D35DDC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2D38C48 Offset: 0x2D38C48 VA: 0x2D38C48 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2D38C4C Offset: 0x2D38C4C VA: 0x2D38C4C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2D38D74 Offset: 0x2D38D74 VA: 0x2D38D74 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2D38D7C Offset: 0x2D38D7C VA: 0x2D38D7C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2D38DBC Offset: 0x2D38DBC VA: 0x2D38DBC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
