// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILaunchTagFrameController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 17363
{

	// Fields
	public static readonly string UNKNOWN; // 0x0
	public static readonly string REACH_LIMIT; // 0x8
	public static readonly string FORMAT; // 0x10
	public static readonly string ANIM_GACHA_IN; // 0x18
	public static readonly string ANIM_GROUP_IN_COMMON; // 0x20
	public static readonly string ANIM_FALLBACK_IN; // 0x28
	public static readonly string ANIM_FALLBACK_ENTERGROUP; // 0x30
	public static readonly string ANIM_GROUP_IN_CITYHERO; // 0x38
	public static readonly string ANIM_GROUP_IN_EASTERRABBIT; // 0x40
	public static readonly string ANIM_TOKENTOWERNEW_IN; // 0x48
	public static readonly string ANIM_GROUP_IN_WINTERLAND; // 0x50
	public static readonly string ANIM_TOKENTOWERNEW_IN_WINTERLAND; // 0x58
	public static readonly string ANIM_GACHA_FEATURE_IN_ECLIPSE; // 0x60
	public static readonly string ANIM_GROUP_IN_ECLIPSE; // 0x68
	public static readonly string ANIM_TOKENTOWERNEW_IN_ECLIPSE; // 0x70
	public static readonly string ANIM_GACHA_FEATURE_IN_SILVERBLADE; // 0x78
	public static readonly string ANIM_GROUP_IN_SILVERBLADE; // 0x80
	public static readonly string ANIM_TOKENTOWERNEW_IN_SILVERBLADE; // 0x88
	private const string RES_CITYHERO = "UILAUNCHTAGCITYHERO";
	private const string RES_EASTERRABBIT = "UILAUNCHTAGEASTERRABBIT";
	private const string RES_WINTERLAND = "UILAUNCHTAGWINTERLAND";
	private const string RES_ECLIPSE = "UILAUNCHTAGECLIPSE";
	private const string RES_SILVERBLADE = "UILAUNCHTAGSILVERBLADE";
	public const uint LAUNCH_TAG_LIMIT = 999999;
	public const uint DIGIT_LIMIT = 6;
	private const float LERP_TIME = 3;
	private UIModelInventory m_ModelInventory; // 0xB0
	private UIModelOptionalDownload m_ModelOptionalDownload; // 0xB8
	private UILaunchTagFrameController.EStyle m_Style; // 0xC0
	private UILaunchTagFrameView m_View; // 0xC8
	private uint m_TagID; // 0xD0
	private uint m_ItemID; // 0xD4
	private bool m_IsCommonLaunchTag; // 0xD8
	private bool m_IsOwned; // 0xD9
	private bool m_ButtonEnable; // 0xDA
	private uint m_SerialNumber; // 0xDC
	private bool m_BottomKeyOwnedText; // 0xE0
	private bool m_IsFallback; // 0xE1
	private UILaunchTagFallbackHelper m_FallbackHelper; // 0xE8
	private UINewDownloadInfoController m_Downloader; // 0xF0
	private List<ResourceID> m_DownloadList; // 0xF8
	private bool m_CoroutineNotFinish; // 0x100
	private uint m_CoroutineTargetNumber; // 0x104
	private Coroutine m_Coroutine; // 0x108
	private UILaunchTagHelper m_Helper; // 0x110
	private GameObject m_TagObj; // 0x118
	private ResourceID m_TagResID; // 0x120
	private string m_TagResName; // 0x128
	public Transform ExternResRoot; // 0x130
	public string LogClickFrom; // 0x138

	// Properties
	private Transform ResRoot { get; }

	// Methods

	// RVA: 0x221BC6C Offset: 0x221BC6C VA: 0x221BC6C
	private Transform get_ResRoot() { }

	// RVA: 0x221BD54 Offset: 0x221BD54 VA: 0x221BD54
	public static ResourceID GetResourceID() { }

	// RVA: 0x221BE00 Offset: 0x221BE00 VA: 0x221BE00 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x221C34C Offset: 0x221C34C VA: 0x221C34C
	private void LoadResByTagID() { }

	// RVA: 0x221D298 Offset: 0x221D298 VA: 0x221D298
	private void ReloadTagRes() { }

	// RVA: 0x221D9C0 Offset: 0x221D9C0 VA: 0x221D9C0
	private bool NeedResStateChanged() { }

	// RVA: 0x221CA6C Offset: 0x221CA6C VA: 0x221CA6C
	private void InitFallback(OgTagConfigDesc desc) { }

	// RVA: 0x221DA78 Offset: 0x221DA78 VA: 0x221DA78
	private void AddItemDownloadRes() { }

	// RVA: 0x221DD40 Offset: 0x221DD40 VA: 0x221DD40
	private static bool TryParseFallbackColor(string colorStr, out Color color) { }

	// RVA: 0x221DE44 Offset: 0x221DE44 VA: 0x221DE44
	private void RefreshDownloader() { }

	// RVA: 0x221C98C Offset: 0x221C98C VA: 0x221C98C
	private void CloseDownloader() { }

	// RVA: 0x221E140 Offset: 0x221E140 VA: 0x221E140
	private void OnDownloaderClick() { }

	// RVA: 0x221E360 Offset: 0x221E360 VA: 0x221E360
	private void OnBtnClick() { }

	// RVA: 0x221E684 Offset: 0x221E684 VA: 0x221E684
	private void ShowIntroduceWnd() { }

	// RVA: 0x221ED58 Offset: 0x221ED58 VA: 0x221ED58
	public void SetViewByTagID(uint id, bool owned, uint serialNumber = 520159232, bool requestServerData = true, uint itemID = 0) { }

	// RVA: 0x221D7D0 Offset: 0x221D7D0 VA: 0x221D7D0
	public void SetBottomKeyText(bool isOwnedText) { }

	// RVA: 0x221D310 Offset: 0x221D310 VA: 0x221D310
	private void SetNumberText(uint serialNumber) { }

	// RVA: 0x221C070 Offset: 0x221C070 VA: 0x221C070
	public void SetStyle(UILaunchTagFrameController.EStyle eStyle, bool force = false) { }

	// RVA: 0x221D144 Offset: 0x221D144 VA: 0x221D144
	public void EnableButton(bool enable) { }

	// RVA: 0x221EFD4 Offset: 0x221EFD4 VA: 0x221EFD4
	public void PlayAnim(bool isEnterGroup) { }

	// RVA: 0x221F1E8 Offset: 0x221F1E8 VA: 0x221F1E8
	private bool PlayFallbackAnim(bool isEnterGroup) { }

	// RVA: 0x221F550 Offset: 0x221F550 VA: 0x221F550
	private bool PlaySpecialGachaFeatureInAnim() { }

	// RVA: 0x221F2EC Offset: 0x221F2EC VA: 0x221F2EC
	private bool PlaySpecialEnterGroupAnim() { }

	// RVA: 0x221F7A8 Offset: 0x221F7A8 VA: 0x221F7A8
	public void PlayTokenTowerNewAnim() { }

	// RVA: 0x221F694 Offset: 0x221F694 VA: 0x221F694
	private void PlaySilverbladeAnim(string clipName, string fallbackClipName) { }

	// RVA: 0x221FAAC Offset: 0x221FAAC VA: 0x221FAAC Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x221FD98 Offset: 0x221FD98 VA: 0x221FD98 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x221EF74 Offset: 0x221EF74 VA: 0x221EF74
	private void RequestServerProgress() { }

	// RVA: 0x221FBB4 Offset: 0x221FBB4 VA: 0x221FBB4
	private void OnServerProgressUpdate() { }

	[IteratorStateMachine]
	// RVA: 0x221FE54 Offset: 0x221FE54 VA: 0x221FE54
	public IEnumerator StartNumberRoll(uint start, uint end) { }

	// RVA: 0x221FF50 Offset: 0x221FF50 VA: 0x221FF50
	public void .ctor() { }

	// RVA: 0x2220088 Offset: 0x2220088 VA: 0x2220088
	private static void .cctor() { }

	// RVA: 0x22203B4 Offset: 0x22203B4 VA: 0x22203B4
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EStyle // TypeDefIndex: 17361
{

	// Fields
	public int value__; // 0x0
	public const UILaunchTagFrameController.EStyle Invalid = 0;
	public const UILaunchTagFrameController.EStyle All = 1;
	public const UILaunchTagFrameController.EStyle Icon_Number = 2;
	public const UILaunchTagFrameController.EStyle OnlyIcon = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <StartNumberRoll>d__81 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17362
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UILaunchTagFrameController <>4__this; // 0x20
	public uint start; // 0x28
	public uint end; // 0x2C
	private float <lerpValue>5__2; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x221FF24 Offset: 0x221FF24 VA: 0x221FF24
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x22203BC Offset: 0x22203BC VA: 0x22203BC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x22203C0 Offset: 0x22203C0 VA: 0x22203C0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x22204F0 Offset: 0x22204F0 VA: 0x22204F0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x22204F8 Offset: 0x22204F8 VA: 0x22204F8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2220538 Offset: 0x2220538 VA: 0x2220538 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
