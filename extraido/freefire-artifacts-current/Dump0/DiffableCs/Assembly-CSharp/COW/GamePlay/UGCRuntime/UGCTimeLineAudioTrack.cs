// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class UGCTimeLineAudioTrack : UGCTimeLineTrackBase // TypeDefIndex: 38489
{

	// Fields
	private AudioResource m_Cur2DEngineResource; // 0x58
	private string m_AudioResource; // 0x60
	private float m_Speed; // 0x68
	private float m_Volume; // 0x6C
	private TimelineClipLoopType m_LoopType; // 0x70
	private bool m_PlayAudioIng; // 0x74

	// Methods

	// RVA: 0x70096D8 Offset: 0x70096D8 VA: 0x70096D8
	public void .ctor() { }

	// RVA: 0x7009780 Offset: 0x7009780 VA: 0x7009780 Slot: 28
	public override void Destroy() { }

	// RVA: 0x70098CC Offset: 0x70098CC VA: 0x70098CC
	private void ReadKeyFrameDataParameter(KIBACJOLFED keyFrameData) { }

	// RVA: 0x7009C48 Offset: 0x7009C48 VA: 0x7009C48 Slot: 42
	protected override void OnKeyFrameEnter(KIBACJOLFED keyFrameData) { }

	// RVA: 0x7009F38 Offset: 0x7009F38 VA: 0x7009F38 Slot: 43
	protected override void OnKeyFrameLeave(KIBACJOLFED keyFrameData) { }

	// RVA: 0x700A008 Offset: 0x700A008 VA: 0x700A008 Slot: 37
	public override float GetEndTime() { }

	// RVA: 0x700A12C Offset: 0x700A12C VA: 0x700A12C Slot: 39
	public override void OnEnd() { }

	// RVA: 0x7009D24 Offset: 0x7009D24 VA: 0x7009D24
	private void PlayAudio() { }

	// RVA: 0x70097EC Offset: 0x70097EC VA: 0x70097EC
	private void StopCurAudio() { }

	// RVA: 0x700A19C Offset: 0x700A19C VA: 0x700A19C Slot: 41
	public override void Update() { }

	// RVA: 0x700A2C8 Offset: 0x700A2C8 VA: 0x700A2C8 Slot: 46
	public override void OnPlay() { }

	// RVA: 0x700A35C Offset: 0x700A35C VA: 0x700A35C Slot: 47
	public override void OnPause() { }

	// RVA: 0x700A3F0 Offset: 0x700A3F0 VA: 0x700A3F0 Slot: 45
	public override void UpdateCurKeyFrame() { }

	// RVA: 0x700A4C8 Offset: 0x700A4C8 VA: 0x700A4C8
	public void <>iFixBaseProxy_Destroy() { }

	// RVA: 0x700A4CC Offset: 0x700A4CC VA: 0x700A4CC
	public void <>iFixBaseProxy_OnKeyFrameEnter(KIBACJOLFED P0) { }

	// RVA: 0x700A530 Offset: 0x700A530 VA: 0x700A530
	public void <>iFixBaseProxy_OnKeyFrameLeave(KIBACJOLFED P0) { }

	// RVA: 0x700A594 Offset: 0x700A594 VA: 0x700A594
	public float <>iFixBaseProxy_GetEndTime() { }

	// RVA: 0x700A60C Offset: 0x700A60C VA: 0x700A60C
	public void <>iFixBaseProxy_OnEnd() { }

	// RVA: 0x700A610 Offset: 0x700A610 VA: 0x700A610
	public void <>iFixBaseProxy_Update() { }

	// RVA: 0x700A614 Offset: 0x700A614 VA: 0x700A614
	public void <>iFixBaseProxy_OnPlay() { }

	// RVA: 0x700A670 Offset: 0x700A670 VA: 0x700A670
	public void <>iFixBaseProxy_OnPause() { }

	// RVA: 0x700A6CC Offset: 0x700A6CC VA: 0x700A6CC
	public void <>iFixBaseProxy_UpdateCurKeyFrame() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass13_0 // TypeDefIndex: 38488
{

	// Fields
	public UGCTimeLineAudioTrack <>4__this; // 0x10
	public string requestedRes; // 0x18
	public KIBACJOLFED keyFrameAtRequest; // 0x20

	// Methods

	// RVA: 0x700A194 Offset: 0x700A194 VA: 0x700A194
	public void .ctor() { }

	// RVA: 0x700A76C Offset: 0x700A76C VA: 0x700A76C
	internal void <PlayAudio>b__0(AudioResource obj) { }
}
