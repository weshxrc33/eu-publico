// Dll : Assembly-CSharp.dll
// Namespace: COW
internal abstract class UIHGSnowDifficultySelectionBaseItemController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 17046
{

	// Fields
	protected UIModelHuntingGround.HuntingGroundMissionData m_Data; // 0xB0
	protected UIModelHuntingGround m_Model; // 0xB8
	protected UIModelMapOpeningInfo m_ModelMap; // 0xC0
	protected UIModelOptionalDownload m_ModelDownload; // 0xC8
	protected MapModeData m_MapModeData; // 0xD0
	protected UINewDownloadInfoController m_Downloader; // 0xD8
	protected bool m_IsGroupUnlock; // 0xE0
	protected UINetworkTexture CdnBg; // 0xE8
	protected UISprite SpriteAward; // 0xF0
	protected UILabel RecordTitle; // 0xF8
	protected UILabel RecordValue; // 0x100
	protected UIButton BtnRecord; // 0x108
	protected UILabel LabelDifficultyName; // 0x110
	protected UIButton BtnSelectDifficulty; // 0x118
	protected GameObject Record; // 0x120
	protected UIButton BtnAward; // 0x128
	protected GameObject Selected; // 0x130
	protected Animation ClickAnim; // 0x138
	protected Animation MainAnim; // 0x140
	protected Animation UnlockAnim; // 0x148
	protected GameObject LockEffect; // 0x150
	protected GameObject UnlockEffect; // 0x158
	protected GameObject LabelNodata; // 0x160
	protected UIWidget GuideWidget; // 0x168
	protected Transform DownloaderConatainer; // 0x170
	protected GameObject AwardEffect; // 0x178
	protected UINetworkTexture LockCdnBg; // 0x180
	protected TweenRotation AwardAnim; // 0x188
	protected UISprite Bg; // 0x190
	protected UISprite Line; // 0x198
	protected AnimatedAlpha Alp; // 0x1A0
	protected bool m_NeedDownloadController; // 0x1A8
	private static readonly string[] ITEM_BGS; // 0x0
	private static readonly uint[] ITEM_BG_COLOR; // 0x8

	// Methods

	// RVA: 0x2064DA0 Offset: 0x2064DA0 VA: 0x2064DA0 Slot: 26
	protected override void OnUIInit() { }

	//  Slot: 58
	protected abstract void InitView();

	// RVA: 0x20650B8 Offset: 0x20650B8 VA: 0x20650B8
	public void SetBgByIndex(int index) { }

	// RVA: 0x20652B8 Offset: 0x20652B8 VA: 0x20652B8 Slot: 59
	public virtual void SetViewData(UIModelHuntingGround.HuntingGroundMissionData data) { }

	// RVA: 0x2065778 Offset: 0x2065778 VA: 0x2065778
	private void UpdateDownloadList() { }

	// RVA: 0x2065BF0 Offset: 0x2065BF0 VA: 0x2065BF0
	protected void TryDownloadMapRes() { }

	// RVA: 0x2065678 Offset: 0x2065678 VA: 0x2065678
	private void RefreshAward() { }

	// RVA: 0x2065F9C Offset: 0x2065F9C VA: 0x2065F9C
	public UIWidget GetGuideWidget() { }

	// RVA: 0x2065FFC Offset: 0x2065FFC VA: 0x2065FFC
	public UIButton GetGuideBtn() { }

	// RVA: 0x206605C Offset: 0x206605C VA: 0x206605C
	public void PlayMainAnim() { }

	[IteratorStateMachine]
	// RVA: 0x20660F0 Offset: 0x20660F0 VA: 0x20660F0
	private IEnumerator PlayUnlockAnim() { }

	[IteratorStateMachine]
	// RVA: 0x20661CC Offset: 0x20661CC VA: 0x20661CC
	private IEnumerator PlayClickAnim() { }

	[IteratorStateMachine]
	// RVA: 0x20662A8 Offset: 0x20662A8 VA: 0x20662A8
	protected IEnumerator SelectDifficulty() { }

	// RVA: 0x2066384 Offset: 0x2066384 VA: 0x2066384
	private void OnItemClick(uint difficulty, uint gamemode) { }

	// RVA: 0x2066440 Offset: 0x2066440 VA: 0x2066440
	private void OnBtnRecordClick() { }

	//  Slot: 60
	protected abstract void OnBtnSelectDifficultyClick();

	// RVA: 0x20665D8 Offset: 0x20665D8 VA: 0x20665D8
	private void OnBtnAwardClick() { }

	// RVA: 0x20668E4 Offset: 0x20668E4 VA: 0x20668E4 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2066AA4 Offset: 0x2066AA4 VA: 0x2066AA4 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2066B60 Offset: 0x2066B60 VA: 0x2066B60
	protected void .ctor() { }

	// RVA: 0x2066BF8 Offset: 0x2066BF8 VA: 0x2066BF8
	private static void .cctor() { }

	// RVA: 0x2066DD4 Offset: 0x2066DD4 VA: 0x2066DD4
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayClickAnim>d__45 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17043
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHGSnowDifficultySelectionBaseItemController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x206627C Offset: 0x206627C VA: 0x206627C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2066DDC Offset: 0x2066DDC VA: 0x2066DDC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2066DE0 Offset: 0x2066DE0 VA: 0x2066DE0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2066FA0 Offset: 0x2066FA0 VA: 0x2066FA0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2066FA8 Offset: 0x2066FA8 VA: 0x2066FA8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2066FE8 Offset: 0x2066FE8 VA: 0x2066FE8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayUnlockAnim>d__44 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17044
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHGSnowDifficultySelectionBaseItemController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x20661A0 Offset: 0x20661A0 VA: 0x20661A0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2066FF0 Offset: 0x2066FF0 VA: 0x2066FF0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2066FF4 Offset: 0x2066FF4 VA: 0x2066FF4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2067510 Offset: 0x2067510 VA: 0x2067510 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2067518 Offset: 0x2067518 VA: 0x2067518 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2067558 Offset: 0x2067558 VA: 0x2067558 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <SelectDifficulty>d__46 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17045
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHGSnowDifficultySelectionBaseItemController <>4__this; // 0x20
	private UIHGSnowDifficultySelectionController <parentCtrl>5__2; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2066358 Offset: 0x2066358 VA: 0x2066358
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2067560 Offset: 0x2067560 VA: 0x2067560 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2067564 Offset: 0x2067564 VA: 0x2067564 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2067744 Offset: 0x2067744 VA: 0x2067744 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x206774C Offset: 0x206774C VA: 0x206774C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x206778C Offset: 0x206778C VA: 0x206778C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
