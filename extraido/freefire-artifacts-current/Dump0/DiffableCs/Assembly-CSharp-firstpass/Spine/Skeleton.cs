// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine
public class Skeleton // TypeDefIndex: 41911
{

	// Fields
	internal SkeletonData data; // 0x10
	internal ExposedList<Bone> bones; // 0x18
	internal ExposedList<Slot> slots; // 0x20
	internal ExposedList<Slot> drawOrder; // 0x28
	internal ExposedList<IkConstraint> ikConstraints; // 0x30
	internal ExposedList<TransformConstraint> transformConstraints; // 0x38
	internal ExposedList<PathConstraint> pathConstraints; // 0x40
	internal ExposedList<IUpdatable> updateCache; // 0x48
	internal ExposedList<Bone> updateCacheReset; // 0x50
	internal Skin skin; // 0x58
	internal float r; // 0x60
	internal float g; // 0x64
	internal float b; // 0x68
	internal float a; // 0x6C
	internal float a_0; // 0x70
	internal float a_1; // 0x74
	internal float time; // 0x78
	private float scaleX; // 0x7C
	private float scaleY; // 0x80
	internal float x; // 0x84
	internal float y; // 0x88

	// Properties
	public SkeletonData Data { get; }
	public ExposedList<Bone> Bones { get; }
	public ExposedList<IUpdatable> UpdateCacheList { get; }
	public ExposedList<Slot> Slots { get; }
	public ExposedList<Slot> DrawOrder { get; }
	public ExposedList<IkConstraint> IkConstraints { get; }
	public ExposedList<PathConstraint> PathConstraints { get; }
	public ExposedList<TransformConstraint> TransformConstraints { get; }
	public Skin Skin { get; set; }
	public float R { get; set; }
	public float G { get; set; }
	public float B { get; set; }
	public float A { get; }
	public float A0 { get; set; }
	public float A1 { get; set; }
	public float Time { get; set; }
	public float X { get; set; }
	public float Y { get; set; }
	public float ScaleX { get; set; }
	public float ScaleY { get; set; }
	[Obsolete("Use ScaleX instead. FlipX is when ScaleX is negative.")]
	public bool FlipX { get; set; }
	[Obsolete("Use ScaleY instead. FlipY is when ScaleY is negative.")]
	public bool FlipY { get; set; }
	public Bone RootBone { get; }

	// Methods

	// RVA: 0x141DD78 Offset: 0x141DD78 VA: 0x141DD78
	public SkeletonData get_Data() { }

	// RVA: 0x141DD80 Offset: 0x141DD80 VA: 0x141DD80
	public ExposedList<Bone> get_Bones() { }

	// RVA: 0x141DD88 Offset: 0x141DD88 VA: 0x141DD88
	public ExposedList<IUpdatable> get_UpdateCacheList() { }

	// RVA: 0x141DD90 Offset: 0x141DD90 VA: 0x141DD90
	public ExposedList<Slot> get_Slots() { }

	// RVA: 0x141DD98 Offset: 0x141DD98 VA: 0x141DD98
	public ExposedList<Slot> get_DrawOrder() { }

	// RVA: 0x141DDA0 Offset: 0x141DDA0 VA: 0x141DDA0
	public ExposedList<IkConstraint> get_IkConstraints() { }

	// RVA: 0x141DDA8 Offset: 0x141DDA8 VA: 0x141DDA8
	public ExposedList<PathConstraint> get_PathConstraints() { }

	// RVA: 0x141DDB0 Offset: 0x141DDB0 VA: 0x141DDB0
	public ExposedList<TransformConstraint> get_TransformConstraints() { }

	// RVA: 0x141DDB8 Offset: 0x141DDB8 VA: 0x141DDB8
	public Skin get_Skin() { }

	// RVA: 0x141DDC0 Offset: 0x141DDC0 VA: 0x141DDC0
	public void set_Skin(Skin value) { }

	// RVA: 0x141DED8 Offset: 0x141DED8 VA: 0x141DED8
	public float get_R() { }

	// RVA: 0x141DEE0 Offset: 0x141DEE0 VA: 0x141DEE0
	public void set_R(float value) { }

	// RVA: 0x141DEE8 Offset: 0x141DEE8 VA: 0x141DEE8
	public float get_G() { }

	// RVA: 0x141DEF0 Offset: 0x141DEF0 VA: 0x141DEF0
	public void set_G(float value) { }

	// RVA: 0x141DEF8 Offset: 0x141DEF8 VA: 0x141DEF8
	public float get_B() { }

	// RVA: 0x141DF00 Offset: 0x141DF00 VA: 0x141DF00
	public void set_B(float value) { }

	// RVA: 0x141DF08 Offset: 0x141DF08 VA: 0x141DF08
	public float get_A() { }

	// RVA: 0x141DF10 Offset: 0x141DF10 VA: 0x141DF10
	public float get_A0() { }

	// RVA: 0x141DF18 Offset: 0x141DF18 VA: 0x141DF18
	public void set_A0(float value) { }

	// RVA: 0x141DF28 Offset: 0x141DF28 VA: 0x141DF28
	public float get_A1() { }

	// RVA: 0x141DF30 Offset: 0x141DF30 VA: 0x141DF30
	public void set_A1(float value) { }

	// RVA: 0x141DF44 Offset: 0x141DF44 VA: 0x141DF44
	public float get_Time() { }

	// RVA: 0x141DF4C Offset: 0x141DF4C VA: 0x141DF4C
	public void set_Time(float value) { }

	// RVA: 0x141DF54 Offset: 0x141DF54 VA: 0x141DF54
	public float get_X() { }

	// RVA: 0x141DF5C Offset: 0x141DF5C VA: 0x141DF5C
	public void set_X(float value) { }

	// RVA: 0x141DF64 Offset: 0x141DF64 VA: 0x141DF64
	public float get_Y() { }

	// RVA: 0x141DF6C Offset: 0x141DF6C VA: 0x141DF6C
	public void set_Y(float value) { }

	// RVA: 0x141DF74 Offset: 0x141DF74 VA: 0x141DF74
	public float get_ScaleX() { }

	// RVA: 0x141DF7C Offset: 0x141DF7C VA: 0x141DF7C
	public void set_ScaleX(float value) { }

	// RVA: 0x1418BEC Offset: 0x1418BEC VA: 0x1418BEC
	public float get_ScaleY() { }

	// RVA: 0x141DF84 Offset: 0x141DF84 VA: 0x141DF84
	public void set_ScaleY(float value) { }

	// RVA: 0x141DF8C Offset: 0x141DF8C VA: 0x141DF8C
	public bool get_FlipX() { }

	// RVA: 0x141DF9C Offset: 0x141DF9C VA: 0x141DF9C
	public void set_FlipX(bool value) { }

	// RVA: 0x141DFC4 Offset: 0x141DFC4 VA: 0x141DFC4
	public bool get_FlipY() { }

	// RVA: 0x141DFD4 Offset: 0x141DFD4 VA: 0x141DFD4
	public void set_FlipY(bool value) { }

	// RVA: 0x141DFFC Offset: 0x141DFFC VA: 0x141DFFC
	public Bone get_RootBone() { }

	// RVA: 0x141E044 Offset: 0x141E044 VA: 0x141E044
	public void .ctor(SkeletonData data) { }

	// RVA: 0x141ED3C Offset: 0x141ED3C VA: 0x141ED3C
	public void UpdateCache() { }

	// RVA: 0x141F214 Offset: 0x141F214 VA: 0x141F214
	private void SortIkConstraint(IkConstraint constraint) { }

	// RVA: 0x141F67C Offset: 0x141F67C VA: 0x141F67C
	private void SortPathConstraint(PathConstraint constraint) { }

	// RVA: 0x141F400 Offset: 0x141F400 VA: 0x141F400
	private void SortTransformConstraint(TransformConstraint constraint) { }

	// RVA: 0x141FA1C Offset: 0x141FA1C VA: 0x141FA1C
	private void SortPathConstraintAttachment(Skin skin, int slotIndex, Bone slotBone) { }

	// RVA: 0x141FD04 Offset: 0x141FD04 VA: 0x141FD04
	private void SortPathConstraintAttachment(Attachment attachment, Bone slotBone) { }

	// RVA: 0x141F8E8 Offset: 0x141F8E8 VA: 0x141F8E8
	private void SortBone(Bone bone) { }

	// RVA: 0x141F980 Offset: 0x141F980 VA: 0x141F980
	private static void SortReset(ExposedList<Bone> bones) { }

	// RVA: 0x141F08C Offset: 0x141F08C VA: 0x141F08C
	public void UpdateWorldTransform() { }

	// RVA: 0x141FEA0 Offset: 0x141FEA0 VA: 0x141FEA0
	public void SetToSetupPose() { }

	// RVA: 0x141FEC4 Offset: 0x141FEC4 VA: 0x141FEC4
	public void SetBonesToSetupPose() { }

	// RVA: 0x142003C Offset: 0x142003C VA: 0x142003C
	public void SetSlotsToSetupPose() { }

	// RVA: 0x1419A44 Offset: 0x1419A44 VA: 0x1419A44
	public Bone FindBone(string boneName) { }

	// RVA: 0x1420150 Offset: 0x1420150 VA: 0x1420150
	public int FindBoneIndex(string boneName) { }

	// RVA: 0x141B3B4 Offset: 0x141B3B4 VA: 0x141B3B4
	public Slot FindSlot(string slotName) { }

	// RVA: 0x142024C Offset: 0x142024C VA: 0x142024C
	public int FindSlotIndex(string slotName) { }

	// RVA: 0x142034C Offset: 0x142034C VA: 0x142034C
	public void SetSkin(string skinName) { }

	// RVA: 0x141DDC4 Offset: 0x141DDC4 VA: 0x141DDC4
	public void SetSkin(Skin newSkin) { }

	// RVA: 0x14203F4 Offset: 0x14203F4 VA: 0x14203F4
	public Attachment GetAttachment(string slotName, string attachmentName) { }

	// RVA: 0x1420434 Offset: 0x1420434 VA: 0x1420434
	public Attachment GetAttachment(int slotIndex, string attachmentName) { }

	// RVA: 0x142050C Offset: 0x142050C VA: 0x142050C
	public void Update(float delta) { }
}
