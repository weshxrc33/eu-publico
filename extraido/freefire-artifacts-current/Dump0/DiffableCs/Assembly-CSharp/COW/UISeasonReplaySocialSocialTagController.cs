// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UISeasonReplaySocialSocialTagController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 23443
{

	// Fields
	private UISeasonReplaySocialSocialTagView m_View; // 0xB0
	private List<UISeasonReplaySocialSocialTagItemController> m_TagItemCtrlList; // 0xB8
	private List<UISeasonReplaySocialSocialTagPopUpItemController> m_PopItemCtrlList; // 0xC0
	private UINewDownloadInfoController m_DownloadInfoController; // 0xC8
	private bool m_IsBR; // 0xD0
	private bool m_IsLeft; // 0xD1
	private bool m_IsSelf; // 0xD2
	private bool m_IsTakePhoto; // 0xD3
	private bool m_IsSave; // 0xD4
	private uint m_MaxTakephotoShowCount; // 0xD8
	private SeasonReplaySocialGroupPhotoAvatar m_ReplayGroupPhotoAvatar; // 0xE0
	private GroupPhotoAvatar m_GroupPhotoAvatar; // 0xE8
	private GroupPhotoTemplatePoseData m_GroupPhotoTemplatePoseData; // 0xF0
	private List<SeasonReplayFriendData> m_TempSelectDataList; // 0xF8
	private List<SeasonReplayFriendData> m_CurrentFriendDataList; // 0x100
	private ulong m_AccountId; // 0x108
	private List<ResourceID> m_DownloadList; // 0x110

	// Methods

	// RVA: 0x3F8A510 Offset: 0x3F8A510 VA: 0x3F8A510
	public static ResourceID GetResourceID() { }

	// RVA: 0x3F8A5BC Offset: 0x3F8A5BC VA: 0x3F8A5BC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3F8A994 Offset: 0x3F8A994 VA: 0x3F8A994
	public List<uint> GetCurrentShowRelationList() { }

	// RVA: 0x3F8AC48 Offset: 0x3F8AC48 VA: 0x3F8AC48
	public void BeforeReplayScreenshot() { }

	// RVA: 0x3F8B218 Offset: 0x3F8B218 VA: 0x3F8B218
	public void AfterReplayScreenshot() { }

	// RVA: 0x3F8ADCC Offset: 0x3F8ADCC VA: 0x3F8ADCC
	private void OnSocialTagCollapse() { }

	// RVA: 0x3F8B928 Offset: 0x3F8B928 VA: 0x3F8B928
	private void OnLiked(uint likes, ulong accountId) { }

	// RVA: 0x3F8BB8C Offset: 0x3F8BB8C VA: 0x3F8BB8C
	private void OnLikeBtnClick() { }

	// RVA: 0x3F8C028 Offset: 0x3F8C028 VA: 0x3F8C028
	private void OnEditorSaveBtnClick() { }

	// RVA: 0x3F8CFE4 Offset: 0x3F8CFE4 VA: 0x3F8CFE4
	public void OnChangeBtnClick() { }

	[IteratorStateMachine]
	// RVA: 0x3F8DFA4 Offset: 0x3F8DFA4 VA: 0x3F8DFA4
	private IEnumerator IE(UITable table, UIScrollView scrollview) { }

	// RVA: 0x3F8E0AC Offset: 0x3F8E0AC VA: 0x3F8E0AC
	public bool OnSelectBtnClick(SeasonReplayFriendData data, bool select) { }

	// RVA: 0x3F8E5E0 Offset: 0x3F8E5E0 VA: 0x3F8E5E0
	private void ResetAllPopUpItems() { }

	// RVA: 0x3F8E7D4 Offset: 0x3F8E7D4 VA: 0x3F8E7D4
	public void SetViewData(SeasonReplaySocialGroupPhotoAvatar photoAvatar, GroupPhotoTemplatePoseData poseData, bool isBR, bool isSelf, bool isSpecialLike, bool isPoseReady) { }

	// RVA: 0x3F8F210 Offset: 0x3F8F210 VA: 0x3F8F210
	public void SetTakePhotoGroupViewData(GroupPhotoAvatar photoAvatar, GroupPhotoTemplatePoseData poseData, ulong accountID, bool isBR, uint seasonReplayTab, int poseCount, List<SeasonReplayFriendData> selectedDataList) { }

	// RVA: 0x3F8CCF4 Offset: 0x3F8CCF4 VA: 0x3F8CCF4
	private void SaveSelectedFriendData() { }

	// RVA: 0x3F8B2F8 Offset: 0x3F8B2F8 VA: 0x3F8B2F8
	private void RefreshDownload(List<ResourceID> resList) { }

	// RVA: 0x3F8E9C0 Offset: 0x3F8E9C0 VA: 0x3F8E9C0
	private void RefreshUI(bool isSelf, bool isSpecialLike) { }

	[IteratorStateMachine]
	// RVA: 0x3F8CF34 Offset: 0x3F8CF34 VA: 0x3F8CF34
	private IEnumerator DelayRelationsRepos() { }

	// RVA: 0x3F8F06C Offset: 0x3F8F06C VA: 0x3F8F06C
	private void RefreshPose(bool isPoseReady) { }

	// RVA: 0x3F9061C Offset: 0x3F9061C VA: 0x3F9061C
	public void SetPoseReady() { }

	// RVA: 0x3F90680 Offset: 0x3F90680 VA: 0x3F90680 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3F9070C Offset: 0x3F9070C VA: 0x3F9070C Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3F907DC Offset: 0x3F907DC VA: 0x3F907DC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3F90964 Offset: 0x3F90964 VA: 0x3F90964
	private bool <OnLiked>b__23_0(ulong id) { }

	[CompilerGenerated]
	// RVA: 0x3F90974 Offset: 0x3F90974 VA: 0x3F90974
	private bool <OnLikeBtnClick>b__24_0(ulong id) { }

	[CompilerGenerated]
	// RVA: 0x3F90984 Offset: 0x3F90984 VA: 0x3F90984
	private bool <RefreshUI>b__34_0(ulong id) { }

	[CompilerGenerated]
	// RVA: 0x3F90994 Offset: 0x3F90994 VA: 0x3F90994
	private void <RefreshPose>b__36_0() { }

	// RVA: 0x3F90A74 Offset: 0x3F90A74 VA: 0x3F90A74
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass26_0 // TypeDefIndex: 23437
{

	// Fields
	public List<SeasonReplayFriendData> newSortList; // 0x10
	public int i; // 0x18
	public Predicate<SeasonReplayFriendData> <>9__0; // 0x20

	// Methods

	// RVA: 0x3F8DC38 Offset: 0x3F8DC38 VA: 0x3F8DC38
	public void .ctor() { }

	// RVA: 0x3F90A7C Offset: 0x3F90A7C VA: 0x3F90A7C
	internal bool <OnChangeBtnClick>b__0(SeasonReplayFriendData a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass26_1 // TypeDefIndex: 23438
{

	// Fields
	public SeasonReplayFriendData data; // 0x10

	// Methods

	// RVA: 0x3F8DC40 Offset: 0x3F8DC40 VA: 0x3F8DC40
	public void .ctor() { }

	// RVA: 0x3F90AFC Offset: 0x3F90AFC VA: 0x3F90AFC
	internal bool <OnChangeBtnClick>b__1(SeasonReplayFriendData a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass31_0 // TypeDefIndex: 23439
{

	// Fields
	public SeasonReplayFriendData data; // 0x10

	// Methods

	// RVA: 0x3F902B8 Offset: 0x3F902B8 VA: 0x3F902B8
	public void .ctor() { }

	// RVA: 0x3F90B2C Offset: 0x3F90B2C VA: 0x3F90B2C
	internal bool <SetTakePhotoGroupViewData>b__0(SeasonReplayFriendData x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass33_0 // TypeDefIndex: 23440
{

	// Fields
	public UISeasonReplaySocialSocialTagController <>4__this; // 0x10
	public List<ResourceID> resList; // 0x18

	// Methods

	// RVA: 0x3F902C0 Offset: 0x3F902C0 VA: 0x3F902C0
	public void .ctor() { }

	// RVA: 0x3F90B5C Offset: 0x3F90B5C VA: 0x3F90B5C
	internal void <RefreshDownload>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayRelationsRepos>d__35 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23441
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UISeasonReplaySocialSocialTagController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3F905F0 Offset: 0x3F905F0 VA: 0x3F905F0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3F90D98 Offset: 0x3F90D98 VA: 0x3F90D98 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3F90D9C Offset: 0x3F90D9C VA: 0x3F90D9C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3F90E3C Offset: 0x3F90E3C VA: 0x3F90E3C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3F90E44 Offset: 0x3F90E44 VA: 0x3F90E44 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3F90E84 Offset: 0x3F90E84 VA: 0x3F90E84 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <IE>d__27 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23442
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UITable table; // 0x20
	public UIScrollView scrollview; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3F8E080 Offset: 0x3F8E080 VA: 0x3F8E080
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3F90E8C Offset: 0x3F90E8C VA: 0x3F90E8C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3F90E90 Offset: 0x3F90E90 VA: 0x3F90E90 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3F90F40 Offset: 0x3F90F40 VA: 0x3F90F40 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3F90F48 Offset: 0x3F90F48 VA: 0x3F90F48 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3F90F88 Offset: 0x3F90F88 VA: 0x3F90F88 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
