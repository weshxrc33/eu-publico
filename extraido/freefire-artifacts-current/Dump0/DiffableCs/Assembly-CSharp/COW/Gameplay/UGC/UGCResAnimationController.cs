// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCResAnimationController : UGCResource // TypeDefIndex: 33292
{

	// Fields
	private HKKEPLOBMMP m_resData; // 0x50
	private UGCResBodyPartDef m_bodyPartDef; // 0x58
	private List<NOCAFFPLBFG> m_bodyPartDataList; // 0x60
	private List<UGCResAnimationClip> m_dependAnimation; // 0x68
	private Dictionary<string, UGCResAnimationClip> m_nameOrUUID2AnimationClip; // 0x70
	private Dictionary<string, UGCResAnimationClip> m_usedName2AnimationClip; // 0x78
	private List<UGCResAnimationClip> m_loadedAnimationClips; // 0x80

	// Properties
	public HKKEPLOBMMP ResData { get; }
	public UGCResBodyPartDef BodyPartDef { get; }
	public List<NOCAFFPLBFG> BodyPartDataList { get; }
	public bool IsSupportAnimation { get; }
	public bool IsSupportAnimator { get; }

	// Methods

	// RVA: 0x58F86C8 Offset: 0x58F86C8 VA: 0x58F86C8
	public HKKEPLOBMMP get_ResData() { }

	// RVA: 0x58F8780 Offset: 0x58F8780 VA: 0x58F8780
	public UGCResBodyPartDef get_BodyPartDef() { }

	// RVA: 0x58F87E0 Offset: 0x58F87E0 VA: 0x58F87E0
	public List<NOCAFFPLBFG> get_BodyPartDataList() { }

	// RVA: 0x58F892C Offset: 0x58F892C VA: 0x58F892C
	private void validateBodyPartList() { }

	// RVA: 0x58F8C84 Offset: 0x58F8C84 VA: 0x58F8C84
	private void ClearOtherResDependence() { }

	// RVA: 0x58F8F20 Offset: 0x58F8F20 VA: 0x58F8F20
	public UGCResAnimationClip GetClipByName(string name) { }

	// RVA: 0x58F8FE4 Offset: 0x58F8FE4 VA: 0x58F8FE4
	public UGCResAnimationClip GetClipByUUID(string uuid) { }

	// RVA: 0x58F90A8 Offset: 0x58F90A8 VA: 0x58F90A8 Slot: 6
	public override bool LoadFromData(byte[] data) { }

	[IDTag(1)]
	// RVA: 0x58F93E8 Offset: 0x58F93E8 VA: 0x58F93E8
	private void fixClipLocalStartTimeForOldVersion() { }

	[IDTag(0)]
	// RVA: 0x58FA004 Offset: 0x58FA004 VA: 0x58FA004
	private void fixClipLocalStartTimeForOldVersion(GANAEOOGJFH state, string bodyPartName) { }

	// RVA: 0x58FA19C Offset: 0x58FA19C VA: 0x58FA19C
	public void CreateAsEmpty() { }

	// RVA: 0x58FA24C Offset: 0x58FA24C VA: 0x58FA24C
	private void OnAnimationChanged(UGCResource res) { }

	// RVA: 0x58FA2B0 Offset: 0x58FA2B0 VA: 0x58FA2B0 Slot: 7
	public override void OnUnityObjectLoaded(bool isSucc, Object resObject) { }

	// RVA: 0x58FA454 Offset: 0x58FA454 VA: 0x58FA454 Slot: 9
	public override void ReleaseUnityResRef() { }

	// RVA: 0x58F979C Offset: 0x58F979C VA: 0x58F979C
	private void LoadAnimationClip() { }

	// RVA: 0x58FA4D0 Offset: 0x58FA4D0 VA: 0x58FA4D0
	public bool get_IsSupportAnimation() { }

	// RVA: 0x58FA698 Offset: 0x58FA698 VA: 0x58FA698
	public bool get_IsSupportAnimator() { }

	[IDTag(0)]
	// RVA: 0x58FA858 Offset: 0x58FA858 VA: 0x58FA858
	public void SetupAnimation(UGCAnimPlayable_Simple animation) { }

	[IDTag(1)]
	// RVA: 0x58FAB88 Offset: 0x58FAB88 VA: 0x58FAB88
	public void SetupAnimation(Animation animation) { }

	// RVA: 0x58FAE84 Offset: 0x58FAE84 VA: 0x58FAE84
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x58FAF88 Offset: 0x58FAF88 VA: 0x58FAF88
	private void <LoadFromData>b__17_0(bool succ, UGCResBodyPartDef resObj) { }

	[CompilerGenerated]
	// RVA: 0x58FAFCC Offset: 0x58FAFCC VA: 0x58FAFCC
	private void <LoadAnimationClip>b__24_0(bool succ, UGCResAnimationClip resObj) { }

	[CompilerGenerated]
	// RVA: 0x58FB064 Offset: 0x58FB064 VA: 0x58FB064
	private void <LoadAnimationClip>b__24_1(bool succ, UGCResAnimationClip resObj) { }

	// RVA: 0x58FB094 Offset: 0x58FB094 VA: 0x58FB094
	public bool <>iFixBaseProxy_LoadFromData(byte[] P0) { }

	// RVA: 0x58FB09C Offset: 0x58FB09C VA: 0x58FB09C
	public void <>iFixBaseProxy_OnUnityObjectLoaded(bool P0, Object P1) { }

	// RVA: 0x58FB0A4 Offset: 0x58FB0A4 VA: 0x58FB0A4
	public void <>iFixBaseProxy_ReleaseUnityResRef() { }
}
