// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCTimelineEditorKeyClip : UGCTimelineEditorKeyBase // TypeDefIndex: 33118
{

	// Fields
	public const string ARGUMENT_NAME_CLIPNAME = "ClipName";
	public const string ARGUMENT_NAME_CLIPMINDURATION = "ClipMinDuration";
	public const string ARGUMENT_NAME_CLIPLOOPTYPE = "ClipLoopType";
	public const string ARGUMENT_ORIGINAL_DURATION = "OriginalDuration";

	// Properties
	public OOAEJJAGBLC MapValue { get; }
	public virtual string ClipName { get; set; }
	public float OriginalDuration { get; set; }
	public virtual float ClipMinDuration { get; set; }
	public UGCTimelineEditorDefine.ClipLoopType ClipLoopType { get; }

	// Methods

	// RVA: 0x587FE28 Offset: 0x587FE28 VA: 0x587FE28
	public OOAEJJAGBLC get_MapValue() { }

	// RVA: 0x5881290 Offset: 0x5881290 VA: 0x5881290 Slot: 17
	public virtual string get_ClipName() { }

	// RVA: 0x58813DC Offset: 0x58813DC VA: 0x58813DC Slot: 18
	public virtual void set_ClipName(string value) { }

	// RVA: 0x5880B04 Offset: 0x5880B04 VA: 0x5880B04
	public float get_OriginalDuration() { }

	// RVA: 0x5880370 Offset: 0x5880370 VA: 0x5880370
	public void set_OriginalDuration(float value) { }

	// RVA: 0x5882BE8 Offset: 0x5882BE8 VA: 0x5882BE8 Slot: 19
	public virtual float get_ClipMinDuration() { }

	// RVA: 0x5882D14 Offset: 0x5882D14 VA: 0x5882D14 Slot: 20
	public virtual void set_ClipMinDuration(float value) { }

	// RVA: 0x5882E54 Offset: 0x5882E54 VA: 0x5882E54
	public UGCTimelineEditorDefine.ClipLoopType get_ClipLoopType() { }

	// RVA: 0x5882F7C Offset: 0x5882F7C VA: 0x5882F7C
	public bool CheckOverlap() { }

	// RVA: 0x58810B0 Offset: 0x58810B0 VA: 0x58810B0 Slot: 16
	public override long CheckValidateKeyFrame() { }

	// RVA: 0x5883394 Offset: 0x5883394 VA: 0x5883394
	public void .ctor() { }

	// RVA: 0x588339C Offset: 0x588339C VA: 0x588339C
	public long <>iFixBaseProxy_CheckValidateKeyFrame() { }
}
