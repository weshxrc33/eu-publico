// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCTimelinePreviewTrackBase : IUGCTimelinePreviewTrack // TypeDefIndex: 33159
{

	// Fields
	protected UGCTimelinePreviewMgr m_PreviewMgr; // 0x10
	protected IUGCTimelineTrack m_Track; // 0x18

	// Methods

	// RVA: 0x58A2660 Offset: 0x58A2660 VA: 0x58A2660 Slot: 8
	public virtual void Init(UGCTimelinePreviewMgr previewMgr, IUGCTimelineTrack track) { }

	// RVA: 0x58A26F4 Offset: 0x58A26F4 VA: 0x58A26F4 Slot: 9
	public virtual IUGCTimelineTrack GetTrack() { }

	// RVA: 0x58A2754 Offset: 0x58A2754 VA: 0x58A2754 Slot: 10
	public virtual bool TryRestoreTrackControlValue(float lastPlayProgress) { }

	// RVA: 0x58A2D70 Offset: 0x58A2D70 VA: 0x58A2D70 Slot: 11
	public virtual void Destroy() { }

	// RVA: 0x58A2DE8 Offset: 0x58A2DE8 VA: 0x58A2DE8
	public void .ctor() { }
}
