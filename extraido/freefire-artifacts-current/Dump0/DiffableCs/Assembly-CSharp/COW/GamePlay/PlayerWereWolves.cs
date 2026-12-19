// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
internal class PlayerWereWolves : PlayerNetwork, JOOIOMGCLOO // TypeDefIndex: 37017
{

	// Fields
	private PlayerNameIcon PIFEOFJHOJE; // 0x2A70
	private GameObject BGAGIFNFBAP; // 0x2A78
	private bool NMKKEPFBFDG; // 0x2A80
	private bool FFIIDCOFPMF; // 0x2A81
	private string LHEOODIOCEF; // 0x2A88
	private string LKLLGBEPPAP; // 0x2A90
	private string GFBEKOAEDGK; // 0x2A98
	private string BBLMEJKOEOP; // 0x2AA0
	protected const uint HBDBFILONAC = 1;
	protected const uint GEDDBFADBAG = 2;
	protected BitArrayBoolean ODNNMHPJIAJ; // 0x2AA8
	public const uint ISInFreeze_Task = 1;
	public const uint ISInFreeze_Phase = 2;
	protected BitArrayBoolean IIOHMBANINO; // 0x2AB0
	private bool FBDKHPKCDFB; // 0x2AB8
	private bool JPGBOJKBIAB; // 0x2AB9
	private bool CCAJPNKHKOL; // 0x2ABA
	private FogMode EOBFGHBAFEN; // 0x2ABC
	private Color JLOIMAKOHGG; // 0x2AC0
	private float GHLLPILKDFK; // 0x2AD0
	private float EBKPJCJIBNK; // 0x2AD4
	private GameObject COIPAIEBAEG; // 0x2AD8

	// Properties
	public PIMLMPFHFNI OEAOLPFKNIB { get; }
	public bool BOPDPNMFLKG { get; }
	public bool MGGJOOBMILN { get; }
	public int MEGFKNPHLMI { get; }
	public bool POGLOGGGFNB { get; }
	public bool LPCNLDCECDC { get; }
	public bool MKOKOFBEOGE { get; }
	public Transform LBCJMMLBMFF { get; }
	private WereWolvesRolePawn KIDMMDBBKKJ { get; }

	// Methods

	// RVA: 0x6A6024C Offset: 0x6A6024C VA: 0x6A6024C
	public PIMLMPFHFNI get_WerewolfRole() { }

	// RVA: 0x6A6035C Offset: 0x6A6035C VA: 0x6A6035C
	public bool get_IsWolf() { }

	// RVA: 0x6A603D0 Offset: 0x6A603D0 VA: 0x6A603D0
	public bool get_IsDead() { }

	// RVA: 0x6A6045C Offset: 0x6A6045C VA: 0x6A6045C
	public int get_ColorIndex() { }

	// RVA: 0x6A6056C Offset: 0x6A6056C VA: 0x6A6056C
	public bool get_InBunker() { }

	// RVA: 0x6A60680 Offset: 0x6A60680 VA: 0x6A60680
	public bool get_IsUsedVoteDesk() { }

	// RVA: 0x6A60794 Offset: 0x6A60794 VA: 0x6A60794
	public bool get_IsPredictedInLocalClient() { }

	// RVA: 0x6A607F8 Offset: 0x6A607F8 VA: 0x6A607F8
	public Transform get_BipBoneTransform() { }

	// RVA: 0x6A60B00 Offset: 0x6A60B00 VA: 0x6A60B00 Slot: 151
	public override void InitProperties(object EGEPLMNGINJ, bool DPHCPJEFIGD = true) { }

	// RVA: 0x6A60B90 Offset: 0x6A60B90 VA: 0x6A60B90
	private void JDNLLDNLPLN() { }

	// RVA: 0x6A60EA8 Offset: 0x6A60EA8 VA: 0x6A60EA8 Slot: 34
	protected override void OnUserDefineReplicationInfo() { }

	// RVA: 0x6A614D0 Offset: 0x6A614D0 VA: 0x6A614D0
	private void MGLJNPDCCOM(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x6A617A0 Offset: 0x6A617A0 VA: 0x6A617A0
	private void LGDMJHEIJMO() { }

	// RVA: 0x6A620F4 Offset: 0x6A620F4 VA: 0x6A620F4
	private void DIKFBMAJPEO() { }

	// RVA: 0x6A61C18 Offset: 0x6A61C18 VA: 0x6A61C18
	private void BNKCMAFGBJH(PIMLMPFHFNI GNDDFKJNPHM) { }

	// RVA: 0x6A621CC Offset: 0x6A621CC VA: 0x6A621CC
	private void PHLIFHJAAIF() { }

	// RVA: 0x6A62518 Offset: 0x6A62518 VA: 0x6A62518
	private void CAIEIOHLOIF(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x6A6263C Offset: 0x6A6263C VA: 0x6A6263C
	public void ChangeRoleByColorIndex() { }

	// RVA: 0x6A62DD8 Offset: 0x6A62DD8 VA: 0x6A62DD8 Slot: 308
	public override void ChangeFog(bool JMBIHKHIHFF) { }

	// RVA: 0x6A62F44 Offset: 0x6A62F44 VA: 0x6A62F44 Slot: 299
	public override bool IsIgonreWeaponFireControl() { }

	// RVA: 0x6A62450 Offset: 0x6A62450 VA: 0x6A62450
	public void SetRoleVisible(uint GCDNEOOIDCF, bool NKBOJPGJGDG) { }

	// RVA: 0x6A62AB4 Offset: 0x6A62AB4 VA: 0x6A62AB4
	public void RrefreshRoleVisible() { }

	// RVA: 0x6A62FA4 Offset: 0x6A62FA4 VA: 0x6A62FA4
	public void OnKillCDEndTimeCome(int AFLOKFJINHC, int PJNPMDCNNCA) { }

	// RVA: 0x6A630B4 Offset: 0x6A630B4 VA: 0x6A630B4
	public void OnPredictToolEndTimeCome(int AFLOKFJINHC, int PJNPMDCNNCA) { }

	// RVA: 0x6A631B4 Offset: 0x6A631B4 VA: 0x6A631B4
	private void OAKODNOMMMF(bool AFLOKFJINHC, bool PJNPMDCNNCA) { }

	// RVA: 0x6A63390 Offset: 0x6A63390 VA: 0x6A63390
	private void FCBCFDDHKAD(bool AFLOKFJINHC, bool PJNPMDCNNCA) { }

	// RVA: 0x6A634CC Offset: 0x6A634CC VA: 0x6A634CC
	private void DFFOIHGLKIN(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x6A635AC Offset: 0x6A635AC VA: 0x6A635AC Slot: 381
	protected override void IPABMIEOHLC(int AFLOKFJINHC, int PJNPMDCNNCA) { }

	// RVA: 0x6A63768 Offset: 0x6A63768 VA: 0x6A63768 Slot: 275
	public override Vector3 GetCameraTrackableEntityTopPosition() { }

	// RVA: 0x6A639F8 Offset: 0x6A639F8 VA: 0x6A639F8
	public void SetRoleInFreeze(uint GCDNEOOIDCF, bool COCONACLHJC) { }

	// RVA: 0x6A63AE4 Offset: 0x6A63AE4 VA: 0x6A63AE4
	public void SetIsPredictedInLocalClient() { }

	// RVA: 0x6A63C20 Offset: 0x6A63C20 VA: 0x6A63C20 Slot: 172
	protected override bool PBOBHNKLOEF() { }

	// RVA: 0x6A60A38 Offset: 0x6A60A38 VA: 0x6A60A38
	private WereWolvesRolePawn FDIFDLKFNPA() { }

	// RVA: 0x6A63C80 Offset: 0x6A63C80 VA: 0x6A63C80 Slot: 167
	public override void UpdateBehavior(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x6A63D10 Offset: 0x6A63D10 VA: 0x6A63D10
	public void UpdateRolePhysicAnim() { }

	// RVA: 0x6A64304 Offset: 0x6A64304 VA: 0x6A64304
	private void DIHIDIPEBMN() { }

	// RVA: 0x6A64420 Offset: 0x6A64420 VA: 0x6A64420 Slot: 304
	public override bool IsIgnorePlayerAudioComponent() { }

	// RVA: 0x6A64480 Offset: 0x6A64480 VA: 0x6A64480
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x6A64570 Offset: 0x6A64570 VA: 0x6A64570
	private void GGAIAGHCOFJ() { }

	// RVA: 0x6A6457C Offset: 0x6A6457C VA: 0x6A6457C
	public void <>iFixBaseProxy_InitProperties(object P0, bool P1) { }

	// RVA: 0x6A64584 Offset: 0x6A64584 VA: 0x6A64584
	public void <>iFixBaseProxy_OnUserDefineReplicationInfo() { }

	// RVA: 0x6A6458C Offset: 0x6A6458C VA: 0x6A6458C
	public void <>iFixBaseProxy_ChangeFog(bool P0) { }

	// RVA: 0x6A64594 Offset: 0x6A64594 VA: 0x6A64594
	public bool <>iFixBaseProxy_IsIgonreWeaponFireControl() { }

	// RVA: 0x6A6459C Offset: 0x6A6459C VA: 0x6A6459C
	public void <>iFixBaseProxy_IPABMIEOHLC(int P0, int P1) { }

	// RVA: 0x6A645A4 Offset: 0x6A645A4 VA: 0x6A645A4
	public Vector3 <>iFixBaseProxy_GetCameraTrackableEntityTopPosition() { }

	// RVA: 0x6A645AC Offset: 0x6A645AC VA: 0x6A645AC
	public bool <>iFixBaseProxy_PBOBHNKLOEF() { }

	// RVA: 0x6A645B4 Offset: 0x6A645B4 VA: 0x6A645B4
	public void <>iFixBaseProxy_UpdateBehavior(float P0, float P1) { }

	// RVA: 0x6A645BC Offset: 0x6A645BC VA: 0x6A645BC
	public bool <>iFixBaseProxy_IsIgnorePlayerAudioComponent() { }
}
