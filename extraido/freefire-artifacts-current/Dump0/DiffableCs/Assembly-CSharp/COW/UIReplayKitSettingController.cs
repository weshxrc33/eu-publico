// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIReplayKitSettingController : UISettingContentBase // TypeDefIndex: 19116
{

	// Fields
	private UIReplayKitSettingView m_View; // 0xC0
	private Dictionary<int, UICommonSettingContentController> m_CtrlDict; // 0xC8
	private Dictionary<int, CommonSettingContentData> m_DataDict; // 0xD0

	// Methods

	// RVA: 0x2A41D54 Offset: 0x2A41D54 VA: 0x2A41D54
	public static ResourceID GetResourceID() { }

	// RVA: 0x2A41E00 Offset: 0x2A41E00 VA: 0x2A41E00 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2A42A24 Offset: 0x2A42A24 VA: 0x2A42A24
	private void ResetScrollViewWidth() { }

	// RVA: 0x2A42B58 Offset: 0x2A42B58 VA: 0x2A42B58
	private void Start() { }

	[IteratorStateMachine]
	// RVA: 0x2A42BCC Offset: 0x2A42BCC VA: 0x2A42BCC
	private IEnumerator RefreshScroll() { }

	// RVA: 0x2A42CA8 Offset: 0x2A42CA8 VA: 0x2A42CA8 Slot: 58
	public override void RefreshContent() { }

	// RVA: 0x2A42DE0 Offset: 0x2A42DE0 VA: 0x2A42DE0
	private void RefreshHighlightRecordSettingData() { }

	// RVA: 0x2A43038 Offset: 0x2A43038 VA: 0x2A43038
	private void RefreshBtnsState() { }

	// RVA: 0x2A4370C Offset: 0x2A4370C VA: 0x2A4370C
	private void RefreshRecrodSettingContent(UIReplayKitSettingController.SettingBlock setting) { }

	// RVA: 0x2A424D0 Offset: 0x2A424D0 VA: 0x2A424D0
	private CommonSettingContentData CreateReplayBlockData() { }

	// RVA: 0x2A438C0 Offset: 0x2A438C0 VA: 0x2A438C0
	private CommonSettingItemDataToggleBtns CreateReplayData() { }

	// RVA: 0x2A43D20 Offset: 0x2A43D20 VA: 0x2A43D20
	private int GetReplaySetting() { }

	// RVA: 0x2A425E4 Offset: 0x2A425E4 VA: 0x2A425E4
	private CommonSettingContentData CreateCommonBlockData() { }

	// RVA: 0x2A43DD8 Offset: 0x2A43DD8 VA: 0x2A43DD8
	private CommonSettingItemDataToggleBtns CreateInGameData() { }

	// RVA: 0x2A445C0 Offset: 0x2A445C0 VA: 0x2A445C0
	private int GetInGameReplayKitSetting() { }

	// RVA: 0x2A441E4 Offset: 0x2A441E4 VA: 0x2A441E4
	private CommonSettingItemDataToggleBtns CreateLobbyData() { }

	// RVA: 0x2A44678 Offset: 0x2A44678 VA: 0x2A44678
	private int GetLobbyReplayKitSetting() { }

	// RVA: 0x2A4271C Offset: 0x2A4271C VA: 0x2A4271C
	private CommonSettingContentData CreateHighlightRecordSettingData() { }

	// RVA: 0x2A44730 Offset: 0x2A44730 VA: 0x2A44730
	private CommonSettingItemDataToggleBtns CreateHighlightRecordPermissionData() { }

	// RVA: 0x2A44BC0 Offset: 0x2A44BC0 VA: 0x2A44BC0
	private int GetHighlightRecordSetting() { }

	// RVA: 0x2A431FC Offset: 0x2A431FC VA: 0x2A431FC
	private CommonSettingItemDataToggleBtns CreateHighlightPhotoData() { }

	// RVA: 0x2A44C28 Offset: 0x2A44C28 VA: 0x2A44C28
	private int GetHighlightPhotoSetting() { }

	// RVA: 0x2A42910 Offset: 0x2A42910 VA: 0x2A42910
	private CommonSettingContentData CreateAndroidBlockData() { }

	// RVA: 0x2A44CE0 Offset: 0x2A44CE0 VA: 0x2A44CE0
	private CommonSettingItemDataToggleBtns CreateVideoQualityData() { }

	// RVA: 0x2A452A4 Offset: 0x2A452A4 VA: 0x2A452A4
	private int GetVideoQualityReplayKitSetting() { }

	// RVA: 0x2A4531C Offset: 0x2A4531C VA: 0x2A4531C
	private void OnReplayKitSwitchCallback(bool result, bool ingame) { }

	// RVA: 0x2A45468 Offset: 0x2A45468 VA: 0x2A45468
	private void OnClickVideoBtn() { }

	// RVA: 0x2A455E0 Offset: 0x2A455E0 VA: 0x2A455E0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2A457BC Offset: 0x2A457BC VA: 0x2A457BC
	private void <CreateInGameData>b__18_0() { }

	[CompilerGenerated]
	// RVA: 0x2A45874 Offset: 0x2A45874 VA: 0x2A45874
	private void <CreateInGameData>b__18_1(bool permission) { }

	[CompilerGenerated]
	// RVA: 0x2A45978 Offset: 0x2A45978 VA: 0x2A45978
	private void <CreateLobbyData>b__20_0() { }

	[CompilerGenerated]
	// RVA: 0x2A45A30 Offset: 0x2A45A30 VA: 0x2A45A30
	private void <CreateLobbyData>b__20_1(bool permission) { }

	[CompilerGenerated]
	// RVA: 0x2A45B34 Offset: 0x2A45B34 VA: 0x2A45B34
	private void <CreateHighlightRecordPermissionData>b__23_1() { }

	[CompilerGenerated]
	// RVA: 0x2A45BEC Offset: 0x2A45BEC VA: 0x2A45BEC
	private void <CreateHighlightRecordPermissionData>b__23_2(bool permission) { }

	// RVA: 0x2A45C80 Offset: 0x2A45C80 VA: 0x2A45C80
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2A45C84 Offset: 0x2A45C84 VA: 0x2A45C84
	public void <>iFixBaseProxy_RefreshContent() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum SoundSettingKey // TypeDefIndex: 19112
{

	// Fields
	public int value__; // 0x0
	public const UIReplayKitSettingController.SoundSettingKey Replay = 0;
	public const UIReplayKitSettingController.SoundSettingKey InGame = 1;
	public const UIReplayKitSettingController.SoundSettingKey Lobby = 2;
	public const UIReplayKitSettingController.SoundSettingKey Microphone = 3;
	public const UIReplayKitSettingController.SoundSettingKey VideoQuality = 4;
	public const UIReplayKitSettingController.SoundSettingKey HighLighRecordPermission = 5;
	public const UIReplayKitSettingController.SoundSettingKey HighlightPhoto = 6;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum SettingBlock // TypeDefIndex: 19113
{

	// Fields
	public int value__; // 0x0
	public const UIReplayKitSettingController.SettingBlock Replay = 0;
	public const UIReplayKitSettingController.SettingBlock Common = 1;
	public const UIReplayKitSettingController.SettingBlock Microphone = 2;
	public const UIReplayKitSettingController.SettingBlock VideoQuality = 3;
	public const UIReplayKitSettingController.SettingBlock HighLighRecord = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 19114
{

	// Fields
	public static readonly UIReplayKitSettingController.<>c <>9; // 0x0
	public static Action <>9__15_0; // 0x8
	public static Action <>9__15_1; // 0x10
	public static Action <>9__18_2; // 0x18
	public static Action <>9__20_2; // 0x20
	public static Action <>9__23_3; // 0x28
	public static Action <>9__23_0; // 0x30
	public static Action <>9__25_1; // 0x38
	public static Action <>9__25_2; // 0x40
	public static Action <>9__25_0; // 0x48
	public static Action <>9__28_0; // 0x50
	public static Action <>9__28_1; // 0x58
	public static Action <>9__28_2; // 0x60

	// Methods

	// RVA: 0x2A45CF0 Offset: 0x2A45CF0 VA: 0x2A45CF0
	private static void .cctor() { }

	// RVA: 0x2A45D54 Offset: 0x2A45D54 VA: 0x2A45D54
	public void .ctor() { }

	// RVA: 0x2A45D5C Offset: 0x2A45D5C VA: 0x2A45D5C
	internal void <CreateReplayData>b__15_0() { }

	// RVA: 0x2A45DD4 Offset: 0x2A45DD4 VA: 0x2A45DD4
	internal void <CreateReplayData>b__15_1() { }

	// RVA: 0x2A45E4C Offset: 0x2A45E4C VA: 0x2A45E4C
	internal void <CreateInGameData>b__18_2() { }

	// RVA: 0x2A45F38 Offset: 0x2A45F38 VA: 0x2A45F38
	internal void <CreateLobbyData>b__20_2() { }

	// RVA: 0x2A46024 Offset: 0x2A46024 VA: 0x2A46024
	internal void <CreateHighlightRecordPermissionData>b__23_3() { }

	// RVA: 0x2A4609C Offset: 0x2A4609C VA: 0x2A4609C
	internal void <CreateHighlightRecordPermissionData>b__23_0() { }

	// RVA: 0x2A46284 Offset: 0x2A46284 VA: 0x2A46284
	internal void <CreateHighlightPhotoData>b__25_1() { }

	// RVA: 0x2A462FC Offset: 0x2A462FC VA: 0x2A462FC
	internal void <CreateHighlightPhotoData>b__25_2() { }

	// RVA: 0x2A46374 Offset: 0x2A46374 VA: 0x2A46374
	internal void <CreateHighlightPhotoData>b__25_0() { }

	// RVA: 0x2A4655C Offset: 0x2A4655C VA: 0x2A4655C
	internal void <CreateVideoQualityData>b__28_0() { }

	// RVA: 0x2A465D4 Offset: 0x2A465D4 VA: 0x2A465D4
	internal void <CreateVideoQualityData>b__28_1() { }

	// RVA: 0x2A4664C Offset: 0x2A4664C VA: 0x2A4664C
	internal void <CreateVideoQualityData>b__28_2() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RefreshScroll>d__9 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 19115
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIReplayKitSettingController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2A42C7C Offset: 0x2A42C7C VA: 0x2A42C7C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2A466C4 Offset: 0x2A466C4 VA: 0x2A466C4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2A466C8 Offset: 0x2A466C8 VA: 0x2A466C8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2A4679C Offset: 0x2A4679C VA: 0x2A4679C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2A467A4 Offset: 0x2A467A4 VA: 0x2A467A4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2A467E4 Offset: 0x2A467E4 VA: 0x2A467E4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
