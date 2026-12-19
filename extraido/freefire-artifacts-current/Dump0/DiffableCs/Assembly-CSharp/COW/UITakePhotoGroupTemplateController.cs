// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UITakePhotoGroupTemplateController : UITakePhotoGroupTemplateBaseController, IUIModelDataChangeObserver // TypeDefIndex: 23554
{

	// Fields
	private UITakePhotoGroupTemplateView m_View; // 0x118
	private List<GroupPhotoTemplateData> m_TemplateDataList; // 0x120
	private List<GroupPhotoTemplateData> m_ShowTemplateDataList; // 0x128
	private List<PhotoEditBackgroundData> m_EditBackGroundDatas; // 0x130
	private uint m_SelectedTemplateId; // 0x138
	private uint m_SelectedBackGroundId; // 0x13C
	private UIModelTakePhoto m_ModelTakePhoto; // 0x140
	private bool m_IsSquadTreasure; // 0x148
	private ETemplateType m_TemplateType; // 0x14C
	private UITipsNormalController m_TipsCtrlPhotoTemplate; // 0x150
	private UITipsNormalController m_TipsCtrlPhotoEditBackGround; // 0x158
	private List<PhotoBackGroundData> m_BigEventBackGroundDatas; // 0x160
	private uint m_SelectedPhotoBgId; // 0x168
	private string m_CurrentFrontBgCdnUrl; // 0x170
	private uint m_CurrentFrontBgEndTime; // 0x178
	private Action m_CurrentFrontBgCallBack; // 0x180

	// Methods

	// RVA: 0x40249E8 Offset: 0x40249E8 VA: 0x40249E8
	public static ResourceID GetResourceID() { }

	// RVA: 0x4024A94 Offset: 0x4024A94 VA: 0x4024A94 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x40250F0 Offset: 0x40250F0 VA: 0x40250F0 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x4025360 Offset: 0x4025360 VA: 0x4025360 Slot: 58
	protected override UIEasyListItemController OpenItemControllerInteral(Transform parent) { }

	// RVA: 0x40257EC Offset: 0x40257EC VA: 0x40257EC Slot: 59
	protected override void InitView() { }

	// RVA: 0x4025900 Offset: 0x4025900 VA: 0x4025900 Slot: 62
	protected override string GetExpandAnimStr(bool isExpand) { }

	// RVA: 0x40259C8 Offset: 0x40259C8 VA: 0x40259C8
	public void SetIsSquadTreasure(bool isSquadTreasure) { }

	// RVA: 0x4025A30 Offset: 0x4025A30 VA: 0x4025A30 Slot: 60
	public override void SetData(List<GroupPhotoTemplateData> list, uint templateId = 0, uint templateType = 0) { }

	// RVA: 0x4025CB4 Offset: 0x4025CB4 VA: 0x4025CB4
	private void RefreshTabButtonStates() { }

	// RVA: 0x4024FD8 Offset: 0x4024FD8 VA: 0x4024FD8
	private void InitEditBackGroundDatas() { }

	[IteratorStateMachine]
	// RVA: 0x4025BD4 Offset: 0x4025BD4 VA: 0x4025BD4
	private IEnumerator RefreshTemplateList(List<GroupPhotoTemplateData> list, uint templateId = 0) { }

	[IteratorStateMachine]
	// RVA: 0x4025DC0 Offset: 0x4025DC0 VA: 0x4025DC0
	private IEnumerator RefreshGroundEditList() { }

	[IteratorStateMachine]
	// RVA: 0x4025FA0 Offset: 0x4025FA0 VA: 0x4025FA0
	private IEnumerator RefreshAnchor() { }

	// RVA: 0x40260D4 Offset: 0x40260D4 VA: 0x40260D4
	public void HideCheckContainer() { }

	// RVA: 0x4026148 Offset: 0x4026148 VA: 0x4026148
	public void SetCheckContainerVisible(bool visible) { }

	// RVA: 0x402620C Offset: 0x402620C VA: 0x402620C
	public void SetNameVisible(bool visible) { }

	// RVA: 0x4026340 Offset: 0x4026340 VA: 0x4026340
	public void SetSparkPetControlVisible(bool visible) { }

	// RVA: 0x402646C Offset: 0x402646C VA: 0x402646C
	public void RefreshSparkPetCheck(bool canShowSparkPet, bool isShowSparkPet) { }

	// RVA: 0x4026554 Offset: 0x4026554 VA: 0x4026554
	private void OnSparkPetUncheckClick() { }

	// RVA: 0x4026680 Offset: 0x4026680 VA: 0x4026680
	private void OnBackGrouundEditBtnClick() { }

	// RVA: 0x402696C Offset: 0x402696C VA: 0x402696C
	private void OnPhotoTemplateBtnClick() { }

	// RVA: 0x4025E70 Offset: 0x4025E70 VA: 0x4025E70
	private void OnInitPhotoBgTab() { }

	// RVA: 0x4026BD0 Offset: 0x4026BD0 VA: 0x4026BD0
	public void ClearPhotoBgData() { }

	// RVA: 0x402714C Offset: 0x402714C VA: 0x402714C
	public void RefreshPhotoBgTab() { }

	// RVA: 0x40276C8 Offset: 0x40276C8 VA: 0x40276C8
	private void OnBigEventGroundBtnClick() { }

	// RVA: 0x40279A0 Offset: 0x40279A0 VA: 0x40279A0
	private void InitBigEventBackGroundDatas() { }

	[IteratorStateMachine]
	// RVA: 0x4027A18 Offset: 0x4027A18 VA: 0x4027A18
	protected IEnumerator RefreshBigEventGroundList() { }

	// RVA: 0x4027AF4 Offset: 0x4027AF4 VA: 0x4027AF4
	public void OnSelectBigEventGround(PhotoBackGroundData bigEventBackGroundData, Action successCallBack) { }

	// RVA: 0x4027BDC Offset: 0x4027BDC VA: 0x4027BDC
	protected void SetBgFrontEndScene(string frontBgCdn, uint endTime, Action successCallBack) { }

	// RVA: 0x4026E28 Offset: 0x4026E28 VA: 0x4026E28
	protected void ClearBgFrontEndScene() { }

	// RVA: 0x402823C Offset: 0x402823C VA: 0x402823C
	private Vector3 CalculateBottomAnchoredPosition() { }

	// RVA: 0x4027F80 Offset: 0x4027F80 VA: 0x4027F80
	private void SetFrontBgCdnTexture(string url, uint endTime) { }

	// RVA: 0x4026C58 Offset: 0x4026C58 VA: 0x4026C58
	private void ClearFrontBgCdnTexture() { }

	// RVA: 0x40282B0 Offset: 0x40282B0 VA: 0x40282B0
	public void OnFrontBgDownloadFailed(CDNDownloadFailedInfo info) { }

	// RVA: 0x40284A8 Offset: 0x40284A8 VA: 0x40284A8
	private void OnFrontBgDowloadFinished(ResultTextureInfo texture) { }

	// RVA: 0x4028384 Offset: 0x4028384 VA: 0x4028384
	private void CheckFrontBgCdnTextureIsCorrect(string url, uint endTime) { }

	// RVA: 0x4028680 Offset: 0x4028680 VA: 0x4028680 Slot: 61
	public override void OnSelectTemplate(GroupPhotoTemplateData templateData) { }

	// RVA: 0x4028734 Offset: 0x4028734 VA: 0x4028734 Slot: 63
	private void GCommon.IUIModelDataChangeObserver.OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x4028A54 Offset: 0x4028A54 VA: 0x4028A54 Slot: 64
	private uint GCommon.IUIModelDataChangeObserver.GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x4028878 Offset: 0x4028878 VA: 0x4028878
	private void RefreshTemplateListAfterDownload() { }

	// RVA: 0x402515C Offset: 0x402515C VA: 0x402515C
	private void RefreshGroupTemplateRedTipsWhenUIClose() { }

	// RVA: 0x4028B20 Offset: 0x4028B20 VA: 0x4028B20
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x4028B24 Offset: 0x4028B24 VA: 0x4028B24
	private bool <RefreshPhotoBgTab>b__36_1(GroupPhotoTemplateData x) { }

	[CompilerGenerated]
	// RVA: 0x4028B48 Offset: 0x4028B48 VA: 0x4028B48
	private bool <RefreshBigEventGroundList>b__39_0(PhotoBackGroundData x) { }

	[CompilerGenerated]
	// RVA: 0x4028B6C Offset: 0x4028B6C VA: 0x4028B6C
	private bool <RefreshTemplateListAfterDownload>b__55_0(GroupPhotoTemplateData x) { }

	// RVA: 0x4028B90 Offset: 0x4028B90 VA: 0x4028B90
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x4028B94 Offset: 0x4028B94 VA: 0x4028B94
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x4028B9C Offset: 0x4028B9C VA: 0x4028B9C
	public void <>iFixBaseProxy_SetData(List<GroupPhotoTemplateData> P0, uint P1, uint P2) { }

	// RVA: 0x4028C20 Offset: 0x4028C20 VA: 0x4028C20
	public void <>iFixBaseProxy_OnSelectTemplate(GroupPhotoTemplateData P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 23548
{

	// Fields
	public static readonly UITakePhotoGroupTemplateController.<>c <>9; // 0x0
	public static Predicate<PhotoBackGroundData> <>9__36_0; // 0x8

	// Methods

	// RVA: 0x4028C84 Offset: 0x4028C84 VA: 0x4028C84
	private static void .cctor() { }

	// RVA: 0x4028CE8 Offset: 0x4028CE8 VA: 0x4028CE8
	public void .ctor() { }

	// RVA: 0x4028CF0 Offset: 0x4028CF0 VA: 0x4028CF0
	internal bool <RefreshPhotoBgTab>b__36_0(PhotoBackGroundData photoBgData) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass21_0 // TypeDefIndex: 23549
{

	// Fields
	public uint templateId; // 0x10

	// Methods

	// RVA: 0x4028D4C Offset: 0x4028D4C VA: 0x4028D4C
	public void .ctor() { }

	// RVA: 0x4028D54 Offset: 0x4028D54 VA: 0x4028D54
	internal bool <RefreshTemplateList>b__0(GroupPhotoTemplateData x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RefreshAnchor>d__23 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23550
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UITakePhotoGroupTemplateController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x40260A8 Offset: 0x40260A8 VA: 0x40260A8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x4028D78 Offset: 0x4028D78 VA: 0x4028D78 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x4028D7C Offset: 0x4028D7C VA: 0x4028D7C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x4028E3C Offset: 0x4028E3C VA: 0x4028E3C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x4028E44 Offset: 0x4028E44 VA: 0x4028E44 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x4028E84 Offset: 0x4028E84 VA: 0x4028E84 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RefreshBigEventGroundList>d__39 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23551
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UITakePhotoGroupTemplateController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x4027AC8 Offset: 0x4027AC8 VA: 0x4027AC8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x4028E8C Offset: 0x4028E8C VA: 0x4028E8C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x4028E90 Offset: 0x4028E90 VA: 0x4028E90 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x402917C Offset: 0x402917C VA: 0x402917C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x4029184 Offset: 0x4029184 VA: 0x4029184 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x40291C4 Offset: 0x40291C4 VA: 0x40291C4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RefreshGroundEditList>d__22 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23552
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UITakePhotoGroupTemplateController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x402607C Offset: 0x402607C VA: 0x402607C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x40291CC Offset: 0x40291CC VA: 0x40291CC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x40291D0 Offset: 0x40291D0 VA: 0x40291D0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x40293BC Offset: 0x40293BC VA: 0x40293BC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x40293C4 Offset: 0x40293C4 VA: 0x40293C4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x4029404 Offset: 0x4029404 VA: 0x4029404 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RefreshTemplateList>d__21 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23553
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public uint templateId; // 0x20
	public List<GroupPhotoTemplateData> list; // 0x28
	public UITakePhotoGroupTemplateController <>4__this; // 0x30
	private UITakePhotoGroupTemplateController.<>c__DisplayClass21_0 <>8__1; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x4026050 Offset: 0x4026050 VA: 0x4026050
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x402940C Offset: 0x402940C VA: 0x402940C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x4029410 Offset: 0x4029410 VA: 0x4029410 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x40298C8 Offset: 0x40298C8 VA: 0x40298C8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x40298D0 Offset: 0x40298D0 VA: 0x40298D0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x4029910 Offset: 0x4029910 VA: 0x4029910 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
