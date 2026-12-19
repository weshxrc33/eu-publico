// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
public class SceneEditObjectBase : MonoBehaviour, IEventContext // TypeDefIndex: 37471
{

	// Fields
	private const float GLFHDACAAIE = 1000;
	[SerializeField]
	private string mLogicEntityID; // 0x20
	protected int LKFLEDAANPD; // 0x28
	protected uint APGFEMHPOMB; // 0x2C
	protected Transform KFMALCDPMCB; // 0x30
	[CompilerGenerated]
	private SceneEditObjectBase.NKGAILFEIDI NBEACEHGKLL; // 0x38
	[CompilerGenerated]
	private SceneEditObjectBase.JBGFAIDKGFM GGIDICCFBPB; // 0x40
	[CompilerGenerated]
	private SceneEditObjectBase.LOBHPNPIPHM MCGOBNKLBKD; // 0x48
	[CompilerGenerated]
	private SceneEditObjectBase.OHJABILODOB HLCIHAPHOKI; // 0x50
	private HNJILLNEILK LELBEFIMPEM; // 0x58
	private bool DLDFDIKOFJL; // 0x5C
	protected SceneEditPrefabConfigData GDCOCMFGCPH; // 0x60
	public SceneEditObjectAttrBase AttrBase; // 0x68
	private SceneEditObjectScalableItem LEKGGEHJEGE; // 0x70
	protected GameObject JJEIDDCKKKO; // 0x78
	private AJOPCDLBPMH CMNNEFIALFF; // 0x80
	private List<Collider> BLEEGFEJFOA; // 0x88
	private List<Collider> MANBPJODDOO; // 0x90
	private List<SceneEditObjectBase> JLIBBODAABI; // 0x98
	public bool Selected; // 0xA0
	public bool ShowSelected; // 0xA1
	private JNBCHJKLBKG KKHBLBMLNNN; // 0xA4
	private OCOFKOJEMDP BGGDCEBFAKM; // 0xA8
	public Vector3 m_GroupToSelectedDis; // 0xAC
	public string SceneEditObjectName; // 0xB8
	public SceneEditObjectBase Parent; // 0xC0
	protected List<Renderer> LJFMADKIMPK; // 0xC8
	protected SceneEditObjectSetScale ILFPJFDPEGB; // 0xD0
	private bool POPGNDGCJOE; // 0xD8
	private string GCMLHCBGOLI; // 0xE0
	protected Bounds FCJHOELDJCD; // 0xE8
	private BNOIPMIBMLF CGJLCJNDNOO; // 0x100
	private SceneEditAgent MBAJCJEOCEP; // 0x108
	private BEGMFKCIIBO BIBNAFMLNJM; // 0x110
	protected Dictionary<Renderer, Material[]> AFFOKPLMGBD; // 0x118
	protected Material JNDMFCLGGFJ; // 0x120
	private SceneEditObjectBase.OIFEPAKPKNF JEABELEDBBL; // 0x128
	private Dictionary<Transform, int> COJGFELAKKA; // 0x130
	public bool ShowColliderGizmo; // 0x138
	private static readonly Color BJJFLLIAOLC; // 0x0
	private const float GHIHHLALEKB = 0.02;
	private const int CFAOCLGCNBD = 16;
	private const int AFILIANIHGP = 4096;
	private readonly List<LineRenderer> BFEEANMMPJI; // 0x140
	private readonly List<Vector3> IHBNCBDHIMH; // 0x148
	private GameObject NOJLJBKKIBH; // 0x150
	private Material GDPEAGCIKMC; // 0x158
	[CompilerGenerated]
	private bool <IELPKMHKCDE>k__BackingField; // 0x160
	public float BoundExpands; // 0x164
	public bool IsFromAIAssist; // 0x168
	public bool IsFromSearch; // 0x169
	protected List<Collider> NOMGIFLMDJF; // 0x170
	private Dictionary<GameObject, int> MKAMCIACONK; // 0x178
	private List<int> HDPEBDOJPKI; // 0x180
	private SceneEditObjectBase.CBMCMGKIPCJ CLHLMBOKIKE; // 0x188
	public Vector3 ScaleMin; // 0x18C
	public Vector3 ScaleMax; // 0x198
	public Vector3 ScaleStep; // 0x1A4
	public Vector3 RelativePosToCenter; // 0x1B0
	private Vector3 BMMOKBMOCGN; // 0x1BC
	private Vector3 EGEMGEPACNA; // 0x1C8
	private Plane EOIGPJIOLMO; // 0x1D4
	private float GIDGIOIEHHP; // 0x1E4
	private float DEAMOFLBEHA; // 0x1E8
	protected Material LFCMJKIIGNJ; // 0x1F0
	private SceneEditObjectBase.CAIPOOLEGIN JANCEDOIIHL; // 0x1F8
	private Vector3 GLHALOFNDCD; // 0x200
	private Vector3 HELKEKHEIDB; // 0x20C
	private Quaternion FKKMEILNLDK; // 0x218
	private Vector3 NNOFEEOBCPK; // 0x228
	private Vector3 EAGCNHHKFMP; // 0x234
	private Quaternion IABOGBIEKDG; // 0x240
	private Vector3 DKIENMFHOFB; // 0x250
	private Vector3 LMEKCGHIKFE; // 0x25C
	private Vector3 LAADLPHIGCA; // 0x268
	private Quaternion BOJAIFDLGCL; // 0x274
	private Vector3 FOOKJOLDPLG; // 0x284
	private Vector3 EAPFHPHCNDM; // 0x290
	public int m_TempIndex; // 0x29C
	private bool DLBAIHKHDKE; // 0x2A0
	private bool OCLJBIOEOIP; // 0x2A1
	private bool OGFKNFCMJGB; // 0x2A2
	private static Mesh MCHGEKJAIIG; // 0x10
	private Renderer[] IKKCBENHLNB; // 0x2A8
	private bool GOLPACJHJMF; // 0x2B0
	private bool PMPGOFKHPFP; // 0x2B1
	protected Renderer[] JFNKLGJMNJF; // 0x2B8
	private GameObject AALDLDJNEBP; // 0x2C0
	private MeshRenderer FCANBPFJGPO; // 0x2C8

	// Properties
	protected virtual bool DFPAGIHBELP { get; }
	public bool AJNGIEAPEGD { get; }
	public int HCGOJHNIEFL { get; }
	public uint CDLGKDDBOOC { get; }
	public Transform NCCCJCPDNBB { get; }
	public Vector3 LHLEJEDBFPB { get; set; }
	public Vector3 ACMAEBIFJMO { get; set; }
	public Vector3 HBHMKGCCNAA { get; set; }
	public Vector3 FIABPJAKAGM { get; }
	public Vector3 NGCIHPPCGCB { get; set; }
	public Quaternion BMAMOGIHJAI { get; set; }
	public Quaternion EHKHKLLFLFL { get; set; }
	public Vector3 BLCEOHDHNGG { get; set; }
	public Vector3 GDOEIBJPIAN { get; set; }
	public HNJILLNEILK OLGMMEOKGHC { get; set; }
	public SceneEditPrefabConfigData KDPCIMKNECE { get; }
	public SceneEditObjectScalableItem IMCNFBONKDL { get; }
	public GameObject MKMIJCJBEEB { get; }
	public bool JHEGPPACINE { get; }
	public List<Collider> NLCOMINCDKJ { get; }
	public List<Collider> PKFDLNGBLMJ { get; }
	public List<SceneEditObjectBase> BIIECBACJJE { get; }
	public bool FPDAMIOMBBJ { get; }
	public JNBCHJKLBKG HHGCMEOEJOG { get; }
	public OCOFKOJEMDP OFNGPOLMIBD { get; }
	public int APBCJNABACN { get; }
	public bool KAPHGBFMOAC { get; }
	public string MPHBIGHHMEB { get; set; }
	public string IJOCJFIBJIE { get; set; }
	protected SceneEditAgent CLJIGKPCAPA { get; }
	protected virtual bool JLNIKPBEDMN { get; }
	protected BEGMFKCIIBO GOEOFKOIEKJ { get; }
	public bool PHMODOCEHDG { get; set; }
	public List<Collider> LKNDAPHMFBE { get; }
	public List<int> NBKLBCAHFGL { get; }
	public SceneEditObjectBase.CBMCMGKIPCJ IKCELAONGBD { get; set; }
	public bool JHGNCOOBCFP { get; }
	public SceneEditObjectBase.CAIPOOLEGIN JMLJNMLNGEJ { get; }
	public Vector3 AAAKHDECCKB { get; }
	protected virtual bool ICBKEBCAEKK { get; }

	// Methods

	// RVA: 0x6BF4BEC Offset: 0x6BF4BEC VA: 0x6BF4BEC Slot: 4
	protected virtual bool APHICIKPPBB() { }

	// RVA: 0x6BF4CE4 Offset: 0x6BF4CE4 VA: 0x6BF4CE4 Slot: 5
	protected virtual KBNOLGJMHLN POEAHBHNAOC(out string LKMBJJDIEFM) { }

	// RVA: 0x6BF53BC Offset: 0x6BF53BC VA: 0x6BF53BC
	public bool get_IsPlaced() { }

	// RVA: 0x6BF5490 Offset: 0x6BF5490 VA: 0x6BF5490
	public int get_Index() { }

	// RVA: 0x6BF54E8 Offset: 0x6BF54E8 VA: 0x6BF54E8
	public uint get_ItemID() { }

	// RVA: 0x6BF5540 Offset: 0x6BF5540 VA: 0x6BF5540
	public Transform get_CachedTransform() { }

	[CompilerGenerated]
	// RVA: 0x6BF563C Offset: 0x6BF563C VA: 0x6BF563C
	public void add_MoveDelegate(SceneEditObjectBase.NKGAILFEIDI JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x6BF56E0 Offset: 0x6BF56E0 VA: 0x6BF56E0
	public void remove_MoveDelegate(SceneEditObjectBase.NKGAILFEIDI JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x6BF5784 Offset: 0x6BF5784 VA: 0x6BF5784
	public void add_RotateDelegate(SceneEditObjectBase.JBGFAIDKGFM JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x6BF5828 Offset: 0x6BF5828 VA: 0x6BF5828
	public void remove_RotateDelegate(SceneEditObjectBase.JBGFAIDKGFM JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x6BF58CC Offset: 0x6BF58CC VA: 0x6BF58CC
	public void add_ScaleDelegate(SceneEditObjectBase.LOBHPNPIPHM JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x6BF5970 Offset: 0x6BF5970 VA: 0x6BF5970
	public void remove_ScaleDelegate(SceneEditObjectBase.LOBHPNPIPHM JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x6BF5A14 Offset: 0x6BF5A14 VA: 0x6BF5A14
	public void add_TangentMoveDelegate(SceneEditObjectBase.OHJABILODOB JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x6BF5AB8 Offset: 0x6BF5AB8 VA: 0x6BF5AB8
	public void remove_TangentMoveDelegate(SceneEditObjectBase.OHJABILODOB JMBIHKHIHFF) { }

	// RVA: 0x6BF5B5C Offset: 0x6BF5B5C VA: 0x6BF5B5C
	public Vector3 get_Position() { }

	// RVA: 0x6BF5BC0 Offset: 0x6BF5BC0 VA: 0x6BF5BC0
	public void set_Position(Vector3 JMBIHKHIHFF) { }

	// RVA: 0x6BF5D80 Offset: 0x6BF5D80 VA: 0x6BF5D80
	public Vector3 get_LocalPosition() { }

	// RVA: 0x6BF5DE4 Offset: 0x6BF5DE4 VA: 0x6BF5DE4
	public void set_LocalPosition(Vector3 JMBIHKHIHFF) { }

	// RVA: 0x6BF5FA4 Offset: 0x6BF5FA4 VA: 0x6BF5FA4
	public Vector3 get_TangentPosition() { }

	// RVA: 0x6BF6008 Offset: 0x6BF6008 VA: 0x6BF6008
	public void set_TangentPosition(Vector3 JMBIHKHIHFF) { }

	// RVA: 0x6BF61C8 Offset: 0x6BF61C8 VA: 0x6BF61C8
	public Vector3 get_Scale() { }

	// RVA: 0x6BF622C Offset: 0x6BF622C VA: 0x6BF622C
	public Vector3 get_LocalScale() { }

	// RVA: 0x6BF6290 Offset: 0x6BF6290 VA: 0x6BF6290
	public void set_LocalScale(Vector3 JMBIHKHIHFF) { }

	// RVA: 0x6BF647C Offset: 0x6BF647C VA: 0x6BF647C
	public Quaternion get_Rotation() { }

	// RVA: 0x6BF64E0 Offset: 0x6BF64E0 VA: 0x6BF64E0
	public void set_Rotation(Quaternion JMBIHKHIHFF) { }

	// RVA: 0x6BF66B8 Offset: 0x6BF66B8 VA: 0x6BF66B8
	public Quaternion get_LocalRotation() { }

	// RVA: 0x6BF671C Offset: 0x6BF671C VA: 0x6BF671C
	public void set_LocalRotation(Quaternion JMBIHKHIHFF) { }

	// RVA: 0x6BF68F4 Offset: 0x6BF68F4 VA: 0x6BF68F4
	public Vector3 get_EulerAngles() { }

	// RVA: 0x6BF6958 Offset: 0x6BF6958 VA: 0x6BF6958
	public void set_EulerAngles(Vector3 JMBIHKHIHFF) { }

	// RVA: 0x6BF6B28 Offset: 0x6BF6B28 VA: 0x6BF6B28
	public Vector3 get_LocalEulerAngles() { }

	// RVA: 0x6BF6B8C Offset: 0x6BF6B8C VA: 0x6BF6B8C
	public void set_LocalEulerAngles(Vector3 JMBIHKHIHFF) { }

	// RVA: 0x6BF6D5C Offset: 0x6BF6D5C VA: 0x6BF6D5C
	public void ApplyPositionFromDataStore(Vector3 JMBIHKHIHFF) { }

	// RVA: 0x6BF6E20 Offset: 0x6BF6E20 VA: 0x6BF6E20
	public void ApplyLocalPositionFromDataStore(Vector3 JMBIHKHIHFF) { }

	// RVA: 0x6BF6EDC Offset: 0x6BF6EDC VA: 0x6BF6EDC
	public void ApplyTangentPositionFromDataStore(Vector3 JMBIHKHIHFF) { }

	// RVA: 0x6BF6F8C Offset: 0x6BF6F8C VA: 0x6BF6F8C
	public void ApplyLocalScaleFromDataStore(Vector3 JMBIHKHIHFF) { }

	// RVA: 0x6BF71D4 Offset: 0x6BF71D4 VA: 0x6BF71D4
	public void ApplyRotationFromDataStore(Quaternion JMBIHKHIHFF) { }

	// RVA: 0x6BF72A4 Offset: 0x6BF72A4 VA: 0x6BF72A4
	public void ApplyLocalRotationFromDataStore(Quaternion JMBIHKHIHFF) { }

	// RVA: 0x6BF736C Offset: 0x6BF736C VA: 0x6BF736C
	public void ApplyEulerAnglesFromDataStore(Vector3 JMBIHKHIHFF) { }

	// RVA: 0x6BF7430 Offset: 0x6BF7430 VA: 0x6BF7430
	public void ApplyLocalEulerAnglesFromDataStore(Vector3 JMBIHKHIHFF) { }

	// RVA: 0x6BF5C54 Offset: 0x6BF5C54 VA: 0x6BF5C54
	private void HKMJCNNGLKO(Vector3 JMBIHKHIHFF) { }

	// RVA: 0x6BF609C Offset: 0x6BF609C VA: 0x6BF609C
	private void GLLHPJLEGEG(Vector3 JMBIHKHIHFF) { }

	// RVA: 0x6BF5E78 Offset: 0x6BF5E78 VA: 0x6BF5E78
	private void BJOCDGLFDOA(Vector3 JMBIHKHIHFF) { }

	// RVA: 0x6BF6324 Offset: 0x6BF6324 VA: 0x6BF6324
	private void PDCIDLDLPDD(Vector3 JMBIHKHIHFF) { }

	// RVA: 0x6BF6580 Offset: 0x6BF6580 VA: 0x6BF6580
	private void DFPOLDOCPHL(Quaternion JMBIHKHIHFF) { }

	// RVA: 0x6BF67BC Offset: 0x6BF67BC VA: 0x6BF67BC
	private void NPKBFGAIPGE(Quaternion JMBIHKHIHFF) { }

	// RVA: 0x6BF69F4 Offset: 0x6BF69F4 VA: 0x6BF69F4
	private void ADFHAHACBNE(Vector3 JMBIHKHIHFF) { }

	// RVA: 0x6BF6C28 Offset: 0x6BF6C28 VA: 0x6BF6C28
	private void ABFIGMLCJJH(Vector3 JMBIHKHIHFF) { }

	// RVA: 0x6BF4C8C Offset: 0x6BF4C8C VA: 0x6BF4C8C
	public HNJILLNEILK get_EditState() { }

	// RVA: 0x6BF7784 Offset: 0x6BF7784 VA: 0x6BF7784
	public void set_EditState(HNJILLNEILK JMBIHKHIHFF) { }

	// RVA: 0x6BF77EC Offset: 0x6BF77EC VA: 0x6BF77EC
	public SceneEditPrefabConfigData get_PrefabData() { }

	// RVA: 0x6BF7844 Offset: 0x6BF7844 VA: 0x6BF7844 Slot: 6
	public virtual bool EnableTangent() { }

	// RVA: 0x6BF78A0 Offset: 0x6BF78A0 VA: 0x6BF78A0 Slot: 7
	public virtual bool EnableTag() { }

	// RVA: 0x6BF7900 Offset: 0x6BF7900 VA: 0x6BF7900 Slot: 8
	public virtual bool EnableGraphScript() { }

	// RVA: 0x6BF70B8 Offset: 0x6BF70B8 VA: 0x6BF70B8
	public SceneEditObjectScalableItem get_ScalableItem() { }

	// RVA: 0x6BF7960 Offset: 0x6BF7960 VA: 0x6BF7960 Slot: 9
	public virtual string GetUGCTypeNameForConfig() { }

	// RVA: 0x6BF7A00 Offset: 0x6BF7A00 VA: 0x6BF7A00
	public GameObject get_Model() { }

	// RVA: 0x6BF7A58 Offset: 0x6BF7A58 VA: 0x6BF7A58
	public bool get_IsVisible() { }

	// RVA: 0x6BF7AB8 Offset: 0x6BF7AB8 VA: 0x6BF7AB8
	public void SetVisibility(AJOPCDLBPMH GCDNEOOIDCF, bool PKDCMPPAHPC) { }

	// RVA: 0x6BF7CF0 Offset: 0x6BF7CF0 VA: 0x6BF7CF0
	public bool HasInvisibilityFlag(AJOPCDLBPMH GCDNEOOIDCF) { }

	// RVA: 0x6BF7BDC Offset: 0x6BF7BDC VA: 0x6BF7BDC
	protected void HMCKNOEHPMA() { }

	// RVA: 0x6BF7D60 Offset: 0x6BF7D60 VA: 0x6BF7D60
	public List<Collider> get_Colliders() { }

	// RVA: 0x6BF7DB8 Offset: 0x6BF7DB8 VA: 0x6BF7DB8
	public List<Collider> get_BoundColliders() { }

	// RVA: 0x6BF7E10 Offset: 0x6BF7E10 VA: 0x6BF7E10
	public List<SceneEditObjectBase> get_Children() { }

	// RVA: 0x6BF7E68 Offset: 0x6BF7E68 VA: 0x6BF7E68
	public bool get_HierarchySelected() { }

	// RVA: 0x6BF7F28 Offset: 0x6BF7F28 VA: 0x6BF7F28
	public JNBCHJKLBKG get_CurrentSelectionDisplayState() { }

	// RVA: 0x6BF7F88 Offset: 0x6BF7F88 VA: 0x6BF7F88
	public OCOFKOJEMDP get_CurrentHighlightMode() { }

	// RVA: 0x6BF7FE8 Offset: 0x6BF7FE8 VA: 0x6BF7FE8
	private OCOFKOJEMDP IOLKHEEMFLC() { }

	// RVA: 0x6BF8084 Offset: 0x6BF8084 VA: 0x6BF8084
	public void GetAllChildren(List<SceneEditObjectBase> NMIDIEOBGPJ, bool KCKJFEOCOGD = false) { }

	// RVA: 0x6BF8638 Offset: 0x6BF8638 VA: 0x6BF8638
	public void SetParent(SceneEditObjectBase DMNLKHIKMBH, List<OHNFCPGJHGJ> PFMHMKINOMF, int OBNMLBNFAOE = -1) { }

	// RVA: 0x6BF8B7C Offset: 0x6BF8B7C VA: 0x6BF8B7C
	public bool HasParent() { }

	// RVA: 0x6BF8C38 Offset: 0x6BF8C38 VA: 0x6BF8C38
	public int get_ChildIndex() { }

	// RVA: 0x6BF8DE8 Offset: 0x6BF8DE8 VA: 0x6BF8DE8
	public bool IsOnGround() { }

	// RVA: 0x6BF8E64 Offset: 0x6BF8E64 VA: 0x6BF8E64
	public bool get_Removed() { }

	// RVA: 0x6BF74F4 Offset: 0x6BF74F4 VA: 0x6BF74F4
	public string get_LogicEntityID() { }

	// RVA: 0x6BF8EBC Offset: 0x6BF8EBC VA: 0x6BF8EBC
	public void set_LogicEntityID(string JMBIHKHIHFF) { }

	// RVA: 0x6BF91C4 Offset: 0x6BF91C4 VA: 0x6BF91C4 Slot: 10
	protected virtual void IJNANKBEPMF() { }

	// RVA: 0x6BF9218 Offset: 0x6BF9218 VA: 0x6BF9218 Slot: 11
	public virtual void AfterLogicEntityReady(OJHNAENLBIO CCJHDFFJJEL) { }

	// RVA: 0x6BF4E4C Offset: 0x6BF4E4C VA: 0x6BF4E4C
	public string get_CustomizedName() { }

	// RVA: 0x6BF9274 Offset: 0x6BF9274 VA: 0x6BF9274
	public void set_CustomizedName(string JMBIHKHIHFF) { }

	// RVA: 0x6BF946C Offset: 0x6BF946C VA: 0x6BF946C
	protected SceneEditAgent LGBKDJBKHCK() { }

	// RVA: 0x6BF9574 Offset: 0x6BF9574 VA: 0x6BF9574 Slot: 12
	protected virtual bool POPCHBJPJBA() { }

	// RVA: 0x6BF95C8 Offset: 0x6BF95C8 VA: 0x6BF95C8
	protected BEGMFKCIIBO OHEPNNGAEED() { }

	// RVA: 0x6BF9684 Offset: 0x6BF9684 VA: 0x6BF9684 Slot: 13
	public virtual void InitPrefabData(int KPOPBJOJPNH, SceneEditPrefabConfigData BHALEMFNGJN, Vector3 HCLAKOBAFLI, Vector3 AHOMHGHMMGP, Vector3 MIKKIMGJLHB) { }

	// RVA: 0x6BF9F84 Offset: 0x6BF9F84 VA: 0x6BF9F84 Slot: 14
	protected virtual void NMEKEJNEOPD() { }

	// RVA: 0x6BF9FD8 Offset: 0x6BF9FD8 VA: 0x6BF9FD8
	private void LFGBPPIJBAH() { }

	// RVA: 0x6BFA06C Offset: 0x6BFA06C VA: 0x6BFA06C
	private void OnDestroy() { }

	// RVA: 0x6BFA804 Offset: 0x6BFA804 VA: 0x6BFA804 Slot: 15
	protected virtual void BECMGEBIBLP() { }

	// RVA: 0x6BFA860 Offset: 0x6BFA860 VA: 0x6BFA860
	public void ReInitMeshRenderers() { }

	// RVA: 0x6BFAA74 Offset: 0x6BFAA74 VA: 0x6BFAA74 Slot: 16
	protected virtual void OFNPIPAHGFG() { }

	// RVA: 0x6BFB2AC Offset: 0x6BFB2AC VA: 0x6BFB2AC
	public void SetVisible(bool PKDCMPPAHPC) { }

	// RVA: 0x6BFB3C8 Offset: 0x6BFB3C8 VA: 0x6BFB3C8
	public void RefreshVisualAfterModelChanged() { }

	// RVA: 0x6BFBD94 Offset: 0x6BFBD94 VA: 0x6BFBD94 Slot: 17
	protected virtual void FHOJFONFJDM() { }

	// RVA: 0x6BFC030 Offset: 0x6BFC030 VA: 0x6BFC030 Slot: 18
	protected virtual void NJCEJFMLKNG() { }

	// RVA: 0x6BFA610 Offset: 0x6BFA610 VA: 0x6BFA610
	protected void NABNBMHMGOH(bool NDPNLCLPFOI) { }

	// RVA: 0x6BFB4BC Offset: 0x6BFB4BC VA: 0x6BFB4BC
	protected void FMGMNJOLBED() { }

	// RVA: 0x6BFC438 Offset: 0x6BFC438 VA: 0x6BFC438
	private void BEGLFNOLMOK() { }

	// RVA: 0x6BFC720 Offset: 0x6BFC720 VA: 0x6BFC720
	private void JLDLJMHBJPM() { }

	// RVA: 0x6BFCCC8 Offset: 0x6BFCCC8 VA: 0x6BFCCC8
	public void ForceRefreshMaterial() { }

	// RVA: 0x6BFCD28 Offset: 0x6BFCD28 VA: 0x6BFCD28
	private void ODLNGAEBKLG() { }

	// RVA: 0x6BFD470 Offset: 0x6BFD470 VA: 0x6BFD470
	public void ResetSelectedMaterial() { }

	// RVA: 0x6BFD7C0 Offset: 0x6BFD7C0 VA: 0x6BFD7C0 Slot: 19
	public virtual Bounds GetRenderBound() { }

	// RVA: 0x6BFDB30 Offset: 0x6BFDB30 VA: 0x6BFDB30
	public void OnSelected(bool GPMPIPIJMBG) { }

	// RVA: 0x6BFDBCC Offset: 0x6BFDBCC VA: 0x6BFDBCC
	public void UpdateSelectionDisplayState(JNBCHJKLBKG MIGJDKNOKIF, bool ALLAKCJICCC = false) { }

	// RVA: 0x6BFDC90 Offset: 0x6BFDC90 VA: 0x6BFDC90
	private void FKBAMHNKPJH(JNBCHJKLBKG EPFIBCFCEIM, JNBCHJKLBKG MIGJDKNOKIF, OCOFKOJEMDP GDEBNELPPMG, OCOFKOJEMDP LLAPFDJKEOA) { }

	// RVA: 0x6BFE054 Offset: 0x6BFE054 VA: 0x6BFE054
	private JNBCHJKLBKG DIPFDFGEEDG() { }

	// RVA: 0x6BFDE5C Offset: 0x6BFDE5C VA: 0x6BFDE5C
	private void AGOBBELGOMK(OCOFKOJEMDP MCKPAINKNPJ) { }

	// RVA: 0x6BFDECC Offset: 0x6BFDECC VA: 0x6BFDECC
	private void MOEHDMJKKPP(OCOFKOJEMDP MCKPAINKNPJ, JNBCHJKLBKG HKFDKOHDDEG) { }

	// RVA: 0x6BFE27C Offset: 0x6BFE27C VA: 0x6BFE27C
	private void PJJHCGMKLLN() { }

	// RVA: 0x6BFE21C Offset: 0x6BFE21C VA: 0x6BFE21C
	private void PMJHCMHBKDP() { }

	// RVA: 0x6BFE340 Offset: 0x6BFE340 VA: 0x6BFE340
	private void BCMKDENBLAJ() { }

	// RVA: 0x6BFE2DC Offset: 0x6BFE2DC VA: 0x6BFE2DC
	private void ADGIIMDFLCP() { }

	// RVA: 0x6BFEC18 Offset: 0x6BFEC18 VA: 0x6BFEC18 Slot: 20
	public virtual void RefreshShowSelected(bool ALLAKCJICCC = false) { }

	// RVA: 0x6BF85A0 Offset: 0x6BF85A0 VA: 0x6BF85A0
	public bool HasAnyChild() { }

	// RVA: 0x6BFEF38 Offset: 0x6BFEF38 VA: 0x6BFEF38
	public bool HasChild(SceneEditObjectBase APLOHOJKLAG) { }

	// RVA: 0x6BF87F8 Offset: 0x6BF87F8 VA: 0x6BF87F8
	public void AddChild(SceneEditObjectBase APLOHOJKLAG) { }

	// RVA: 0x6BF89DC Offset: 0x6BF89DC VA: 0x6BF89DC
	public void InsertChild(int KPOPBJOJPNH, SceneEditObjectBase APLOHOJKLAG) { }

	// RVA: 0x6BFEFE8 Offset: 0x6BFEFE8 VA: 0x6BFEFE8 Slot: 21
	public virtual void RemoveChild(SceneEditObjectBase APLOHOJKLAG, List<OHNFCPGJHGJ> PFMHMKINOMF) { }

	// RVA: 0x6BFF060 Offset: 0x6BFF060 VA: 0x6BFF060
	protected void BHDPDHIIONF(SceneEditObjectBase APLOHOJKLAG) { }

	// RVA: 0x6BFF188 Offset: 0x6BFF188 VA: 0x6BFF188 Slot: 22
	public virtual void ClearChildren() { }

	// RVA: 0x6BFF230 Offset: 0x6BFF230 VA: 0x6BFF230 Slot: 23
	public virtual void Cleanup() { }

	// RVA: 0x6BFF558 Offset: 0x6BFF558 VA: 0x6BFF558 Slot: 24
	public virtual void OnMove() { }

	// RVA: 0x6BFF760 Offset: 0x6BFF760 VA: 0x6BFF760 Slot: 25
	public virtual void OnRotate() { }

	// RVA: 0x6BFF968 Offset: 0x6BFF968 VA: 0x6BFF968 Slot: 26
	public virtual void OnScale() { }

	// RVA: 0x6BFFD70 Offset: 0x6BFFD70 VA: 0x6BFFD70 Slot: 27
	public virtual void OnTangentMove() { }

	// RVA: 0x6BFFDEC Offset: 0x6BFFDEC VA: 0x6BFFDEC
	public void Destroy(bool OOGKMBEFKML) { }

	// RVA: 0x6BFFFBC Offset: 0x6BFFFBC VA: 0x6BFFFBC Slot: 28
	public virtual void OnRemove(List<OHNFCPGJHGJ> PFMHMKINOMF, bool PJDCADAFLLP) { }

	// RVA: 0x6C00884 Offset: 0x6C00884 VA: 0x6C00884 Slot: 29
	public virtual void OnUndoRemove() { }

	// RVA: 0x6C00EEC Offset: 0x6C00EEC VA: 0x6C00EEC Slot: 30
	public virtual void RemoveIfAllowed(Action<SceneEditObjectBase> BHGFJPDDIAD, SceneEditObjectBase APLOHOJKLAG) { }

	// RVA: 0x6C00F78 Offset: 0x6C00F78 VA: 0x6C00F78
	public void CopyFrom(SceneEditObjectBase APMGPLFGAPM) { }

	// RVA: 0x6C019A8 Offset: 0x6C019A8 VA: 0x6C019A8 Slot: 31
	public virtual void Duplicate(SceneEditObjectBase APMGPLFGAPM) { }

	// RVA: 0x6C011C0 Offset: 0x6C011C0 VA: 0x6C011C0
	private void FLKNPMMHECC(SceneEditObjectBase MBAGPGAAEGC) { }

	// RVA: 0x6C014CC Offset: 0x6C014CC VA: 0x6C014CC
	private void HDGMABBFEGE(SceneEditObjectBase APMGPLFGAPM) { }

	// RVA: 0x6C01A0C Offset: 0x6C01A0C VA: 0x6C01A0C
	private void AFMPOBODGIA(OJHNAENLBIO BHALEMFNGJN) { }

	// RVA: 0x6C01BD4 Offset: 0x6C01BD4 VA: 0x6C01BD4
	public void SetCompatibleData(int GPHICNAICKI, string DEOIPMPFAKP) { }

	// RVA: 0x6C01EEC Offset: 0x6C01EEC VA: 0x6C01EEC Slot: 32
	public virtual void SetShopItemInfo() { }

	// RVA: 0x6BFB0A4 Offset: 0x6BFB0A4 VA: 0x6BFB0A4
	public bool IsPresentEffectGenerator() { }

	// RVA: 0x6BFB1A8 Offset: 0x6BFB1A8 VA: 0x6BFB1A8
	public bool IsEffectEntityGenerator() { }

	// RVA: 0x6C01F40 Offset: 0x6C01F40 VA: 0x6C01F40
	public List<ItemEditAttributeUIData> UseObjectAttributeGenUIData(ItemEditAttributeBaseConfig HBLFPOLNKHN) { }

	// RVA: 0x6C02038 Offset: 0x6C02038 VA: 0x6C02038
	private void OnDisable() { }

	// RVA: 0x6C02094 Offset: 0x6C02094 VA: 0x6C02094 Slot: 33
	public virtual void InitSceneEditBySavedData(string AKEPPKFCJJA) { }

	// RVA: 0x6C020F0 Offset: 0x6C020F0 VA: 0x6C020F0
	public void CollectSceneEditObj(ref List<SceneEditObjectBase> CNHKMMFNBJG) { }

	// RVA: 0x6C02408 Offset: 0x6C02408 VA: 0x6C02408 Slot: 34
	public virtual Bounds CalculateCombinedBounds() { }

	// RVA: 0x6C02884 Offset: 0x6C02884 VA: 0x6C02884 Slot: 35
	public virtual Bounds CalculateSelfBounds() { }

	// RVA: 0x6C02CC8 Offset: 0x6C02CC8 VA: 0x6C02CC8
	public bool CheckSelfBounds() { }

	// RVA: 0x6C02E28 Offset: 0x6C02E28 VA: 0x6C02E28
	public bool CheckBounds(out string LKMBJJDIEFM) { }

	// RVA: 0x6C032D8 Offset: 0x6C032D8 VA: 0x6C032D8 Slot: 36
	public virtual bool CheckSelfPosition() { }

	// RVA: 0x6C03354 Offset: 0x6C03354 VA: 0x6C03354
	public bool CheckPosition() { }

	// RVA: 0x6C03128 Offset: 0x6C03128 VA: 0x6C03128
	public string GetDisplayName() { }

	// RVA: 0x6C03624 Offset: 0x6C03624 VA: 0x6C03624 Slot: 37
	public virtual bool FocusCenterAlign() { }

	// RVA: 0x6C03684 Offset: 0x6C03684 VA: 0x6C03684 Slot: 38
	public virtual void AfterSetParent(SceneEditObjectBase DMNLKHIKMBH) { }

	// RVA: 0x6C036E0 Offset: 0x6C036E0 VA: 0x6C036E0
	public bool CheckGroup(out string NJCODDJHNLN) { }

	// RVA: 0x6C03A14 Offset: 0x6C03A14 VA: 0x6C03A14
	public KBNOLGJMHLN CheckSave(out string LKMBJJDIEFM) { }

	// RVA: 0x6BF4EA4 Offset: 0x6BF4EA4 VA: 0x6BF4EA4
	private bool CPDCEAADFLO(out string NBHIGLOADEJ) { }

	// RVA: 0x6C03D18 Offset: 0x6C03D18 VA: 0x6C03D18
	public bool ExportTemplate(string MPAEFIMLOGD, string PCOAFMFLEII, byte[] EKJANJOBFMI, List<byte[]> IDMHKPPBPHC, bool FPAJFKFIHMM, out IGADFDKGMEI ONNPAJDBKAE) { }

	// RVA: 0x6C04A70 Offset: 0x6C04A70 VA: 0x6C04A70
	public void SetLayers(int GMNFOKAPAHO) { }

	// RVA: 0x6C04C4C Offset: 0x6C04C4C VA: 0x6C04C4C
	public void RestoreLayers() { }

	// RVA: 0x6C04EA0 Offset: 0x6C04EA0 VA: 0x6C04EA0
	public void CollectResourceRef(ResCollectingContext ECIOPFPPKFJ, ref HashSet<UGCCustomLevelObjectEditorPackageInfo> PMMNHPDJPGL) { }

	// RVA: 0x6BFA8D4 Offset: 0x6BFA8D4 VA: 0x6BFA8D4
	private void JLHIODKMFOD() { }

	// RVA: 0x6BFE3A4 Offset: 0x6BFE3A4 VA: 0x6BFE3A4
	private void DJCNHODIBPA() { }

	// RVA: 0x6BFE0C4 Offset: 0x6BFE0C4 VA: 0x6BFE0C4
	private void IEHOBBFHMLJ() { }

	// RVA: 0x6BFF3EC Offset: 0x6BFF3EC VA: 0x6BFF3EC
	private void PINJNBGFFKI() { }

	// RVA: 0x6BFE658 Offset: 0x6BFE658 VA: 0x6BFE658
	private void KPIOFNGCFBG() { }

	// RVA: 0x6BFE4F8 Offset: 0x6BFE4F8 VA: 0x6BFE4F8
	private void LOJONFOBKPM() { }

	// RVA: 0x6BFFBF0 Offset: 0x6BFFBF0 VA: 0x6BFFBF0
	private void AJJOHDBEHHI() { }

	// RVA: 0x6BFE7B8 Offset: 0x6BFE7B8 VA: 0x6BFE7B8
	private void PENGHAEKJJO(JNBCHJKLBKG HKFDKOHDDEG) { }

	// RVA: 0x6C05ADC Offset: 0x6C05ADC VA: 0x6C05ADC
	private void LateUpdate() { }

	// RVA: 0x6C05DB0 Offset: 0x6C05DB0 VA: 0x6C05DB0
	private void GHNDIAAAEIM() { }

	// RVA: 0x6C065D8 Offset: 0x6C065D8 VA: 0x6C065D8
	private void NJDIAIDKFFE(Vector3 GHMEEJGJICM, Vector3 DLAJNLJFIFI, Vector3 JGGMDIKJENP, Vector3 GEOJEKPANHO, Vector3 GCJJGDDKMNK, Vector3 IEHPMPLLCJM, Vector3 EAOLMBMMOCF, Vector3 KLNCDAAPHCM) { }

	// RVA: 0x6C06938 Offset: 0x6C06938 VA: 0x6C06938
	private void FLMHGFDMLDL(Vector3 KLBPBMHDFAL, float MDDFLHGBIDI) { }

	// RVA: 0x6C06AC0 Offset: 0x6C06AC0 VA: 0x6C06AC0
	private void FNNKMMIEOOA(CapsuleCollider NDHIKEBPFAG, Transform COAEPCNOMMO) { }

	// RVA: 0x6C082E4 Offset: 0x6C082E4 VA: 0x6C082E4
	private void CHOALOGPEOK(Vector3 KLBPBMHDFAL, float MDDFLHGBIDI, Vector3 AAOJJOBKOKI, int HFFMCEHCEAI) { }

	// RVA: 0x6C086AC Offset: 0x6C086AC VA: 0x6C086AC
	private void PLDDPMPGPDD(Vector3 AEMCIMKOEJA, Vector3 PLLIMKAFHFK, Vector3 ELOHLBOGCDF, float MDDFLHGBIDI, bool MGKCIMPKABI) { }

	// RVA: 0x6C088A8 Offset: 0x6C088A8 VA: 0x6C088A8
	private static long DPALALMIHFI(int PEPEEBKDHDJ, int JBIJFIGOFMH) { }

	// RVA: 0x6C07544 Offset: 0x6C07544 VA: 0x6C07544
	private void HCGDBIPOFOD(MeshCollider FFEBJCLPGHD) { }

	// RVA: 0x6C07364 Offset: 0x6C07364 VA: 0x6C07364
	private bool IPECFCBKDDP(MeshCollider FFEBJCLPGHD) { }

	// RVA: 0x6C080F4 Offset: 0x6C080F4 VA: 0x6C080F4
	private void LFKFJGFFJPG(Vector3 MMIFKFMIBIK, Vector3 ANPCGHOFPHH) { }

	// RVA: 0x6C07DE8 Offset: 0x6C07DE8 VA: 0x6C07DE8
	private void MOMMDPCDLJO(int MDAPKEGMOFA) { }

	// RVA: 0x6C0895C Offset: 0x6C0895C VA: 0x6C0895C
	private void GAHKJFLACKL() { }

	// RVA: 0x6C08BD0 Offset: 0x6C08BD0 VA: 0x6C08BD0
	private Material JPGCOPAHJMI() { }

	// RVA: 0x6C05C58 Offset: 0x6C05C58 VA: 0x6C05C58
	private void HNPAEKOHEBD() { }

	// RVA: 0x6BFA324 Offset: 0x6BFA324 VA: 0x6BFA324
	private void OJAMDCIIBOD() { }

	[CompilerGenerated]
	// RVA: 0x6C08DE4 Offset: 0x6C08DE4 VA: 0x6C08DE4
	private void ADCNAIGEDDL(bool JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x6C08DEC Offset: 0x6C08DEC VA: 0x6C08DEC
	public bool get_IsModify() { }

	// RVA: 0x6C08DF4 Offset: 0x6C08DF4 VA: 0x6C08DF4
	public List<Collider> get_CrosshairColliders() { }

	// RVA: 0x6C08E54 Offset: 0x6C08E54 VA: 0x6C08E54
	public List<int> get_ScaleTypeList() { }

	// RVA: 0x6C08EB4 Offset: 0x6C08EB4 VA: 0x6C08EB4
	public SceneEditObjectBase.CBMCMGKIPCJ get_ScaleType() { }

	// RVA: 0x6C08F14 Offset: 0x6C08F14 VA: 0x6C08F14
	public void set_ScaleType(SceneEditObjectBase.CBMCMGKIPCJ JMBIHKHIHFF) { }

	// RVA: 0x6C05BF4 Offset: 0x6C05BF4 VA: 0x6C05BF4
	public bool get_ShowCrossHairVisual() { }

	// RVA: 0x6C08F7C Offset: 0x6C08F7C VA: 0x6C08F7C
	public SceneEditObjectBase.CAIPOOLEGIN get_VisualShow() { }

	// RVA: 0x6C08FDC Offset: 0x6C08FDC VA: 0x6C08FDC
	public Vector3 get_DistanceGroupToSelectedObj() { }

	// RVA: 0x6C09048 Offset: 0x6C09048 VA: 0x6C09048
	protected List<Renderer> LEFGHNKJDBN(Transform LPBMCDHLCGI) { }

	// RVA: 0x6BF98D4 Offset: 0x6BF98D4 VA: 0x6BF98D4
	private void KJDJNBJLAGK() { }

	// RVA: 0x6C093E4 Offset: 0x6C093E4 VA: 0x6C093E4
	private void CPIBJPBJBAA(Axis PLLIMKAFHFK, ItemEditAttributeUIDataSliderBar DLIDOJEJMMC) { }

	// RVA: 0x6BF9A90 Offset: 0x6BF9A90 VA: 0x6BF9A90
	protected void POHKMPNHHLA() { }

	// RVA: 0x6C09588 Offset: 0x6C09588 VA: 0x6C09588
	public bool HasRestrictedScale() { }

	// RVA: 0x6C09924 Offset: 0x6C09924 VA: 0x6C09924
	public bool HasRestrictedRotation() { }

	// RVA: 0x6C09CA8 Offset: 0x6C09CA8 VA: 0x6C09CA8
	public void CacheOperateData() { }

	// RVA: 0x6C09D3C Offset: 0x6C09D3C VA: 0x6C09D3C
	public void CacheModifyData() { }

	// RVA: 0x6C09E2C Offset: 0x6C09E2C VA: 0x6C09E2C
	public void CacheRelativeTransform(SceneEditObjectBase LGMKIJLMEJK) { }

	// RVA: 0x6C0A158 Offset: 0x6C0A158 VA: 0x6C0A158
	public void UpdateDrivenModify(SceneEditObjectBase LGMKIJLMEJK) { }

	// RVA: 0x6C0A5A8 Offset: 0x6C0A5A8 VA: 0x6C0A5A8
	public void EnterModify() { }

	// RVA: 0x6C0A6A8 Offset: 0x6C0A6A8 VA: 0x6C0A6A8
	private void MBJAKKAHJOB() { }

	// RVA: 0x6C0A8F8 Offset: 0x6C0A8F8 VA: 0x6C0A8F8
	public void CacheCameraRay() { }

	// RVA: 0x6C0AB20 Offset: 0x6C0AB20 VA: 0x6C0AB20
	public bool HasPrefabData() { }

	// RVA: 0x6C0AB98 Offset: 0x6C0AB98 VA: 0x6C0AB98 Slot: 39
	public virtual void OnCrosshairScale(Vector3 MIKKIMGJLHB) { }

	// RVA: 0x6C0AC34 Offset: 0x6C0AC34 VA: 0x6C0AC34 Slot: 40
	public virtual void BeforeDestroy() { }

	// RVA: 0x6C0AFCC Offset: 0x6C0AFCC VA: 0x6C0AFCC
	private void Update() { }

	// RVA: 0x6C0B040 Offset: 0x6C0B040 VA: 0x6C0B040
	private void NPDEKLIEJCL() { }

	// RVA: 0x6C0B2B0 Offset: 0x6C0B2B0 VA: 0x6C0B2B0
	public float GetHeight() { }

	// RVA: 0x6C0B380 Offset: 0x6C0B380 VA: 0x6C0B380
	private void FAIKBLJHPNN() { }

	// RVA: 0x6BFB7D4 Offset: 0x6BFB7D4 VA: 0x6BFB7D4
	protected void BDIKGKAPHJM() { }

	// RVA: 0x6C0B5F4 Offset: 0x6C0B5F4 VA: 0x6C0B5F4
	public void ShowCrossHairVisualEffect() { }

	// RVA: 0x6C0B668 Offset: 0x6C0B668 VA: 0x6C0B668
	public void InitCrossHairVisualEffect() { }

	// RVA: 0x6C0B720 Offset: 0x6C0B720 VA: 0x6C0B720 Slot: 41
	public virtual void OnModifyInit() { }

	// RVA: 0x6C0B914 Offset: 0x6C0B914 VA: 0x6C0B914
	public void CancelAdd() { }

	// RVA: 0x6C0B980 Offset: 0x6C0B980 VA: 0x6C0B980 Slot: 42
	protected virtual void EEDLLPIHKKJ() { }

	// RVA: 0x6C0BBC4 Offset: 0x6C0BBC4 VA: 0x6C0BBC4
	public void ConfirmAdd(List<OHNFCPGJHGJ> PFMHMKINOMF) { }

	// RVA: 0x6C0BC44 Offset: 0x6C0BC44 VA: 0x6C0BC44 Slot: 43
	protected virtual void LJJGFDKEKAL(List<OHNFCPGJHGJ> PFMHMKINOMF) { }

	// RVA: 0x6C0BE98 Offset: 0x6C0BE98 VA: 0x6C0BE98
	public void ExitModify() { }

	// RVA: 0x6C0BF7C Offset: 0x6C0BF7C VA: 0x6C0BF7C Slot: 44
	public virtual void OnExitModify() { }

	// RVA: 0x6C0C1B8 Offset: 0x6C0C1B8 VA: 0x6C0C1B8
	private Vector3 OELNMGJGPME(Ray FEAHNKHDAOF, RaycastHit BPNJIGOPLNB) { }

	// RVA: 0x6C0C7C0 Offset: 0x6C0C7C0 VA: 0x6C0C7C0
	public void UpdateRayCastDis(KAOLGHLDAKI MCKPAINKNPJ) { }

	// RVA: 0x6C0C8D4 Offset: 0x6C0C8D4 VA: 0x6C0C8D4
	private float HKPFFOLHGNL(float PCECDOJFDCB, float JFNNEFJACOK) { }

	// RVA: 0x6C0C960 Offset: 0x6C0C960 VA: 0x6C0C960
	public void UpdateDrivingModify() { }

	// RVA: 0x6C0D070 Offset: 0x6C0D070 VA: 0x6C0D070
	public float GetTranslateTarget(float GIOJNLCCOPH, Axis PLLIMKAFHFK, Vector3 NBFMKBBLKHD) { }

	// RVA: 0x6C0D1E4 Offset: 0x6C0D1E4 VA: 0x6C0D1E4
	private Vector3 KNLENJFEKLA(Axis PLLIMKAFHFK) { }

	// RVA: 0x6C0D128 Offset: 0x6C0D128 VA: 0x6C0D128
	public Vector3 GetAfterTranslate(float CCPIDIPIAJB, Axis PLLIMKAFHFK, Vector3 NBFMKBBLKHD) { }

	// RVA: 0x6C0D334 Offset: 0x6C0D334 VA: 0x6C0D334
	public Vector3 GetAfterScale(float CCPIDIPIAJB, Axis PLLIMKAFHFK, Vector3 NBFMKBBLKHD) { }

	// RVA: 0x6BF754C Offset: 0x6BF754C VA: 0x6BF754C
	public bool CheckScaleValid(Vector3 MIKKIMGJLHB) { }

	// RVA: 0x6C0D6B4 Offset: 0x6C0D6B4 VA: 0x6C0D6B4
	private void LABCLAOJIOJ(out Vector3 OLFGECFOMAM) { }

	// RVA: 0x6C0D960 Offset: 0x6C0D960 VA: 0x6C0D960
	private void AHCBCAPIHOC(Ray FEAHNKHDAOF, out Vector3 OLFGECFOMAM) { }

	// RVA: 0x6C0DCF8 Offset: 0x6C0DCF8 VA: 0x6C0DCF8
	public void ResetOperateData() { }

	// RVA: 0x6C0DE8C Offset: 0x6C0DE8C VA: 0x6C0DE8C
	public void ResetModifyData() { }

	// RVA: 0x6C0E020 Offset: 0x6C0E020 VA: 0x6C0E020
	protected Vector3 BAHCMLPNFHG(Vector3 DDJNJHKNOED, Vector3 KLBPBMHDFAL, Vector3 PLLIMKAFHFK, float NGIDOGAOBPK) { }

	// RVA: 0x6C0E12C Offset: 0x6C0E12C VA: 0x6C0E12C
	public void EnterInspector() { }

	// RVA: 0x6C0E198 Offset: 0x6C0E198 VA: 0x6C0E198
	public void ExitInspector() { }

	// RVA: 0x6C0E290 Offset: 0x6C0E290 VA: 0x6C0E290
	public void ChangeStatus(bool OHBPDMAPEIP) { }

	// RVA: 0x6C0E4C8 Offset: 0x6C0E4C8 VA: 0x6C0E4C8
	public void RefreshState() { }

	// RVA: 0x6C0D494 Offset: 0x6C0D494 VA: 0x6C0D494
	public bool GetTouchPositionHitPoint(ref Vector3 OLFGECFOMAM) { }

	// RVA: 0x6C0E594 Offset: 0x6C0E594 VA: 0x6C0E594 Slot: 45
	protected virtual bool GCNLGMPGKNL() { }

	// RVA: 0x6C054B0 Offset: 0x6C054B0 VA: 0x6C054B0
	private Renderer[] FOOMOEJMHCG() { }

	// RVA: 0x6C0E84C Offset: 0x6C0E84C VA: 0x6C0E84C
	public Bounds GetOutlineSortBounds() { }

	// RVA: 0x6C0E954 Offset: 0x6C0E954 VA: 0x6C0E954 Slot: 46
	protected virtual Renderer[] ANDCJIJHGCH() { }

	// RVA: 0x6C0EA18 Offset: 0x6C0EA18 VA: 0x6C0EA18
	private static Mesh DLBDAIHELJF() { }

	// RVA: 0x6C0E640 Offset: 0x6C0E640 VA: 0x6C0E640
	private void JEIMGCDLKKP() { }

	// RVA: 0x6C05728 Offset: 0x6C05728 VA: 0x6C05728
	private Bounds EOPNDJENEHK() { }

	// RVA: 0x6C05614 Offset: 0x6C05614 VA: 0x6C05614
	private void ENBDMJHFBEB() { }

	// RVA: 0x6C0EBCC Offset: 0x6C0EBCC VA: 0x6C0EBCC
	public void .ctor() { }

	// RVA: 0x6C0F064 Offset: 0x6C0F064 VA: 0x6C0F064
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x6C0F0B8 Offset: 0x6C0F0B8 VA: 0x6C0F0B8
	private void IKMKOABAIIG(SceneEditObjectBase JJCKCANONHG, Object BACEMIKBGIO) { }

	[CompilerGenerated]
	// RVA: 0x6C0F274 Offset: 0x6C0F274 VA: 0x6C0F274
	private void GPLLKAKLAPF() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class NKGAILFEIDI : MulticastDelegate // TypeDefIndex: 37462
{

	// Methods

	// RVA: 0x6C14B14 Offset: 0x6C14B14 VA: 0x6C14B14
	public void .ctor(object BOAAMDCEEAH, IntPtr PLKJLLFMOCH) { }

	// RVA: 0x6C14BB4 Offset: 0x6C14BB4 VA: 0x6C14BB4 Slot: 13
	public virtual void Invoke();

	// RVA: 0x6C14BC8 Offset: 0x6C14BC8 VA: 0x6C14BC8 Slot: 14
	public virtual IAsyncResult BeginInvoke(AsyncCallback PKDILIFGKIM, object BOAAMDCEEAH);

	// RVA: 0x6C14C20 Offset: 0x6C14C20 VA: 0x6C14C20 Slot: 15
	public virtual void EndInvoke(IAsyncResult CNHKMMFNBJG);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class JBGFAIDKGFM : MulticastDelegate // TypeDefIndex: 37463
{

	// Methods

	// RVA: 0x6C14C84 Offset: 0x6C14C84 VA: 0x6C14C84
	public void .ctor(object BOAAMDCEEAH, IntPtr PLKJLLFMOCH) { }

	// RVA: 0x6C14D24 Offset: 0x6C14D24 VA: 0x6C14D24 Slot: 13
	public virtual void Invoke();

	// RVA: 0x6C14D38 Offset: 0x6C14D38 VA: 0x6C14D38 Slot: 14
	public virtual IAsyncResult BeginInvoke(AsyncCallback PKDILIFGKIM, object BOAAMDCEEAH);

	// RVA: 0x6C14D90 Offset: 0x6C14D90 VA: 0x6C14D90 Slot: 15
	public virtual void EndInvoke(IAsyncResult CNHKMMFNBJG);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class LOBHPNPIPHM : MulticastDelegate // TypeDefIndex: 37464
{

	// Methods

	// RVA: 0x6C14DF4 Offset: 0x6C14DF4 VA: 0x6C14DF4
	public void .ctor(object BOAAMDCEEAH, IntPtr PLKJLLFMOCH) { }

	// RVA: 0x6C14E94 Offset: 0x6C14E94 VA: 0x6C14E94 Slot: 13
	public virtual void Invoke();

	// RVA: 0x6C14EA8 Offset: 0x6C14EA8 VA: 0x6C14EA8 Slot: 14
	public virtual IAsyncResult BeginInvoke(AsyncCallback PKDILIFGKIM, object BOAAMDCEEAH);

	// RVA: 0x6C14F00 Offset: 0x6C14F00 VA: 0x6C14F00 Slot: 15
	public virtual void EndInvoke(IAsyncResult CNHKMMFNBJG);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class OHJABILODOB : MulticastDelegate // TypeDefIndex: 37465
{

	// Methods

	// RVA: 0x6C14F64 Offset: 0x6C14F64 VA: 0x6C14F64
	public void .ctor(object BOAAMDCEEAH, IntPtr PLKJLLFMOCH) { }

	// RVA: 0x6C15004 Offset: 0x6C15004 VA: 0x6C15004 Slot: 13
	public virtual void Invoke();

	// RVA: 0x6C15018 Offset: 0x6C15018 VA: 0x6C15018 Slot: 14
	public virtual IAsyncResult BeginInvoke(AsyncCallback PKDILIFGKIM, object BOAAMDCEEAH);

	// RVA: 0x6C15070 Offset: 0x6C15070 VA: 0x6C15070 Slot: 15
	public virtual void EndInvoke(IAsyncResult CNHKMMFNBJG);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum OIFEPAKPKNF // TypeDefIndex: 37466
{

	// Fields
	public int value__; // 0x0
	public const SceneEditObjectBase.OIFEPAKPKNF None = 0;
	public const SceneEditObjectBase.OIFEPAKPKNF SceneEdit = 1;
	public const SceneEditObjectBase.OIFEPAKPKNF Timeline = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum NIAIGDLEPNM // TypeDefIndex: 37467
{

	// Fields
	public int value__; // 0x0
	public const SceneEditObjectBase.NIAIGDLEPNM None = 0;
	public const SceneEditObjectBase.NIAIGDLEPNM Driving = 1;
	public const SceneEditObjectBase.NIAIGDLEPNM Driven = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum CBMCMGKIPCJ // TypeDefIndex: 37468
{

	// Fields
	public int value__; // 0x0
	public const SceneEditObjectBase.CBMCMGKIPCJ None = 0;
	public const SceneEditObjectBase.CBMCMGKIPCJ Free = 1;
	public const SceneEditObjectBase.CBMCMGKIPCJ XYZ = 2;
	public const SceneEditObjectBase.CBMCMGKIPCJ XZ = 3;
	public const SceneEditObjectBase.CBMCMGKIPCJ XY = 4;
	public const SceneEditObjectBase.CBMCMGKIPCJ YZ = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class CAIPOOLEGIN // TypeDefIndex: 37469
{

	// Fields
	private SceneEditObjectBase OAAGOGDNLOG; // 0x10
	public bool JHGNCOOBCFP; // 0x18
	public float BABNOLNFOKG; // 0x1C
	private List<Mesh> MBFLCJCLELO; // 0x20
	private List<Matrix4x4> JPNLAFNLLEE; // 0x28
	private MaterialPropertyBlock MGFODEHDJIK; // 0x30
	private Material MNGFADIGFCP; // 0x38
	private Vector4[] MGOLMHLDDNF; // 0x40
	private float EPKCODOEDCM; // 0x48
	private FollowCamera IPBCLHIDADB; // 0x50
	private Animation OAPEBKDPCEE; // 0x58

	// Methods

	// RVA: 0x6C1507C Offset: 0x6C1507C VA: 0x6C1507C
	public void .ctor(SceneEditObjectBase GBNGHOJCCDK) { }

	// RVA: 0x6C15180 Offset: 0x6C15180 VA: 0x6C15180
	private FollowCamera BOPMDJKFACP() { }

	// RVA: 0x6C152D8 Offset: 0x6C152D8 VA: 0x6C152D8
	public void GFKEFAPDNNL() { }

	// RVA: 0x6C15BC4 Offset: 0x6C15BC4 VA: 0x6C15BC4
	public void KJEOMIKHOCH() { }

	// RVA: 0x6C15DEC Offset: 0x6C15DEC VA: 0x6C15DEC
	private void HKFKDNOIHEO() { }

	// RVA: 0x6C15F58 Offset: 0x6C15F58 VA: 0x6C15F58
	public void EAHBGHHGPLK() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 37470
{

	// Fields
	public static readonly SceneEditObjectBase.<>c <>9; // 0x0
	public static Predicate<Collider> <>9__215_0; // 0x8
	public static Predicate<Collider> <>9__382_0; // 0x10

	// Methods

	// RVA: 0x6C16328 Offset: 0x6C16328 VA: 0x6C16328
	private static void .cctor() { }

	// RVA: 0x6C1638C Offset: 0x6C1638C VA: 0x6C1638C
	public void .ctor() { }

	// RVA: 0x6C16394 Offset: 0x6C16394 VA: 0x6C16394
	internal bool AJGDMHNFGGF(Collider KHMOPMIKCPC) { }

	// RVA: 0x6C163E8 Offset: 0x6C163E8 VA: 0x6C163E8
	internal bool MAIAHKDIAOG(Collider KHMOPMIKCPC) { }
}
