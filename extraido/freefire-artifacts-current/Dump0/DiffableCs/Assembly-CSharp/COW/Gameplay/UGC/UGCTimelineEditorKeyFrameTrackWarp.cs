// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCTimelineEditorKeyFrameTrackWarp : UGCTimelineEditorTrackBaseWarp // TypeDefIndex: 33131
{

	// Methods

	// RVA: 0x588C0CC Offset: 0x588C0CC VA: 0x588C0CC Slot: 55
	public override bool TryGetScopeKeyFrame(float time, float scope, out UGCTimelineEditorKeyBase keyFrameData) { }

	// RVA: 0x588C2FC Offset: 0x588C2FC VA: 0x588C2FC Slot: 56
	public override bool TryGetKeyFrame(float time, out UGCTimelineEditorKeyBase keyFrameData) { }

	// RVA: 0x588C514 Offset: 0x588C514 VA: 0x588C514
	public void AddOrUpdateVector3PropertyKeyFrame(UGCTimelineEditorKeyFrame editKeyFrame, int propID, string propertyName, DCJIINBALOC type, Vector3 value, bool refreshPreview = true) { }

	[IDTag(1)]
	// RVA: 0x588CDBC Offset: 0x588CDBC VA: 0x588CDBC
	public void AddOrUpdatePropertyKeyFrame(UGCTimelineEditorKeyFrame editKeyFrame, int propID, string propertyName, DCJIINBALOC type, MutableValue value, bool refreshPreview = true) { }

	[IDTag(0)]
	// RVA: 0x588C68C Offset: 0x588C68C VA: 0x588C68C
	private void AddOrUpdatePropertyKeyFrame(UGCTimelineEditorKeyFrame editKeyFrame, int propID, string propertyName, DCJIINBALOC type, UGCVarValueDataV2 data, bool refreshPreview = true) { }

	// RVA: 0x588B7C4 Offset: 0x588B7C4 VA: 0x588B7C4
	public void .ctor() { }
}
