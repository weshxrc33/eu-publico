// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
internal class PlayerUGCCommon : PlayerNetwork, IUGCPlayer // TypeDefIndex: 37015
{

	// Properties
	public override int NMBFGPDBGJJ { get; }
	public override UGCFactionRepItem ACDAEHGNAOG { get; set; }
	public override UGCTeamRepItem HMBLBIAKGCP { get; set; }
	public override UGCCameraConfigRepItem PIJIHGIINCK { get; set; }
	public override UGCBasicCameraEntity JHIDFOJCDMN { get; set; }

	// Methods

	// RVA: 0x6A5C5D0 Offset: 0x6A5C5D0 VA: 0x6A5C5D0 Slot: 153
	protected override void BNADPKBHBPA() { }

	// RVA: 0x6A5A308 Offset: 0x6A5A308 VA: 0x6A5A308 Slot: 34
	protected override void OnUserDefineReplicationInfo() { }

	// RVA: 0x6A5C688 Offset: 0x6A5C688 VA: 0x6A5C688 Slot: 10
	public override void InitEntityInfo() { }

	// RVA: 0x6A5C6FC Offset: 0x6A5C6FC VA: 0x6A5C6FC Slot: 22
	public override void OnRecycle() { }

	// RVA: 0x6A5C77C Offset: 0x6A5C77C VA: 0x6A5C77C Slot: 179
	protected override bool ELAPMPGCJJL(FDAJGPHKDCE CCPIDIPIAJB) { }

	// RVA: 0x6A5CA20 Offset: 0x6A5CA20 VA: 0x6A5CA20 Slot: 66
	public override bool CanAssitByWeapon(Player GBPMNNACEMP, LLKBKJNHFAO GFAPOPBAAMJ) { }

	// RVA: 0x6A5CBBC Offset: 0x6A5CBBC VA: 0x6A5CBBC Slot: 297
	public override void ForceUpdateAnimatorUMAChangeCallBack(UMAData BHALEMFNGJN) { }

	// RVA: 0x6A5C24C Offset: 0x6A5C24C VA: 0x6A5C24C Slot: 26
	public override void OnUpdate(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x6A5CC40 Offset: 0x6A5CC40 VA: 0x6A5CC40 Slot: 417
	protected override void BFPDPLDLKED(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x6A5CCF0 Offset: 0x6A5CCF0 VA: 0x6A5CCF0 Slot: 62
	public override Vector3 GetAttackableCenterWS() { }

	// RVA: 0x6A5CD98 Offset: 0x6A5CD98 VA: 0x6A5CD98 Slot: 24
	protected override void OnOnDestroy() { }

	// RVA: 0x6A5CDFC Offset: 0x6A5CDFC VA: 0x6A5CDFC Slot: 422
	public override int get_UGCFactionIndex() { }

	// RVA: 0x6A5CE64 Offset: 0x6A5CE64 VA: 0x6A5CE64 Slot: 423
	public override UGCFactionRepItem get_UGCFactionEntity() { }

	// RVA: 0x6A5CECC Offset: 0x6A5CECC VA: 0x6A5CECC Slot: 424
	protected override void ENEGOLFKOHH(UGCFactionRepItem JMBIHKHIHFF) { }

	// RVA: 0x6A5CF40 Offset: 0x6A5CF40 VA: 0x6A5CF40 Slot: 425
	public override UGCTeamRepItem get_UGCTeamEntity() { }

	// RVA: 0x6A5CFA8 Offset: 0x6A5CFA8 VA: 0x6A5CFA8 Slot: 426
	protected override void GHMHLCGDJII(UGCTeamRepItem JMBIHKHIHFF) { }

	// RVA: 0x6A5D01C Offset: 0x6A5D01C VA: 0x6A5D01C Slot: 310
	public override bool IsCameraUseTargetBackOffset() { }

	// RVA: 0x6A5D0DC Offset: 0x6A5D0DC VA: 0x6A5D0DC Slot: 399
	public override void SwitchPhysXPose(JKLBHBEFFAI GEFBNGGJDEA) { }

	// RVA: 0x6A5D1F8 Offset: 0x6A5D1F8 VA: 0x6A5D1F8 Slot: 329
	public override bool CanAvatarTransform() { }

	// RVA: 0x6A5D268 Offset: 0x6A5D268 VA: 0x6A5D268 Slot: 418
	public override UGCCameraConfigRepItem get_CurrentCameraConfig() { }

	// RVA: 0x6A5D2D0 Offset: 0x6A5D2D0 VA: 0x6A5D2D0 Slot: 419
	protected override void JPOLDDCOOOG(UGCCameraConfigRepItem JMBIHKHIHFF) { }

	// RVA: 0x6A5D344 Offset: 0x6A5D344 VA: 0x6A5D344 Slot: 420
	public override UGCBasicCameraEntity get_CurrentUGCCamera() { }

	// RVA: 0x6A5D3AC Offset: 0x6A5D3AC VA: 0x6A5D3AC Slot: 421
	protected override void GKFENCGOAEH(UGCBasicCameraEntity JMBIHKHIHFF) { }

	// RVA: 0x6A5D420 Offset: 0x6A5D420 VA: 0x6A5D420 Slot: 330
	public override void OnTransformerChanged(Transform GKLCKGBNGHN) { }

	// RVA: 0x6A5D534 Offset: 0x6A5D534 VA: 0x6A5D534 Slot: 78
	public override bool CanAssistByUGC(float LLAJHDGCGFD) { }

	// RVA: 0x6A5D5C4 Offset: 0x6A5D5C4 VA: 0x6A5D5C4 Slot: 513
	public void PlayUGCEmoteClip(string ABKCKOLFEGN, bool JHOPAPNBEAG, bool PDMCKFEFHEM) { }

	// RVA: 0x6A5D65C Offset: 0x6A5D65C VA: 0x6A5D65C Slot: 514
	public void StopUGCEmoteClip() { }

	// RVA: 0x6A5D6C4 Offset: 0x6A5D6C4 VA: 0x6A5D6C4 Slot: 515
	public void PauseUGCEmoteClip() { }

	// RVA: 0x6A5D72C Offset: 0x6A5D72C VA: 0x6A5D72C Slot: 516
	public void ResumeUGCEmoteClip() { }

	// RVA: 0x6A5D794 Offset: 0x6A5D794 VA: 0x6A5D794 Slot: 517
	public void ResetUGCEmoteClip() { }

	// RVA: 0x6A5D7FC Offset: 0x6A5D7FC VA: 0x6A5D7FC Slot: 428
	public override bool ShouldHideSkins4UGC(string IMKADPMNIAO) { }

	// RVA: 0x6A5D86C Offset: 0x6A5D86C VA: 0x6A5D86C Slot: 429
	public override void UpdateWeaponSkinsMapping4UGC(List<uint> GAOLOJLOHCI) { }

	// RVA: 0x6A5D8DC Offset: 0x6A5D8DC VA: 0x6A5D8DC Slot: 431
	public override uint GetWeaponOriginalSkinID4UGC(uint DOFLFJHAKDA) { }

	// RVA: 0x6A5D94C Offset: 0x6A5D94C VA: 0x6A5D94C Slot: 432
	public override uint GetWeaponPropertySkinID4UGC(uint DOFLFJHAKDA) { }

	// RVA: 0x6A5D9BC Offset: 0x6A5D9BC VA: 0x6A5D9BC Slot: 433
	public override uint GetWeaponBuffSkinID4UGC(uint DOFLFJHAKDA) { }

	// RVA: 0x6A5DA2C Offset: 0x6A5DA2C VA: 0x6A5DA2C Slot: 434
	public override void UpdateVehicleSkinMap4UGC(List<uint> OGGOAKAIHPC) { }

	// RVA: 0x6A5DA9C Offset: 0x6A5DA9C VA: 0x6A5DA9C Slot: 430
	public override SortedList<uint, uint> GetWeaponSkinIDs4UGC() { }

	// RVA: 0x6A5C47C Offset: 0x6A5C47C VA: 0x6A5C47C
	public void .ctor() { }

	// RVA: 0x6A5DB00 Offset: 0x6A5DB00 VA: 0x6A5DB00 Slot: 510
	private GameObject COW.GamePlay.UGCRuntime.IUGCPlayer.get_gameObject() { }

	// RVA: 0x6A5DB64 Offset: 0x6A5DB64 VA: 0x6A5DB64
	public void <>iFixBaseProxy_OnUserDefineReplicationInfo() { }

	// RVA: 0x6A5DB6C Offset: 0x6A5DB6C VA: 0x6A5DB6C
	public void <>iFixBaseProxy_OnUpdate(float P0, float P1) { }

	// RVA: 0x6A5DB74 Offset: 0x6A5DB74 VA: 0x6A5DB74
	public void <>iFixBaseProxy_BNADPKBHBPA() { }

	// RVA: 0x6A5DB7C Offset: 0x6A5DB7C VA: 0x6A5DB7C
	public void <>iFixBaseProxy_InitEntityInfo() { }

	// RVA: 0x6A5DB84 Offset: 0x6A5DB84 VA: 0x6A5DB84
	public void <>iFixBaseProxy_OnRecycle() { }

	// RVA: 0x6A5DB8C Offset: 0x6A5DB8C VA: 0x6A5DB8C
	public bool <>iFixBaseProxy_ELAPMPGCJJL(FDAJGPHKDCE P0) { }

	// RVA: 0x6A5DB94 Offset: 0x6A5DB94 VA: 0x6A5DB94
	public bool <>iFixBaseProxy_CanAssitByWeapon(Player P0, LLKBKJNHFAO P1) { }

	// RVA: 0x6A5DB9C Offset: 0x6A5DB9C VA: 0x6A5DB9C
	public void <>iFixBaseProxy_ForceUpdateAnimatorUMAChangeCallBack(UMAData P0) { }

	// RVA: 0x6A5DBA4 Offset: 0x6A5DBA4 VA: 0x6A5DBA4
	public void <>iFixBaseProxy_BFPDPLDLKED(float P0, float P1) { }

	// RVA: 0x6A5DBAC Offset: 0x6A5DBAC VA: 0x6A5DBAC
	public Vector3 <>iFixBaseProxy_GetAttackableCenterWS() { }

	// RVA: 0x6A5DBB4 Offset: 0x6A5DBB4 VA: 0x6A5DBB4
	public void <>iFixBaseProxy_OnOnDestroy() { }

	// RVA: 0x6A5DBBC Offset: 0x6A5DBBC VA: 0x6A5DBBC
	public int <>iFixBaseProxy_get_UGCFactionIndex() { }

	// RVA: 0x6A5DBC4 Offset: 0x6A5DBC4 VA: 0x6A5DBC4
	public UGCFactionRepItem <>iFixBaseProxy_get_UGCFactionEntity() { }

	// RVA: 0x6A5DBCC Offset: 0x6A5DBCC VA: 0x6A5DBCC
	public void <>iFixBaseProxy_ENEGOLFKOHH(UGCFactionRepItem P0) { }

	// RVA: 0x6A5DBD4 Offset: 0x6A5DBD4 VA: 0x6A5DBD4
	public UGCTeamRepItem <>iFixBaseProxy_get_UGCTeamEntity() { }

	// RVA: 0x6A5DBDC Offset: 0x6A5DBDC VA: 0x6A5DBDC
	public void <>iFixBaseProxy_GHMHLCGDJII(UGCTeamRepItem P0) { }

	// RVA: 0x6A5DBE4 Offset: 0x6A5DBE4 VA: 0x6A5DBE4
	public bool <>iFixBaseProxy_IsCameraUseTargetBackOffset() { }

	// RVA: 0x6A5DBEC Offset: 0x6A5DBEC VA: 0x6A5DBEC
	public void <>iFixBaseProxy_SwitchPhysXPose(JKLBHBEFFAI P0) { }

	// RVA: 0x6A5DBF4 Offset: 0x6A5DBF4 VA: 0x6A5DBF4
	public bool <>iFixBaseProxy_CanAvatarTransform() { }

	// RVA: 0x6A5DBFC Offset: 0x6A5DBFC VA: 0x6A5DBFC
	public UGCCameraConfigRepItem <>iFixBaseProxy_get_CurrentCameraConfig() { }

	// RVA: 0x6A5DC04 Offset: 0x6A5DC04 VA: 0x6A5DC04
	public void <>iFixBaseProxy_JPOLDDCOOOG(UGCCameraConfigRepItem P0) { }

	// RVA: 0x6A5DC0C Offset: 0x6A5DC0C VA: 0x6A5DC0C
	public UGCBasicCameraEntity <>iFixBaseProxy_get_CurrentUGCCamera() { }

	// RVA: 0x6A5DC14 Offset: 0x6A5DC14 VA: 0x6A5DC14
	public void <>iFixBaseProxy_GKFENCGOAEH(UGCBasicCameraEntity P0) { }

	// RVA: 0x6A5DC1C Offset: 0x6A5DC1C VA: 0x6A5DC1C
	public void <>iFixBaseProxy_OnTransformerChanged(Transform P0) { }

	// RVA: 0x6A5DC24 Offset: 0x6A5DC24 VA: 0x6A5DC24
	public bool <>iFixBaseProxy_CanAssistByUGC(float P0) { }

	// RVA: 0x6A5DC2C Offset: 0x6A5DC2C VA: 0x6A5DC2C
	public bool <>iFixBaseProxy_ShouldHideSkins4UGC(string P0) { }

	// RVA: 0x6A5DC34 Offset: 0x6A5DC34 VA: 0x6A5DC34
	public void <>iFixBaseProxy_UpdateWeaponSkinsMapping4UGC(List<uint> P0) { }

	// RVA: 0x6A5DC3C Offset: 0x6A5DC3C VA: 0x6A5DC3C
	public uint <>iFixBaseProxy_GetWeaponOriginalSkinID4UGC(uint P0) { }

	// RVA: 0x6A5DC44 Offset: 0x6A5DC44 VA: 0x6A5DC44
	public uint <>iFixBaseProxy_GetWeaponPropertySkinID4UGC(uint P0) { }

	// RVA: 0x6A5DC4C Offset: 0x6A5DC4C VA: 0x6A5DC4C
	public uint <>iFixBaseProxy_GetWeaponBuffSkinID4UGC(uint P0) { }

	// RVA: 0x6A5DC54 Offset: 0x6A5DC54 VA: 0x6A5DC54
	public void <>iFixBaseProxy_UpdateVehicleSkinMap4UGC(List<uint> P0) { }

	// RVA: 0x6A5DC5C Offset: 0x6A5DC5C VA: 0x6A5DC5C
	public SortedList<uint, uint> <>iFixBaseProxy_GetWeaponSkinIDs4UGC() { }
}
