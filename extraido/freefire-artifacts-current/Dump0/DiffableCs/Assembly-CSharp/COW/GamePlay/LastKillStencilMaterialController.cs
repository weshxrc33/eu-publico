// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
public class LastKillStencilMaterialController : MonoBehaviour // TypeDefIndex: 36355
{

	// Fields
	private const string GLBMAFBIHNL = "BRMobile/ArtVFX/Effect_StencilMask";
	private const string KBNKIBDOLHJ = "BRMobile/ArtVFX/Effect_StencilRenderer";
	private const string CCHOJCCPMPE = "PickUp_";
	private const string FCPHKIAMIPJ = "Deadloot_";
	private const string OFFJGIHABEF = "Model";
	[SerializeField]
	private Renderer[] m_MaskRenderers; // 0x20
	private readonly Dictionary<Renderer, Material> BNAMPNIGHCK; // 0x28
	private readonly Dictionary<Renderer, Material> EBJJLNAFHCM; // 0x30
	private readonly List<MeshRenderer> BHJPFMLMBIF; // 0x38
	private readonly List<SkinnedMeshRenderer> NCIAPPENDIO; // 0x40
	private readonly List<Material> ICHBDKDDOAH; // 0x48
	private Material LGBNGOCKOHB; // 0x50
	private Material CCNLLNDMDFL; // 0x58
	private Coroutine GAHFFHJNOLO; // 0x60
	private bool KAFLKBPKLNJ; // 0x68
	private bool HKLMIKGOBDD; // 0x69

	// Methods

	// RVA: 0x670F988 Offset: 0x670F988 VA: 0x670F988
	private void Awake() { }

	// RVA: 0x670FD30 Offset: 0x670FD30 VA: 0x670FD30
	public void Begin() { }

	// RVA: 0x670FF4C Offset: 0x670FF4C VA: 0x670FF4C
	public void End() { }

	// RVA: 0x67101C8 Offset: 0x67101C8 VA: 0x67101C8
	private void OnEnable() { }

	// RVA: 0x6710228 Offset: 0x6710228 VA: 0x6710228
	private void OnDisable() { }

	// RVA: 0x6710288 Offset: 0x6710288 VA: 0x6710288
	private void OnDestroy() { }

	[IteratorStateMachine]
	// RVA: 0x670FE9C Offset: 0x670FE9C VA: 0x670FE9C
	private IEnumerator ILHCMPNJDML() { }

	// RVA: 0x670FDEC Offset: 0x670FDEC VA: 0x670FDEC
	private bool CBCIOEOBFGC() { }

	// RVA: 0x670FA6C Offset: 0x670FA6C VA: 0x670FA6C
	private bool IJEHAILIFNM() { }

	// RVA: 0x6710764 Offset: 0x6710764 VA: 0x6710764
	private void INGHKPCCPHC() { }

	// RVA: 0x670F7B0 Offset: 0x670F7B0 VA: 0x670F7B0
	internal void IMPGMBJHHMG(Transform EFIMKDHHCLM, GameObject MKFDHJCEEJD) { }

	[IDTag(1)]
	// RVA: 0x67109A8 Offset: 0x67109A8 VA: 0x67109A8
	private void FIHEEGAELEA(Dictionary<uint, PBJNFPCLIJA> AGLHOFOMEJH, Bounds DCFLKOCNKNN) { }

	[IDTag(2)]
	// RVA: 0x6710C44 Offset: 0x6710C44 VA: 0x6710C44
	private void FIHEEGAELEA(Dictionary<uint, BaseLevelObject> AGLHOFOMEJH, Bounds DCFLKOCNKNN) { }

	[IDTag(0)]
	// RVA: 0x671143C Offset: 0x671143C VA: 0x671143C
	private void FIHEEGAELEA(Transform LPBMCDHLCGI, byte FOIHIKANLGI) { }

	[IDTag(1)]
	// RVA: 0x6710EF0 Offset: 0x6710EF0 VA: 0x6710EF0
	private void MHNLPEIELDA(Dictionary<uint, BaseLevelObject> AGLHOFOMEJH, Bounds DCFLKOCNKNN) { }

	// RVA: 0x671125C Offset: 0x671125C VA: 0x671125C
	private void JGNIDIBPNFE(Transform LPBMCDHLCGI) { }

	[IDTag(0)]
	// RVA: 0x6711638 Offset: 0x6711638 VA: 0x6711638
	private void MHNLPEIELDA(Transform LPBMCDHLCGI) { }

	// RVA: 0x67117D0 Offset: 0x67117D0 VA: 0x67117D0
	private bool NDIBNNGCJHO(byte FOIHIKANLGI) { }

	// RVA: 0x67115A8 Offset: 0x67115A8 VA: 0x67115A8
	private bool DDBJCHKLFPL(byte FOIHIKANLGI) { }

	// RVA: 0x6710908 Offset: 0x6710908 VA: 0x6710908
	private Bounds NMCPCAGKCLM(float KHKAAJMKEMG) { }

	// RVA: 0x6711140 Offset: 0x6711140 VA: 0x6711140
	private bool ADNNJFHFKPD(Transform LPBMCDHLCGI, Bounds DCFLKOCNKNN) { }

	// RVA: 0x6711840 Offset: 0x6711840 VA: 0x6711840
	private bool JMIKNMKNNGH(Renderer JAFCJEHGOKI) { }

	// RVA: 0x6710594 Offset: 0x6710594 VA: 0x6710594
	private bool CHMHDLBDIJP(Renderer JAFCJEHGOKI, Material HCANDMDHCNC, Dictionary<Renderer, Material> PECECAANMPH) { }

	// RVA: 0x6710008 Offset: 0x6710008 VA: 0x6710008
	private void GKCOFDAFGDN(Dictionary<Renderer, Material> PECECAANMPH) { }

	// RVA: 0x6711A2C Offset: 0x6711A2C VA: 0x6711A2C
	private bool JIPKCFPGEBE(Renderer JAFCJEHGOKI, Material HCANDMDHCNC) { }

	// RVA: 0x6711BE4 Offset: 0x6711BE4 VA: 0x6711BE4
	private void JCKCAFCKHED(Renderer JAFCJEHGOKI, Material HCANDMDHCNC) { }

	// RVA: 0x6711DCC Offset: 0x6711DCC VA: 0x6711DCC
	private int OMIACOOBFMF(Material HCANDMDHCNC) { }

	// RVA: 0x6711EEC Offset: 0x6711EEC VA: 0x6711EEC
	private Material JLPIMJNADCK(Shader LOHCMOJMEBC) { }

	// RVA: 0x670FB84 Offset: 0x670FB84 VA: 0x670FB84
	private bool BODAKMIIAEG() { }

	// RVA: 0x67102F0 Offset: 0x67102F0 VA: 0x67102F0
	private void PAHKMPGOEPI() { }

	// RVA: 0x6711FF4 Offset: 0x6711FF4 VA: 0x6711FF4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class FLKDEPGOJIO : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 36354
{

	// Fields
	private int GJJOPOFAOKB; // 0x10
	private object EKNJAFMOCMO; // 0x18
	public LastKillStencilMaterialController GNOIJAKDDPN; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x6710568 Offset: 0x6710568 VA: 0x6710568
	public void .ctor(int GJJOPOFAOKB) { }

	[DebuggerHidden]
	// RVA: 0x67121A0 Offset: 0x67121A0 VA: 0x67121A0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x67121A4 Offset: 0x67121A4 VA: 0x67121A4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x6712240 Offset: 0x6712240 VA: 0x6712240 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x6712248 Offset: 0x6712248 VA: 0x6712248 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x6712288 Offset: 0x6712288 VA: 0x6712288 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
