// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
internal class CameraControllerManager : MonoBehaviour // TypeDefIndex: 34286
{

	// Fields
	private Camera HAOKEMHFCMJ; // 0x20
	private Camera KDKLNFCKKMI; // 0x28
	private BlackWhiteEffect OPKKEOKGHIH; // 0x30
	private RoundnessFadeEffect JBNBCFOCIHI; // 0x38
	private CameraControllerBase[] HKBHJJJMPAO; // 0x40
	private CameraControllerManager.NOPKFODNAFE EKEINJIPPPO; // 0x48
	private bool AOFACGILACH; // 0x4C
	private CameraControllerManager.NOPKFODNAFE JJJJCNMLMIK; // 0x50
	private JOOIOMGCLOO CKMGBBGODBO; // 0x58
	private CameraControllerManager.FDIBOOHGDNL FBNNJGCIHIH; // 0x60
	private RenderUIToMainCam CKIDKDIHBNL; // 0x68
	private float ADAIOIKNFEB; // 0x70
	private float CHOCIMJBFIL; // 0x74
	public float CameraModeBackOffsetCoefficient; // 0x78
	public float CameraModeHeightOffset; // 0x7C
	private bool EEIJMCJLFEN; // 0x80
	private int IKKHHJJIFIH; // 0x84
	private bool MFMEMGOEOKE; // 0x88
	private CameraControllerManager.KKDFBKGKJCE IPJBAHBFNIO; // 0x90

	// Properties
	public Camera HDHKFAEKIMK { get; }

	// Methods

	// RVA: 0x5E036C4 Offset: 0x5E036C4 VA: 0x5E036C4
	public Camera get_GameCamera() { }

	// RVA: 0x5E0371C Offset: 0x5E0371C VA: 0x5E0371C
	public void SetFarClipPlane(float JDKEGCGPKBF) { }

	// RVA: 0x5E03814 Offset: 0x5E03814 VA: 0x5E03814
	public void ReSetFarClipPlane() { }

	// RVA: 0x5E038E0 Offset: 0x5E038E0 VA: 0x5E038E0
	public void SetFov(float NPBJILOJNCK) { }

	// RVA: 0x5E039E0 Offset: 0x5E039E0 VA: 0x5E039E0
	public void ReSetFov() { }

	// RVA: 0x5E03AB4 Offset: 0x5E03AB4 VA: 0x5E03AB4
	public void SetlayerCullDistances(int GMNFOKAPAHO, float HECJGGPBDDJ) { }

	// RVA: 0x5E03BF4 Offset: 0x5E03BF4 VA: 0x5E03BF4
	public void SetlayerCullDistancesByName(string EFPHEEFMLCC, float HECJGGPBDDJ) { }

	// RVA: 0x5E03C84 Offset: 0x5E03C84 VA: 0x5E03C84
	public static bool IsUGCCareType(CameraControllerManager.NOPKFODNAFE NFGODEOKJDM) { }

	// RVA: 0x5E03CF0 Offset: 0x5E03CF0 VA: 0x5E03CF0
	public static bool ShouldDegradeUGCFirstPersonModelInVehicle(Player EBJFCDMDKEM) { }

	// RVA: 0x5E03E10 Offset: 0x5E03E10 VA: 0x5E03E10
	private void Awake() { }

	// RVA: 0x5E0594C Offset: 0x5E0594C VA: 0x5E0594C
	public bool SetCustomCullingMask(int DCIDHJKJNJL) { }

	// RVA: 0x5E05B4C Offset: 0x5E05B4C VA: 0x5E05B4C
	public void RestoreCullingMask() { }

	// RVA: 0x5E054FC Offset: 0x5E054FC VA: 0x5E054FC
	private void CIKJOHHGHAK() { }

	[IDTag(1)]
	// RVA: 0x5E05CC0 Offset: 0x5E05CC0 VA: 0x5E05CC0
	private void HNIJHANKOIN() { }

	[IDTag(0)]
	// RVA: 0x5E05D24 Offset: 0x5E05D24 VA: 0x5E05D24
	private void HNIJHANKOIN(bool BHALEMFNGJN) { }

	// RVA: 0x5E05F54 Offset: 0x5E05F54 VA: 0x5E05F54
	private void IBBGOCPNHNL(bool OCGPBOOMGCP) { }

	// RVA: 0x5E06048 Offset: 0x5E06048 VA: 0x5E06048
	private void LOMOOACPFHF(bool IGBGGKFDCAI) { }

	// RVA: 0x5E060B8 Offset: 0x5E060B8 VA: 0x5E060B8
	private void OnDestroy() { }

	// RVA: 0x5E05194 Offset: 0x5E05194 VA: 0x5E05194
	private void IPJIEIOCKHF() { }

	// RVA: 0x5E06440 Offset: 0x5E06440 VA: 0x5E06440
	public void OpenEndSwtichSkydiving(Vector3 KKHOIHAMJDL, Quaternion GEHPBFPCCHP) { }

	// RVA: 0x5E06820 Offset: 0x5E06820 VA: 0x5E06820
	public void Shutdown() { }

	// RVA: 0x5E068E0 Offset: 0x5E068E0 VA: 0x5E068E0
	public void RegistCameraChangedCallBack(CameraControllerManager.FDIBOOHGDNL LPGMGICHIEP) { }

	// RVA: 0x5E069D4 Offset: 0x5E069D4 VA: 0x5E069D4
	public void UnRegistCameraChangedCallBack(CameraControllerManager.FDIBOOHGDNL LPGMGICHIEP) { }

	// RVA: 0x5E06AC8 Offset: 0x5E06AC8 VA: 0x5E06AC8
	private CameraControllerManager.NOPKFODNAFE BDDLPDCPLPK(CameraControllerManager.NOPKFODNAFE FEDOHDBABEP, ref JOOIOMGCLOO PJEPCEEOPMK) { }

	// RVA: 0x5E07310 Offset: 0x5E07310 VA: 0x5E07310
	public bool IsCurExclusiveCameraController() { }

	// RVA: 0x5E07368 Offset: 0x5E07368 VA: 0x5E07368
	public void UnloadCurExclusiveCamera(CameraControllerManager.NOPKFODNAFE FEDOHDBABEP) { }

	// RVA: 0x5E073F0 Offset: 0x5E073F0 VA: 0x5E073F0
	public void ChangeCameraToPrevious() { }

	// RVA: 0x5E074E4 Offset: 0x5E074E4 VA: 0x5E074E4
	public void ChangeCameraToFollow(bool DMMNPEDMKHC = false, Player EBJFCDMDKEM, bool IAMENMONCDO = false, bool CDNFBMPMPGA = false) { }

	// RVA: 0x5E048A0 Offset: 0x5E048A0 VA: 0x5E048A0
	public void ChangeCamera(CameraControllerManager.NOPKFODNAFE FEDOHDBABEP, bool DMMNPEDMKHC = false, JOOIOMGCLOO MPEDMJNKNLN, bool IAMENMONCDO = false, bool MDFLEGEFNMC = false) { }

	// RVA: 0x5E07760 Offset: 0x5E07760 VA: 0x5E07760
	public void ClearCurrentTargetEntity() { }

	// RVA: 0x5E077F4 Offset: 0x5E077F4 VA: 0x5E077F4
	public void ClearAllTargetEntity() { }

	// RVA: 0x5E07920 Offset: 0x5E07920 VA: 0x5E07920
	public void ClearTargetEntity(JOOIOMGCLOO PJEPCEEOPMK) { }

	// RVA: 0x5E07AB8 Offset: 0x5E07AB8 VA: 0x5E07AB8
	public void SetCurrentTargetEntity(JOOIOMGCLOO PJEPCEEOPMK) { }

	// RVA: -1 Offset: -1
	public T GetCameraController<T>(CameraControllerManager.NOPKFODNAFE PLGBHBPBINH) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78E9854 Offset: 0x78E9854 VA: 0x78E9854
	|-CameraControllerManager.GetCameraController<object>
	*/

	// RVA: 0x5E07280 Offset: 0x5E07280 VA: 0x5E07280
	public CameraControllerBase CurrentCameraController() { }

	// RVA: 0x5E07B5C Offset: 0x5E07B5C VA: 0x5E07B5C
	public void ShowRebornModeBlackWhiteEffect() { }

	// RVA: 0x5E0760C Offset: 0x5E0760C VA: 0x5E0760C
	public void StopRebornModeBlackWhiteEffect() { }

	// RVA: -1 Offset: -1
	private void AAKJAAHGIAH<T>(CameraControllerManager.NOPKFODNAFE PLGBHBPBINH) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78E96D8 Offset: 0x78E96D8 VA: 0x78E96D8
	|-CameraControllerManager.AAKJAAHGIAH<object>
	*/

	// RVA: 0x5E07DF4 Offset: 0x5E07DF4 VA: 0x5E07DF4
	public CameraControllerManager.NOPKFODNAFE GetCurrentECameraControllerType() { }

	// RVA: 0x5E07E4C Offset: 0x5E07E4C VA: 0x5E07E4C
	public CameraControllerManager.NOPKFODNAFE GetPreviousECameraControllerType() { }

	// RVA: 0x5E032E8 Offset: 0x5E032E8 VA: 0x5E032E8
	public void OnCameraUpdated() { }

	// RVA: 0x5E07EA4 Offset: 0x5E07EA4 VA: 0x5E07EA4
	public void CopyPostEffectToCamera(Camera AIBFFBBDMFG) { }

	// RVA: 0x5E08164 Offset: 0x5E08164 VA: 0x5E08164
	public bool IsLookDownCtrlMode() { }

	// RVA: 0x5E081C4 Offset: 0x5E081C4 VA: 0x5E081C4
	public bool IsTwoDimensionCtrlMode() { }

	// RVA: 0x5E08224 Offset: 0x5E08224 VA: 0x5E08224
	public void CacheServerCameraTransition(string GFHCKJJNHMI, int HBALHMPEFPG, float DOAJHOHLCFD) { }

	// RVA: 0x5E0831C Offset: 0x5E0831C VA: 0x5E0831C
	public CameraControllerManager.KKDFBKGKJCE GetCameraTransition() { }

	// RVA: 0x5E08464 Offset: 0x5E08464 VA: 0x5E08464
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum NOPKFODNAFE // TypeDefIndex: 34283
{

	// Fields
	public int value__; // 0x0
	public const CameraControllerManager.NOPKFODNAFE Follow = 0;
	public const CameraControllerManager.NOPKFODNAFE VehicleDriver = 1;
	public const CameraControllerManager.NOPKFODNAFE VehiclePassenger = 2;
	public const CameraControllerManager.NOPKFODNAFE Skydiving = 3;
	public const CameraControllerManager.NOPKFODNAFE Death = 4;
	public const CameraControllerManager.NOPKFODNAFE Free = 5;
	public const CameraControllerManager.NOPKFODNAFE PendingRevive = 6;
	public const CameraControllerManager.NOPKFODNAFE Opening = 7;
	public const CameraControllerManager.NOPKFODNAFE NewDeath = 8;
	public const CameraControllerManager.NOPKFODNAFE FerrisWheel = 9;
	public const CameraControllerManager.NOPKFODNAFE SceneEdit = 10;
	public const CameraControllerManager.NOPKFODNAFE FreeFollow = 11;
	public const CameraControllerManager.NOPKFODNAFE LudoGame = 12;
	public const CameraControllerManager.NOPKFODNAFE UGCThirdPerson = 13;
	public const CameraControllerManager.NOPKFODNAFE UGCFirstPerson = 14;
	public const CameraControllerManager.NOPKFODNAFE UGCLookDown = 15;
	public const CameraControllerManager.NOPKFODNAFE UGCTwoDimension = 16;
	public const CameraControllerManager.NOPKFODNAFE UGCPerformance = 17;
	public const CameraControllerManager.NOPKFODNAFE UGCFree = 18;
	public const CameraControllerManager.NOPKFODNAFE ExecutionSkill = 19;
	public const CameraControllerManager.NOPKFODNAFE UGCObserver = 20;
	public const CameraControllerManager.NOPKFODNAFE UGCFirstPersonModel = 21;
	public const CameraControllerManager.NOPKFODNAFE SuperEmote = 22;
	public const CameraControllerManager.NOPKFODNAFE ForceTutorial = 23;
	public const CameraControllerManager.NOPKFODNAFE Scout = 24;
	public const CameraControllerManager.NOPKFODNAFE CameraModePhotoTemplate = 25;
	public const CameraControllerManager.NOPKFODNAFE UGCBasicCamera = 26;
	public const CameraControllerManager.NOPKFODNAFE CameraModeVideoTemplate = 27;
	public const CameraControllerManager.NOPKFODNAFE ActiveSkill = 28;
	public const CameraControllerManager.NOPKFODNAFE FreeView = 29;
	public const CameraControllerManager.NOPKFODNAFE ReplayTraceKill = 30;
	public const CameraControllerManager.NOPKFODNAFE CubicMap = 31;
	public const CameraControllerManager.NOPKFODNAFE FollowEmote = 32;
	public const CameraControllerManager.NOPKFODNAFE EmoteWithCameraAnim = 33;
	public const CameraControllerManager.NOPKFODNAFE FinalShot = 34;
	public const CameraControllerManager.NOPKFODNAFE ConstrainedFree = 35;
	public const CameraControllerManager.NOPKFODNAFE BlackHole = 36;
	public const CameraControllerManager.NOPKFODNAFE JSGhost = 37;
	public const CameraControllerManager.NOPKFODNAFE NB = 38;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class FDIBOOHGDNL : MulticastDelegate // TypeDefIndex: 34284
{

	// Methods

	// RVA: 0x5E084F8 Offset: 0x5E084F8 VA: 0x5E084F8
	public void .ctor(object BOAAMDCEEAH, IntPtr PLKJLLFMOCH) { }

	// RVA: 0x5E0859C Offset: 0x5E0859C VA: 0x5E0859C Slot: 13
	public virtual void Invoke(int GICBJMPPGGN, int HMAGJFCHFHG);

	// RVA: 0x5E085B0 Offset: 0x5E085B0 VA: 0x5E085B0 Slot: 14
	public virtual IAsyncResult BeginInvoke(int GICBJMPPGGN, int HMAGJFCHFHG, AsyncCallback PKDILIFGKIM, object BOAAMDCEEAH);

	// RVA: 0x5E0867C Offset: 0x5E0867C VA: 0x5E0867C Slot: 15
	public virtual void EndInvoke(IAsyncResult CNHKMMFNBJG);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class KKDFBKGKJCE // TypeDefIndex: 34285
{

	// Fields
	public string ILDBOMMKFKA; // 0x10
	public int MJKMFJEKOHO; // 0x18
	public float GIPLGABDJMG; // 0x1C

	// Methods

	// RVA: 0x5E083A4 Offset: 0x5E083A4 VA: 0x5E083A4
	public CameraControllerManager.KKDFBKGKJCE PDHFAFJEDID() { }

	// RVA: 0x5E08314 Offset: 0x5E08314 VA: 0x5E08314
	public void .ctor() { }
}
