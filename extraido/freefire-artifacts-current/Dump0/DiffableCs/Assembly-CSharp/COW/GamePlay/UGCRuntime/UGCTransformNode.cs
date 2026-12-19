// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class UGCTransformNode // TypeDefIndex: 38555
{

	// Fields
	private UGCTransformModule m_Manager; // 0x10
	[CompilerGenerated]
	private string <EntityID>k__BackingField; // 0x18
	private Transform m_CachedTransform; // 0x20
	[CompilerGenerated]
	private UGCTransformNode <Parent>k__BackingField; // 0x28
	[CompilerGenerated]
	private List<UGCTransformNode> <Children>k__BackingField; // 0x30
	[CompilerGenerated]
	private Vector3 <WorldPos>k__BackingField; // 0x38
	[CompilerGenerated]
	private Vector3 <LocalPos>k__BackingField; // 0x44
	[CompilerGenerated]
	private Quaternion <WorldRot>k__BackingField; // 0x50
	[CompilerGenerated]
	private Quaternion <LocalRot>k__BackingField; // 0x60
	[CompilerGenerated]
	private Vector3 <LocalScale>k__BackingField; // 0x70
	[CompilerGenerated]
	private Vector3 <WorldScale>k__BackingField; // 0x7C
	private List<int> m_DirtyList; // 0x88
	private static Vector3 V3Null; // 0x0
	private static Quaternion QuatNull; // 0xC
	private bool m_KeepWorldPos; // 0x90
	[CompilerGenerated]
	private uint <LastPacketID>k__BackingField; // 0x94
	public SmoothingMethod SmoothingMethodType; // 0x98
	private float m_AccumulatedErrorSeconds; // 0x9C
	[CompilerGenerated]
	private bool <AtRest>k__BackingField; // 0xA0
	[CompilerGenerated]
	private bool <NeedSmooth>k__BackingField; // 0xA1
	[CompilerGenerated]
	private bool <IncludePos>k__BackingField; // 0xA2
	[CompilerGenerated]
	private bool <IncludeRot>k__BackingField; // 0xA3
	[CompilerGenerated]
	private bool <IncludeScale>k__BackingField; // 0xA4
	[CompilerGenerated]
	private bool <IsInterpolatingPos>k__BackingField; // 0xA5
	[CompilerGenerated]
	private bool <IsInterpolatingRot>k__BackingField; // 0xA6
	[CompilerGenerated]
	private bool <IsInterpolatingScale>k__BackingField; // 0xA7
	[CompilerGenerated]
	private Vector3 <LinearVelocity>k__BackingField; // 0xA8
	[CompilerGenerated]
	private Vector3 <AngularVelocity>k__BackingField; // 0xB4
	private Vector3 m_VisualPos; // 0xC0
	private Quaternion m_VisualRot; // 0xCC
	private Vector3 m_VisualScale; // 0xDC
	public float EPSILON_POS; // 0xE8
	public float EPSILON_POS_SQUARE; // 0xEC
	public float EPSILON_ROT; // 0xF0
	public float EPSILON_SCALE; // 0xF4
	public float EPSILON_VEL_SQUARE; // 0xF8
	public float EPSILON_AVEL_SQUARE; // 0xFC
	public float MAX_ACCUMULATED_ERROR_SECONDS; // 0x100
	public float MIN_ACCUMULATED_ERROR; // 0x104
	public float MAX_POS_ERROR_TO_HARDSNAP; // 0x108
	public float EXTRAPOLATION_POS_RATIO; // 0x10C
	public float EXTRAPOLATION_ROT_RATIO; // 0x110
	public float PREDICT_BLEND_RATIO; // 0x114
	public float FINAL_BLEND_RATIO; // 0x118

	// Properties
	public string EntityID { get; set; }
	public Transform CachedTransform { get; }
	public UGCTransformNode Parent { get; set; }
	public List<UGCTransformNode> Children { get; set; }
	private Vector3 WorldPos { get; set; }
	private Vector3 LocalPos { get; set; }
	private Quaternion WorldRot { get; set; }
	private Quaternion LocalRot { get; set; }
	private Vector3 LocalScale { get; set; }
	private Vector3 WorldScale { get; set; }
	public uint LastPacketID { get; set; }
	public bool AtRest { get; set; }
	public bool NeedSmooth { get; set; }
	public bool IncludePos { get; set; }
	public bool IncludeRot { get; set; }
	public bool IncludeScale { get; set; }
	public bool IsInterpolatingPos { get; set; }
	public bool IsInterpolatingRot { get; set; }
	public bool IsInterpolatingScale { get; set; }
	public Vector3 LinearVelocity { get; set; }
	public Vector3 AngularVelocity { get; set; }
	public Vector3 LogicPos { get; set; }
	public Quaternion LogicRot { get; set; }
	public Vector3 LogicScale { get; set; }
	public Vector3 VisualPos { get; set; }
	public Quaternion VisualRot { get; set; }
	public Vector3 VisualScale { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x707A4C8 Offset: 0x707A4C8 VA: 0x707A4C8
	public string get_EntityID() { }

	[CompilerGenerated]
	// RVA: 0x707A4D0 Offset: 0x707A4D0 VA: 0x707A4D0
	private void set_EntityID(string value) { }

	// RVA: 0x707A4D8 Offset: 0x707A4D8 VA: 0x707A4D8
	public Transform get_CachedTransform() { }

	[CompilerGenerated]
	// RVA: 0x707A530 Offset: 0x707A530 VA: 0x707A530
	public UGCTransformNode get_Parent() { }

	[CompilerGenerated]
	// RVA: 0x707A538 Offset: 0x707A538 VA: 0x707A538
	private void set_Parent(UGCTransformNode value) { }

	[CompilerGenerated]
	// RVA: 0x707A540 Offset: 0x707A540 VA: 0x707A540
	public List<UGCTransformNode> get_Children() { }

	[CompilerGenerated]
	// RVA: 0x707A548 Offset: 0x707A548 VA: 0x707A548
	private void set_Children(List<UGCTransformNode> value) { }

	[CompilerGenerated]
	// RVA: 0x707A550 Offset: 0x707A550 VA: 0x707A550
	private Vector3 get_WorldPos() { }

	[CompilerGenerated]
	// RVA: 0x707A55C Offset: 0x707A55C VA: 0x707A55C
	private void set_WorldPos(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x707A568 Offset: 0x707A568 VA: 0x707A568
	private Vector3 get_LocalPos() { }

	[CompilerGenerated]
	// RVA: 0x707A574 Offset: 0x707A574 VA: 0x707A574
	private void set_LocalPos(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x707A580 Offset: 0x707A580 VA: 0x707A580
	private Quaternion get_WorldRot() { }

	[CompilerGenerated]
	// RVA: 0x707A58C Offset: 0x707A58C VA: 0x707A58C
	private void set_WorldRot(Quaternion value) { }

	[CompilerGenerated]
	// RVA: 0x707A598 Offset: 0x707A598 VA: 0x707A598
	private Quaternion get_LocalRot() { }

	[CompilerGenerated]
	// RVA: 0x707A5A4 Offset: 0x707A5A4 VA: 0x707A5A4
	private void set_LocalRot(Quaternion value) { }

	[CompilerGenerated]
	// RVA: 0x707A5B0 Offset: 0x707A5B0 VA: 0x707A5B0
	private Vector3 get_LocalScale() { }

	[CompilerGenerated]
	// RVA: 0x707A5BC Offset: 0x707A5BC VA: 0x707A5BC
	private void set_LocalScale(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x707A5C8 Offset: 0x707A5C8 VA: 0x707A5C8
	private Vector3 get_WorldScale() { }

	[CompilerGenerated]
	// RVA: 0x707A5D4 Offset: 0x707A5D4 VA: 0x707A5D4
	private void set_WorldScale(Vector3 value) { }

	// RVA: 0x707A5E0 Offset: 0x707A5E0 VA: 0x707A5E0
	public UGCTransformNode Create(string entityID, UGCTransformModule manager) { }

	// RVA: 0x707AECC Offset: 0x707AECC VA: 0x707AECC
	public void ReplaceUnityTransform(Transform tran) { }

	// RVA: 0x707AA54 Offset: 0x707AA54 VA: 0x707AA54
	private void OnGameObjectLoaded(GameObject obj) { }

	// RVA: 0x707B7C0 Offset: 0x707B7C0 VA: 0x707B7C0
	private void OnParentGameObjectLoaded(GameObject obj) { }

	// RVA: 0x707B13C Offset: 0x707B13C VA: 0x707B13C
	private void RefreshTRS() { }

	// RVA: 0x707BA18 Offset: 0x707BA18 VA: 0x707BA18
	private void AddDirty(UGCTransformNode.DirtyProperty p) { }

	// RVA: 0x707BBBC Offset: 0x707BBBC VA: 0x707BBBC
	public Vector3 GetLocalPosition() { }

	// RVA: 0x707BEC0 Offset: 0x707BEC0 VA: 0x707BEC0
	public Quaternion GetLocalRotation() { }

	// RVA: 0x707C048 Offset: 0x707C048 VA: 0x707C048
	public Vector3 GetLocalScale() { }

	// RVA: 0x707C1D0 Offset: 0x707C1D0 VA: 0x707C1D0
	public void SetLocalPosition(Vector3 pos) { }

	// RVA: 0x707C294 Offset: 0x707C294 VA: 0x707C294
	public void SetLocalRotation(Quaternion rot) { }

	// RVA: 0x707C364 Offset: 0x707C364 VA: 0x707C364
	public void SetLocalScale(Vector3 scale) { }

	// RVA: 0x707C448 Offset: 0x707C448 VA: 0x707C448
	private Vector3 ValidateForScale(Vector3 scale) { }

	// RVA: 0x707C6B8 Offset: 0x707C6B8 VA: 0x707C6B8
	public void SetWorldPosition(Vector3 pos) { }

	// RVA: 0x707C7B8 Offset: 0x707C7B8 VA: 0x707C7B8
	public void SetWorldRotation(Quaternion rot) { }

	// RVA: 0x707BD44 Offset: 0x707BD44 VA: 0x707BD44
	private bool IsUnityTransformReady() { }

	// RVA: 0x707C8C4 Offset: 0x707C8C4 VA: 0x707C8C4
	public void SetWorldScale(Vector3 scale) { }

	// RVA: 0x707CC64 Offset: 0x707CC64 VA: 0x707CC64
	public Vector3 GetWorldPosition() { }

	// RVA: 0x707CE30 Offset: 0x707CE30 VA: 0x707CE30
	public Quaternion GetWorldRotation() { }

	// RVA: 0x707CA98 Offset: 0x707CA98 VA: 0x707CA98
	public Vector3 GetWorldScale() { }

	[IDTag(0)]
	// RVA: 0x707B508 Offset: 0x707B508 VA: 0x707B508
	public void SetParent(UGCTransformNode parentNode, bool keepWorldPos, bool refresh) { }

	[IDTag(1)]
	// RVA: 0x707D104 Offset: 0x707D104 VA: 0x707D104
	public bool SetParent(EntityIndex parentIndex, bool keepWorldPos) { }

	// RVA: 0x707D698 Offset: 0x707D698 VA: 0x707D698
	public UGCTransformNode GetParent() { }

	// RVA: 0x707CFFC Offset: 0x707CFFC VA: 0x707CFFC
	private void AddChild(UGCTransformNode node) { }

	// RVA: 0x707D6F0 Offset: 0x707D6F0 VA: 0x707D6F0
	internal void RemoveChild(UGCTransformNode node) { }

	[CompilerGenerated]
	// RVA: 0x707D790 Offset: 0x707D790 VA: 0x707D790
	public uint get_LastPacketID() { }

	[CompilerGenerated]
	// RVA: 0x707D798 Offset: 0x707D798 VA: 0x707D798
	public void set_LastPacketID(uint value) { }

	[CompilerGenerated]
	// RVA: 0x707D7A0 Offset: 0x707D7A0 VA: 0x707D7A0
	public bool get_AtRest() { }

	[CompilerGenerated]
	// RVA: 0x707D7A8 Offset: 0x707D7A8 VA: 0x707D7A8
	private void set_AtRest(bool value) { }

	[CompilerGenerated]
	// RVA: 0x707D7B0 Offset: 0x707D7B0 VA: 0x707D7B0
	public bool get_NeedSmooth() { }

	[CompilerGenerated]
	// RVA: 0x707D7B8 Offset: 0x707D7B8 VA: 0x707D7B8
	private void set_NeedSmooth(bool value) { }

	[CompilerGenerated]
	// RVA: 0x707D7C0 Offset: 0x707D7C0 VA: 0x707D7C0
	public bool get_IncludePos() { }

	[CompilerGenerated]
	// RVA: 0x707D7C8 Offset: 0x707D7C8 VA: 0x707D7C8
	private void set_IncludePos(bool value) { }

	[CompilerGenerated]
	// RVA: 0x707D7D0 Offset: 0x707D7D0 VA: 0x707D7D0
	public bool get_IncludeRot() { }

	[CompilerGenerated]
	// RVA: 0x707D7D8 Offset: 0x707D7D8 VA: 0x707D7D8
	private void set_IncludeRot(bool value) { }

	[CompilerGenerated]
	// RVA: 0x707D7E0 Offset: 0x707D7E0 VA: 0x707D7E0
	public bool get_IncludeScale() { }

	[CompilerGenerated]
	// RVA: 0x707D7E8 Offset: 0x707D7E8 VA: 0x707D7E8
	private void set_IncludeScale(bool value) { }

	[CompilerGenerated]
	// RVA: 0x707D7F0 Offset: 0x707D7F0 VA: 0x707D7F0
	public bool get_IsInterpolatingPos() { }

	[CompilerGenerated]
	// RVA: 0x707D7F8 Offset: 0x707D7F8 VA: 0x707D7F8
	private void set_IsInterpolatingPos(bool value) { }

	[CompilerGenerated]
	// RVA: 0x707D800 Offset: 0x707D800 VA: 0x707D800
	public bool get_IsInterpolatingRot() { }

	[CompilerGenerated]
	// RVA: 0x707D808 Offset: 0x707D808 VA: 0x707D808
	private void set_IsInterpolatingRot(bool value) { }

	[CompilerGenerated]
	// RVA: 0x707D810 Offset: 0x707D810 VA: 0x707D810
	public bool get_IsInterpolatingScale() { }

	[CompilerGenerated]
	// RVA: 0x707D818 Offset: 0x707D818 VA: 0x707D818
	private void set_IsInterpolatingScale(bool value) { }

	[CompilerGenerated]
	// RVA: 0x707D820 Offset: 0x707D820 VA: 0x707D820
	public Vector3 get_LinearVelocity() { }

	[CompilerGenerated]
	// RVA: 0x707D82C Offset: 0x707D82C VA: 0x707D82C
	private void set_LinearVelocity(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x707D838 Offset: 0x707D838 VA: 0x707D838
	public Vector3 get_AngularVelocity() { }

	[CompilerGenerated]
	// RVA: 0x707D844 Offset: 0x707D844 VA: 0x707D844
	private void set_AngularVelocity(Vector3 value) { }

	// RVA: 0x707D850 Offset: 0x707D850 VA: 0x707D850
	public Vector3 get_LogicPos() { }

	// RVA: 0x707D8B4 Offset: 0x707D8B4 VA: 0x707D8B4
	private void set_LogicPos(Vector3 value) { }

	// RVA: 0x707D940 Offset: 0x707D940 VA: 0x707D940
	public Quaternion get_LogicRot() { }

	// RVA: 0x707D9A4 Offset: 0x707D9A4 VA: 0x707D9A4
	private void set_LogicRot(Quaternion value) { }

	// RVA: 0x707DA38 Offset: 0x707DA38 VA: 0x707DA38
	public Vector3 get_LogicScale() { }

	// RVA: 0x707DA9C Offset: 0x707DA9C VA: 0x707DA9C
	private void set_LogicScale(Vector3 value) { }

	// RVA: 0x707DB28 Offset: 0x707DB28 VA: 0x707DB28
	public Vector3 get_VisualPos() { }

	// RVA: 0x707DC3C Offset: 0x707DC3C VA: 0x707DC3C
	public void set_VisualPos(Vector3 value) { }

	// RVA: 0x707DD60 Offset: 0x707DD60 VA: 0x707DD60
	public Quaternion get_VisualRot() { }

	// RVA: 0x707DEC8 Offset: 0x707DEC8 VA: 0x707DEC8
	public void set_VisualRot(Quaternion value) { }

	// RVA: 0x707DFF8 Offset: 0x707DFF8 VA: 0x707DFF8
	public Vector3 get_VisualScale() { }

	// RVA: 0x707E10C Offset: 0x707E10C VA: 0x707E10C
	public void set_VisualScale(Vector3 value) { }

	// RVA: 0x707ADA0 Offset: 0x707ADA0 VA: 0x707ADA0
	private void InitSyncParam() { }

	[IDTag(0)]
	// RVA: 0x707E230 Offset: 0x707E230 VA: 0x707E230
	internal void UnPackSyncData(UGCTransformModule.DeserializedTRSState state) { }

	[Obsolete]
	[IDTag(1)]
	// RVA: 0x707EA28 Offset: 0x707EA28 VA: 0x707EA28
	internal void UnPackSyncData(uint packetID, ECIJBBLKEBG state) { }

	// RVA: 0x707ED24 Offset: 0x707ED24 VA: 0x707ED24
	internal void OnTick(float gameTime, float deltaTime, float lastPingOneWay) { }

	// RVA: 0x707F8C8 Offset: 0x707F8C8 VA: 0x707F8C8
	public void .ctor() { }

	// RVA: 0x707F98C Offset: 0x707F98C VA: 0x707F98C
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum DirtyProperty // TypeDefIndex: 38554
{

	// Fields
	public int value__; // 0x0
	public const UGCTransformNode.DirtyProperty WORLD_POS = 1;
	public const UGCTransformNode.DirtyProperty LOCAL_POS = 2;
	public const UGCTransformNode.DirtyProperty WORLD_ROT = 3;
	public const UGCTransformNode.DirtyProperty LOCAL_ROT = 4;
	public const UGCTransformNode.DirtyProperty LOCAL_SCALE = 5;
}
