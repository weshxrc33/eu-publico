// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine.Unity
[DisallowMultipleComponent]
[HelpURL("")]
[ExecuteAlways]
[RequireComponent]
public class SkeletonRenderer : MonoBehaviour, ISkeletonComponent, IHasSkeletonDataAsset // TypeDefIndex: 41968
{

	// Fields
	public SkeletonDataAsset skeletonDataAsset; // 0x20
	[SpineSkin("", "", true, false, true)]
	public string initialSkinName; // 0x28
	public bool initialFlipX; // 0x30
	public bool initialFlipY; // 0x31
	protected UpdateMode updateMode; // 0x34
	public UpdateMode updateWhenInvisible; // 0x38
	[SpineSlot("", "", false, true, false)]
	[FormerlySerializedAs("submeshSeparators")]
	[SerializeField]
	protected string[] separatorSlotNames; // 0x40
	public readonly List<Slot> separatorSlots; // 0x48
	[Range(-0.1, 0)]
	public float zSpacing; // 0x50
	public bool useClipping; // 0x54
	public bool immutableTriangles; // 0x55
	public bool pmaVertexColors; // 0x56
	public bool clearStateOnDisable; // 0x57
	public bool tintBlack; // 0x58
	public bool singleSubmesh; // 0x59
	public bool fixDrawOrder; // 0x5A
	[FormerlySerializedAs("calculateNormals")]
	public bool addNormals; // 0x5B
	public bool calculateTangents; // 0x5C
	public SpriteMaskInteraction maskInteraction; // 0x60
	public SkeletonRenderer.SpriteMaskInteractionMaterials maskMaterials; // 0x68
	public static readonly int STENCIL_COMP_PARAM_ID; // 0x0
	public const CompareFunction STENCIL_COMP_MASKINTERACTION_NONE = 8;
	public const CompareFunction STENCIL_COMP_MASKINTERACTION_VISIBLE_INSIDE = 4;
	public const CompareFunction STENCIL_COMP_MASKINTERACTION_VISIBLE_OUTSIDE = 5;
	public bool disableRenderingOnOverride; // 0x70
	[CompilerGenerated]
	private SkeletonRenderer.InstructionDelegate generateMeshOverride; // 0x78
	[CompilerGenerated]
	private MeshGeneratorDelegate OnPostProcessVertices; // 0x80
	private readonly Dictionary<Material, Material> customMaterialOverride; // 0x88
	private readonly Dictionary<Slot, Material> customSlotMaterials; // 0x90
	private readonly SkeletonRendererInstruction currentInstructions; // 0x98
	private readonly MeshGenerator meshGenerator; // 0xA0
	private readonly MeshRendererBuffers rendererBuffers; // 0xA8
	private MeshRenderer meshRenderer; // 0xB0
	private MeshFilter meshFilter; // 0xB8
	public bool valid; // 0xC0
	public Skeleton skeleton; // 0xC8
	[CompilerGenerated]
	private SkeletonRenderer.SkeletonRendererDelegate OnRebuild; // 0xD0
	[CompilerGenerated]
	private SkeletonRenderer.SkeletonRendererDelegate OnMeshAndMaterialsUpdated; // 0xD8
	private MaterialPropertyBlock reusedPropertyBlock; // 0xE0
	public static readonly int SUBMESH_DUMMY_PARAM_ID; // 0x4

	// Properties
	public UpdateMode UpdateMode { get; set; }
	public Dictionary<Material, Material> CustomMaterialOverride { get; }
	public Dictionary<Slot, Material> CustomSlotMaterials { get; }
	public Skeleton Skeleton { get; }
	public SkeletonDataAsset SkeletonDataAsset { get; }

	// Methods

	// RVA: 0x144AB28 Offset: 0x144AB28 VA: 0x144AB28
	public UpdateMode get_UpdateMode() { }

	// RVA: 0x144AB30 Offset: 0x144AB30 VA: 0x144AB30
	public void set_UpdateMode(UpdateMode value) { }

	[CompilerGenerated]
	// RVA: 0x144AB38 Offset: 0x144AB38 VA: 0x144AB38
	private void add_generateMeshOverride(SkeletonRenderer.InstructionDelegate value) { }

	[CompilerGenerated]
	// RVA: 0x144ABDC Offset: 0x144ABDC VA: 0x144ABDC
	private void remove_generateMeshOverride(SkeletonRenderer.InstructionDelegate value) { }

	// RVA: 0x144AC80 Offset: 0x144AC80 VA: 0x144AC80
	public void add_GenerateMeshOverride(SkeletonRenderer.InstructionDelegate value) { }

	// RVA: 0x144ADE8 Offset: 0x144ADE8 VA: 0x144ADE8
	public void remove_GenerateMeshOverride(SkeletonRenderer.InstructionDelegate value) { }

	[CompilerGenerated]
	// RVA: 0x144AF50 Offset: 0x144AF50 VA: 0x144AF50
	public void add_OnPostProcessVertices(MeshGeneratorDelegate value) { }

	[CompilerGenerated]
	// RVA: 0x144AFF4 Offset: 0x144AFF4 VA: 0x144AFF4
	public void remove_OnPostProcessVertices(MeshGeneratorDelegate value) { }

	// RVA: 0x144B098 Offset: 0x144B098 VA: 0x144B098
	public Dictionary<Material, Material> get_CustomMaterialOverride() { }

	// RVA: 0x144B0A0 Offset: 0x144B0A0 VA: 0x144B0A0
	public Dictionary<Slot, Material> get_CustomSlotMaterials() { }

	// RVA: 0x1442100 Offset: 0x1442100 VA: 0x1442100 Slot: 5
	public Skeleton get_Skeleton() { }

	[CompilerGenerated]
	// RVA: 0x143FC00 Offset: 0x143FC00 VA: 0x143FC00
	public void add_OnRebuild(SkeletonRenderer.SkeletonRendererDelegate value) { }

	[CompilerGenerated]
	// RVA: 0x143FB5C Offset: 0x143FB5C VA: 0x143FB5C
	public void remove_OnRebuild(SkeletonRenderer.SkeletonRendererDelegate value) { }

	[CompilerGenerated]
	// RVA: 0x144B0A8 Offset: 0x144B0A8 VA: 0x144B0A8
	public void add_OnMeshAndMaterialsUpdated(SkeletonRenderer.SkeletonRendererDelegate value) { }

	[CompilerGenerated]
	// RVA: 0x144B14C Offset: 0x144B14C VA: 0x144B14C
	public void remove_OnMeshAndMaterialsUpdated(SkeletonRenderer.SkeletonRendererDelegate value) { }

	// RVA: 0x144B1F0 Offset: 0x144B1F0 VA: 0x144B1F0 Slot: 6
	public SkeletonDataAsset get_SkeletonDataAsset() { }

	// RVA: -1 Offset: -1
	public static T AddSpineComponent<T>(GameObject gameObject, SkeletonDataAsset skeletonDataAsset, bool quiet = false) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79AB36C Offset: 0x79AB36C VA: 0x79AB36C
	|-SkeletonRenderer.AddSpineComponent<object>
	*/

	// RVA: 0x144B1F8 Offset: 0x144B1F8 VA: 0x144B1F8 Slot: 7
	public virtual void Awake() { }

	// RVA: 0x144B23C Offset: 0x144B23C VA: 0x144B23C
	private void OnDisable() { }

	// RVA: 0x144B28C Offset: 0x144B28C VA: 0x144B28C
	private void OnDestroy() { }

	// RVA: 0x1445794 Offset: 0x1445794 VA: 0x1445794 Slot: 8
	public virtual void ClearState() { }

	// RVA: 0x14459B0 Offset: 0x14459B0 VA: 0x14459B0 Slot: 9
	public virtual void Initialize(bool overwrite, bool quiet = false) { }

	// RVA: 0x1446210 Offset: 0x1446210 VA: 0x1446210 Slot: 10
	public virtual void LateUpdate() { }

	// RVA: 0x144B8BC Offset: 0x144B8BC VA: 0x144B8BC
	public void ReapplySeparatorSlotNames() { }

	// RVA: 0x144B3C8 Offset: 0x144B3C8 VA: 0x144B3C8
	private void AssignSpriteMaskMaterials() { }

	// RVA: 0x144BA30 Offset: 0x144BA30 VA: 0x144BA30
	private bool InitSpriteMaskMaterialsInsideMask() { }

	// RVA: 0x144BA5C Offset: 0x144BA5C VA: 0x144BA5C
	private bool InitSpriteMaskMaterialsOutsideMask() { }

	// RVA: 0x144BA88 Offset: 0x144BA88 VA: 0x144BA88
	private bool InitSpriteMaskMaterialsForMaskType(CompareFunction maskFunction, ref Material[] materialsToFill) { }

	// RVA: 0x144B684 Offset: 0x144B684 VA: 0x144B684
	private void SetMaterialSettingsToFixDrawOrder() { }

	// RVA: 0x1446A14 Offset: 0x1446A14 VA: 0x1446A14
	public void .ctor() { }

	// RVA: 0x144BC0C Offset: 0x144BC0C VA: 0x144BC0C
	private static void .cctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[Serializable]
public class SpriteMaskInteractionMaterials // TypeDefIndex: 41965
{

	// Fields
	public Material[] materialsMaskDisabled; // 0x10
	public Material[] materialsInsideMask; // 0x18
	public Material[] materialsOutsideMask; // 0x20

	// Properties
	public bool AnyMaterialCreated { get; }

	// Methods

	// RVA: 0x144B2C0 Offset: 0x144B2C0 VA: 0x144B2C0
	public bool get_AnyMaterialCreated() { }

	// RVA: 0x144B320 Offset: 0x144B320 VA: 0x144B320
	public void .ctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public sealed class InstructionDelegate : MulticastDelegate // TypeDefIndex: 41966
{

	// Methods

	// RVA: 0x144BF24 Offset: 0x144BF24 VA: 0x144BF24
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x144C048 Offset: 0x144C048 VA: 0x144C048 Slot: 13
	public virtual void Invoke(SkeletonRendererInstruction instruction);

	// RVA: 0x144C05C Offset: 0x144C05C VA: 0x144C05C Slot: 14
	public virtual IAsyncResult BeginInvoke(SkeletonRendererInstruction instruction, AsyncCallback callback, object object);

	// RVA: 0x144C0AC Offset: 0x144C0AC VA: 0x144C0AC Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public sealed class SkeletonRendererDelegate : MulticastDelegate // TypeDefIndex: 41967
{

	// Methods

	// RVA: 0x143FA38 Offset: 0x143FA38 VA: 0x143FA38
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x144C330 Offset: 0x144C330 VA: 0x144C330 Slot: 13
	public virtual void Invoke(SkeletonRenderer skeletonRenderer);

	// RVA: 0x144C344 Offset: 0x144C344 VA: 0x144C344 Slot: 14
	public virtual IAsyncResult BeginInvoke(SkeletonRenderer skeletonRenderer, AsyncCallback callback, object object);

	// RVA: 0x144C394 Offset: 0x144C394 VA: 0x144C394 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
