// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
internal class Flight : MonoBehaviour // TypeDefIndex: 36346
{

	// Fields
	public GameObject m_HighSpeedEffect; // 0x20
	public GameObject m_MidSpeedEffect; // 0x28
	public GameObject m_LowSpeedEffect; // 0x30
	private AudioResource DEHBOHDPCLF; // 0x38
	private AudioResource NHKKDPKHHPO; // 0x40
	private ResourceID NBLOMDKIJBC; // 0x48
	private GEPDBNGOMHI DOFGHBOADHO; // 0x4C
	private float GGJNGPNPKBH; // 0x50
	private const float HBAOHLJGDDA = 0.1;
	private bool BHGLCOPCGNA; // 0x54
	public Animator m_Animator; // 0x58
	public Animator m_EffectAnimator; // 0x60
	public List<Animator> m_AppendEffectAnimatorList; // 0x68
	public KJKGOBJGPPO AnimaitonType; // 0x70
	public Transform m_PlayerSeat; // 0x78
	private string LIABKOFCPDD; // 0x80
	public bool HasFastDownToDownState; // 0x88
	private List<Renderer> JFGCHNKHBGG; // 0x90

	// Methods

	// RVA: 0x670AA1C Offset: 0x670AA1C VA: 0x670AA1C
	private void Awake() { }

	// RVA: 0x670AB34 Offset: 0x670AB34 VA: 0x670AB34
	public void SetHorizontalSpeed(float KJFCIJHFHHM) { }

	// RVA: 0x670ADA8 Offset: 0x670ADA8 VA: 0x670ADA8
	public void SetSkyStatus(GEPDBNGOMHI IKHELBEPIFH) { }

	// RVA: 0x670AE0C Offset: 0x670AE0C VA: 0x670AE0C
	public void PlayStartFlightSkyDiving(bool LJOCLJKHLNJ) { }

	// RVA: 0x670B35C Offset: 0x670B35C VA: 0x670B35C
	public void SetFlightLevelSoundRes(ResourceID EHBKBECLDFJ) { }

	// RVA: 0x670B3BC Offset: 0x670B3BC VA: 0x670B3BC
	public void PlayFlightLevelSoundID(ResourceID EHBKBECLDFJ) { }

	// RVA: 0x670AFEC Offset: 0x670AFEC VA: 0x670AFEC
	public void StopFlightLevelSoundID() { }

	// RVA: 0x670B498 Offset: 0x670B498 VA: 0x670B498
	public void PlayFlightSkyDivingLoopSound(ResourceID FKBFGCNKAPN) { }

	// RVA: 0x670B57C Offset: 0x670B57C VA: 0x670B57C
	public void StopFlightSkyDivingLoopSound() { }

	// RVA: 0x670B650 Offset: 0x670B650 VA: 0x670B650
	public void PlayStartFlightParachuting(bool HALKDMDHLBC) { }

	// RVA: 0x670B87C Offset: 0x670B87C VA: 0x670B87C
	public void PlayStartSkyDriving(bool HALKDMDHLBC, bool DOPJPCIKLMO = false) { }

	// RVA: 0x670BB30 Offset: 0x670BB30 VA: 0x670BB30
	public void SetSkydivingSpeed(float EKFGEDMEMIF) { }

	// RVA: 0x670BC68 Offset: 0x670BC68 VA: 0x670BC68
	public void SetSkysurfingSpeed(float EKFGEDMEMIF) { }

	// RVA: 0x670ABD8 Offset: 0x670ABD8 VA: 0x670ABD8
	public void UpdateEffect() { }

	// RVA: 0x670B0C0 Offset: 0x670B0C0 VA: 0x670B0C0
	public void AppendAnimSetTrigger(string AJMECPJJKMB, bool AGIPHBLKBKN = false) { }

	// RVA: 0x670BDA0 Offset: 0x670BDA0 VA: 0x670BDA0
	public void SetVisible(bool PKDCMPPAHPC) { }

	// RVA: 0x670C008 Offset: 0x670C008 VA: 0x670C008
	public Transform GetPlayerSeat() { }

	// RVA: 0x670C0D8 Offset: 0x670C0D8 VA: 0x670C0D8
	public void PlayOpeningAnim() { }

	// RVA: 0x670C284 Offset: 0x670C284 VA: 0x670C284
	public void PlayLandAnimEffect() { }

	// RVA: 0x670C3F8 Offset: 0x670C3F8 VA: 0x670C3F8
	public void PlayFlightLevel() { }

	// RVA: 0x670C61C Offset: 0x670C61C VA: 0x670C61C
	public void .ctor() { }
}
