// Dll : Unity.Timeline.dll
// Namespace: UnityEngine.Timeline
public abstract class Marker : ScriptableObject, IMarker // TypeDefIndex: 43638
{

	// Fields
	[SerializeField]
	[TimeField]
	[Tooltip(minLines = , t = , )]
	private double m_Time; // 0x18
	[CompilerGenerated]
	private TrackAsset <parent>k__BackingField; // 0x20

	// Properties
	public TrackAsset parent { get; set; }
	public double time { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x8CF9BA8 Offset: 0x8CF9BA8 VA: 0x8CF9BA8 Slot: 6
	public TrackAsset get_parent() { }

	[CompilerGenerated]
	// RVA: 0x8CF9BB0 Offset: 0x8CF9BB0 VA: 0x8CF9BB0
	private void set_parent(TrackAsset value) { }

	// RVA: 0x8CF9BB8 Offset: 0x8CF9BB8 VA: 0x8CF9BB8 Slot: 4
	public double get_time() { }

	// RVA: 0x8CF9BC0 Offset: 0x8CF9BC0 VA: 0x8CF9BC0 Slot: 5
	public void set_time(double value) { }

	// RVA: 0x8CF9C3C Offset: 0x8CF9C3C VA: 0x8CF9C3C Slot: 7
	private void UnityEngine.Timeline.IMarker.Initialize(TrackAsset parentTrack) { }

	// RVA: 0x8CF9DE8 Offset: 0x8CF9DE8 VA: 0x8CF9DE8 Slot: 8
	public virtual void OnInitialize(TrackAsset aPent) { }

	// RVA: 0x8CF9DEC Offset: 0x8CF9DEC VA: 0x8CF9DEC
	protected void .ctor() { }
}
