// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
internal class AirTransporter : Entity, JOOIOMGCLOO // TypeDefIndex: 36323
{

	// Fields
	public Transform m_PassengerContainer; // 0x68
	public Transform[] m_FlightPos; // 0x70
	public Transform m_Model; // 0x78
	public bool UseAnimationA; // 0x80
	public GameObject DynamicLoadedNodeRoot; // 0x88
	public string CustomizedSFXEngine; // 0x90
	public bool DisableDefaultAirplaneVFX; // 0x98
	private AirtransportParams AFPBNEEOPDP; // 0xA0
	private float IBAFKDHNKCG; // 0xA8
	private Vector3 KBMMKFFHEKJ; // 0xAC
	private GameObject HJKHNNFCOJH; // 0xB8
	private uint KAKEGJJHGBB; // 0xC0
	private Transform MEGBMBJCEHG; // 0xC8
	private PostEffectManager GCFHDLBGHPN; // 0xD0
	private bool JCGMDKILMMI; // 0xD8
	private GameObject DADBFHLKMPG; // 0xE0
	private VisualInstanceHolder IFEDKFOKIJC; // 0xE8
	private bool ODMJFBENBPE; // 0xF0
	private bool IEAMLCNALBN; // 0xF1
	private HashSet<HMGPJFPFGNN> JCEBJHEJMJO; // 0xF8
	private float GFJPKMJDICN; // 0x100
	private float FGDBHOKOMIA; // 0x104
	private bool PFJDLEAPHOL; // 0x108
	private bool JHGHFOPLNGP; // 0x109
	private VisualInstanceHolder DAOCBIFFIPP; // 0x110
	private uint ODEDOCBMMON; // 0x118
	private float EIAGGIJEHOC; // 0x11C
	private float IGCBDJJAPLP; // 0x120
	private VisualInstanceHolder GJDFKFIHKJF; // 0x128
	private VisualInstanceHolder KIFEOALNKGE; // 0x130
	private BoneNameRefManager ODCONFJNDDK; // 0x138
	private AirTransporter.AirTransTweenRotation AAJIGBDJHAJ; // 0x140
	private NBOrangeFoxAirTransporterAnim IGDFOAGLJMA; // 0x148
	private bool LIAAENOMDAN; // 0x150

	// Methods

	// RVA: 0x66E0AB8 Offset: 0x66E0AB8 VA: 0x66E0AB8 Slot: 19
	protected override void OnAwake() { }

	// RVA: 0x66E0C70 Offset: 0x66E0C70 VA: 0x66E0C70 Slot: 24
	protected override void OnOnDestroy() { }

	// RVA: 0x66E1298 Offset: 0x66E1298 VA: 0x66E1298
	private void IKCLBDGLPNE() { }

	// RVA: 0x66E1368 Offset: 0x66E1368 VA: 0x66E1368 Slot: 34
	public Vector3 GetCameraTrackableEntityPosition() { }

	// RVA: 0x66E145C Offset: 0x66E145C VA: 0x66E145C Slot: 35
	public Vector3 GetCameraTrackableEntityTopPosition() { }

	// RVA: 0x66E14D8 Offset: 0x66E14D8 VA: 0x66E14D8 Slot: 36
	public Quaternion GetCameraTrackableEntityAimRotation() { }

	// RVA: 0x66E1554 Offset: 0x66E1554 VA: 0x66E1554 Slot: 37
	public Transform GetCameraTrackableEntityTransfrom() { }

	// RVA: 0x66E15C4 Offset: 0x66E15C4 VA: 0x66E15C4 Slot: 38
	public bool IsCameraTrackableEntityAlive() { }

	// RVA: 0x66E1624 Offset: 0x66E1624 VA: 0x66E1624
	public void SetAirPlaneSkinned(bool LPKBBOMENNG) { }

	// RVA: 0x66E1684 Offset: 0x66E1684 VA: 0x66E1684
	public void SelectAirline(AirtransportParams GMJMEEEEFPO) { }

	[IDTag(0)]
	// RVA: 0x66E1C0C Offset: 0x66E1C0C VA: 0x66E1C0C
	public void SetOnBoard(Transform GMDLNNBJEIN) { }

	[IDTag(1)]
	// RVA: 0x66E1DFC Offset: 0x66E1DFC VA: 0x66E1DFC
	public void SetOnBoard(Player GMDLNNBJEIN) { }

	// RVA: 0x66E2B78 Offset: 0x66E2B78 VA: 0x66E2B78
	public void RefreshTeamFlightOnBoardPosition(PreviewTeamFlightView APKDHKMCGAC, int MDJNKAJHGPM = 0) { }

	// RVA: 0x66E2E90 Offset: 0x66E2E90 VA: 0x66E2E90
	public void SetOffBoard(Transform GMDLNNBJEIN) { }

	// RVA: 0x66E2FC8 Offset: 0x66E2FC8 VA: 0x66E2FC8
	public void TryGetOffBoard(Transform GMDLNNBJEIN) { }

	// RVA: 0x66E30C8 Offset: 0x66E30C8 VA: 0x66E30C8
	public void CancelDestroyAirtransportDelayCall() { }

	// RVA: 0x66E317C Offset: 0x66E317C VA: 0x66E317C
	private void FAAMIMCGIMB(float JGPEBEGNBGC) { }

	// RVA: 0x66E0FE8 Offset: 0x66E0FE8 VA: 0x66E0FE8
	private void JCBBJECMFOD() { }

	// RVA: 0x66E356C Offset: 0x66E356C VA: 0x66E356C
	private void DGIIDEMMPJG(float JGPEBEGNBGC) { }

	// RVA: 0x66E1068 Offset: 0x66E1068 VA: 0x66E1068
	private void BLIGFAMNIHC() { }

	// RVA: 0x66E3804 Offset: 0x66E3804 VA: 0x66E3804 Slot: 25
	public override void OnFixedUpdate(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x66E467C Offset: 0x66E467C VA: 0x66E467C
	public Vector3 GetMovingVector() { }

	// RVA: 0x66E451C Offset: 0x66E451C VA: 0x66E451C
	private void NLDPNCNHNLM() { }

	// RVA: 0x66E46E4 Offset: 0x66E46E4 VA: 0x66E46E4
	public bool IsInSuggestJumpRatio() { }

	// RVA: 0x66E4840 Offset: 0x66E4840 VA: 0x66E4840
	public bool IsOverSuggestJumpRatio() { }

	// RVA: 0x66E48F0 Offset: 0x66E48F0 VA: 0x66E48F0
	public void UpdateSuggestJumpRatio(Vector3 MPKALDMNMBI) { }

	// RVA: 0x66E43D8 Offset: 0x66E43D8 VA: 0x66E43D8
	public bool IsForceToJump(HMGPJFPFGNN MLEMDLEGAFG) { }

	[IDTag(0)]
	// RVA: 0x66E4B80 Offset: 0x66E4B80 VA: 0x66E4B80
	public bool CanJump() { }

	// RVA: 0x66E42D8 Offset: 0x66E42D8 VA: 0x66E42D8
	private void HIAALEFJNEI() { }

	[IDTag(1)]
	// RVA: 0x66E4C60 Offset: 0x66E4C60 VA: 0x66E4C60
	public bool CanJump(float BBPCBKGLLGJ) { }

	// RVA: 0x66E47E8 Offset: 0x66E47E8 VA: 0x66E47E8
	public float CurRatio() { }

	// RVA: 0x66E4CDC Offset: 0x66E4CDC VA: 0x66E4CDC
	public AirtransportParams GetParam() { }

	// RVA: 0x66E4D34 Offset: 0x66E4D34 VA: 0x66E4D34
	public void OnOpeningStart() { }

	// RVA: 0x66E5360 Offset: 0x66E5360 VA: 0x66E5360
	public void OnOpeningEnd() { }

	// RVA: 0x66E51A4 Offset: 0x66E51A4 VA: 0x66E51A4
	private void FJDOENJAHIO(bool OCGPBOOMGCP) { }

	// RVA: 0x66E55DC Offset: 0x66E55DC VA: 0x66E55DC
	public void FlightAnimSetGameCameraActive(bool OCGPBOOMGCP) { }

	// RVA: 0x66E348C Offset: 0x66E348C VA: 0x66E348C
	private bool ADGBAMDMGPC() { }

	// RVA: 0x66E18A8 Offset: 0x66E18A8 VA: 0x66E18A8
	public void RefreshBaseVFX() { }

	// RVA: 0x66E1228 Offset: 0x66E1228 VA: 0x66E1228
	public void TryReleaseBaseVFX() { }

	// RVA: 0x66E5648 Offset: 0x66E5648 VA: 0x66E5648
	public void PlayAdditionalVFX(ResourceID BPKHAGEHPGH) { }

	// RVA: 0x66E5990 Offset: 0x66E5990 VA: 0x66E5990
	private void IPNLGDPCHIM(GameObject NKIMHOHELFB) { }

	// RVA: 0x66E1128 Offset: 0x66E1128 VA: 0x66E1128
	public void TryReleaseAdditionalVFX() { }

	// RVA: 0x66E0EE8 Offset: 0x66E0EE8 VA: 0x66E0EE8
	private void HMIDGBLFHBG() { }

	// RVA: 0x66E5BB0 Offset: 0x66E5BB0 VA: 0x66E5BB0
	private void GKKGHNPDMNM(uint BHALEMFNGJN) { }

	// RVA: 0x66E63D4 Offset: 0x66E63D4 VA: 0x66E63D4
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x66E6494 Offset: 0x66E6494 VA: 0x66E6494
	private void INHEBADMBLB() { }

	// RVA: 0x66E6520 Offset: 0x66E6520 VA: 0x66E6520
	public void <>iFixBaseProxy_OnAwake() { }

	// RVA: 0x66E6528 Offset: 0x66E6528 VA: 0x66E6528
	public void <>iFixBaseProxy_OnOnDestroy() { }

	// RVA: 0x66E6530 Offset: 0x66E6530 VA: 0x66E6530
	public void <>iFixBaseProxy_OnFixedUpdate(float P0, float P1) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class DMEBNLLLDCD : VisualInstanceHolder // TypeDefIndex: 36321
{

	// Methods

	// RVA: 0x66FE2DC Offset: 0x66FE2DC VA: 0x66FE2DC Slot: 10
	protected override void InvokeFailedLoadCallBackForAsyncLoad() { }

	// RVA: 0x66FE340 Offset: 0x66FE340 VA: 0x66FE340
	public void .ctor() { }

	// RVA: 0x66FE348 Offset: 0x66FE348 VA: 0x66FE348
	public void <>iFixBaseProxy_InvokeFailedLoadCallBackForAsyncLoad() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class AirTransTweenRotation : UITweener // TypeDefIndex: 36322
{

	// Fields
	public Vector3 from; // 0x88
	public Vector3 to; // 0x94

	// Methods

	// RVA: 0x66FE350 Offset: 0x66FE350 VA: 0x66FE350 Slot: 5
	protected override void OnUpdate(float LLCNPEGGMLF, bool KFOEHJKIAEN) { }

	// RVA: 0x66FE434 Offset: 0x66FE434 VA: 0x66FE434
	public void .ctor() { }
}
