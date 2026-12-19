// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
internal class CameraModeVideoTemplateCamera : CameraControllerBase // TypeDefIndex: 34290
{

	// Fields
	private static readonly string GGCHIPKPBBG; // 0x0
	private Vector3 OGHLCBGANKH; // 0x6C
	private Quaternion MOJNOHJJMJB; // 0x78
	private CinemachineBrain LCDMJHIPIIA; // 0x88
	private ResourceID LINMACBEOHK; // 0x90
	private GameObject PKKAIGKHKDL; // 0x98
	private CinemachinePathBase JKIJCMGGLHK; // 0xA0
	private CinemachineDollyCart DLPOFCLIIHM; // 0xA8
	private CinemachineVirtualCamera HHBCGCENDLO; // 0xB0
	private int IJAMAAEKMJK; // 0xB8
	private OMDOLGHHCIC DBAJKPFAMKG; // 0xC0
	private List<CinemachineDollyCart> HJENBLOIMDA; // 0xC8
	private List<CinemachineVirtualCamera> NFEJDFPLFBC; // 0xD0
	private List<float> AJLEFNKPHDO; // 0xD8
	[CompilerGenerated]
	private float <IOLGMKEKEBB>k__BackingField; // 0xE0
	[CompilerGenerated]
	private CameraModeVideoTemplateCamera.JJBIPDAONGJ <PFEKNIDGOOH>k__BackingField; // 0xE4

	// Properties
	public float OPBDOADPCJC { get; set; }
	public CameraModeVideoTemplateCamera.JJBIPDAONGJ EFPHONHBAFJ { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x5E0A9F0 Offset: 0x5E0A9F0 VA: 0x5E0A9F0
	public float get_TotalTime() { }

	[CompilerGenerated]
	// RVA: 0x5E0A9F8 Offset: 0x5E0A9F8 VA: 0x5E0A9F8
	private void CADNKBLFKNJ(float JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5E0AA00 Offset: 0x5E0AA00 VA: 0x5E0AA00
	public CameraModeVideoTemplateCamera.JJBIPDAONGJ get_CurState() { }

	[CompilerGenerated]
	// RVA: 0x5E0AA08 Offset: 0x5E0AA08 VA: 0x5E0AA08
	private void HGIDDLCBDBC(CameraModeVideoTemplateCamera.JJBIPDAONGJ JMBIHKHIHFF) { }

	// RVA: 0x5E0AA10 Offset: 0x5E0AA10 VA: 0x5E0AA10 Slot: 7
	public override void OnCameraChanged() { }

	// RVA: 0x5E0AA9C Offset: 0x5E0AA9C VA: 0x5E0AA9C Slot: 8
	public override void OnCameraUnLoaded() { }

	// RVA: 0x5E0B148 Offset: 0x5E0B148 VA: 0x5E0B148
	public void SetTemplateParam(ResourceID OEIFKJCHJLE) { }

	// RVA: 0x5E0BCD8 Offset: 0x5E0BCD8 VA: 0x5E0BCD8
	private void BGNABJJHPGA(uint EIECGJDANGA, bool CFCJDKADMHO, Object APLOHOJKLAG) { }

	// RVA: 0x5E0B414 Offset: 0x5E0B414 VA: 0x5E0B414
	private void IGAGABGHCIC() { }

	// RVA: 0x5E0C8DC Offset: 0x5E0C8DC VA: 0x5E0C8DC
	private void POHKOOGFLEH() { }

	// RVA: 0x5E0CA44 Offset: 0x5E0CA44 VA: 0x5E0CA44
	private void LNPBCDCHDOJ() { }

	// RVA: 0x5E0C738 Offset: 0x5E0C738 VA: 0x5E0C738
	private void MFNIJKPIHPL() { }

	// RVA: 0x5E0C418 Offset: 0x5E0C418 VA: 0x5E0C418
	private void ACDMGEAIBGI() { }

	// RVA: 0x5E0CBAC Offset: 0x5E0CBAC VA: 0x5E0CBAC
	private void EHOJGPCDOAO() { }

	// RVA: 0x5E0CD5C Offset: 0x5E0CD5C VA: 0x5E0CD5C Slot: 4
	protected override void CJNDODJLACC() { }

	// RVA: 0x5E0D57C Offset: 0x5E0D57C VA: 0x5E0D57C
	public void .ctor() { }

	// RVA: 0x5E0D6EC Offset: 0x5E0D6EC VA: 0x5E0D6EC
	private static void .cctor() { }

	// RVA: 0x5E0D758 Offset: 0x5E0D758 VA: 0x5E0D758
	public void <>iFixBaseProxy_OnCameraChanged() { }

	// RVA: 0x5E0D7AC Offset: 0x5E0D7AC VA: 0x5E0D7AC
	public void <>iFixBaseProxy_OnCameraUnLoaded() { }

	// RVA: 0x5E0D800 Offset: 0x5E0D800 VA: 0x5E0D800
	public void <>iFixBaseProxy_CJNDODJLACC() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum JJBIPDAONGJ // TypeDefIndex: 34289
{

	// Fields
	public int value__; // 0x0
	public const CameraModeVideoTemplateCamera.JJBIPDAONGJ None = 0;
	public const CameraModeVideoTemplateCamera.JJBIPDAONGJ Loading = 1;
	public const CameraModeVideoTemplateCamera.JJBIPDAONGJ Loaded = 2;
	public const CameraModeVideoTemplateCamera.JJBIPDAONGJ Playing = 3;
	public const CameraModeVideoTemplateCamera.JJBIPDAONGJ Paused = 4;
	public const CameraModeVideoTemplateCamera.JJBIPDAONGJ Finished = 5;
}
