// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
internal interface LPMPJBMPANM // TypeDefIndex: 36954
{

	// Methods

	//  Slot: 0
	public abstract void PushPlayerSyncedStateData(object LADAKFINDGC, uint OPDKCEKJAFJ);

	//  Slot: 1
	public abstract void PushPlayerSyncedOptimizedStateData(object LADAKFINDGC, uint OPDKCEKJAFJ);

	//  Slot: 2
	public abstract void PushPlayerSyncedPosition(object HJIAOCOEDKO, uint OPDKCEKJAFJ);

	//  Slot: 3
	public abstract void SyncStartFire(byte HKFDKOHDDEG);

	//  Slot: 4
	public abstract void SyncStopFire();

	//  Slot: 5
	public abstract void SyncStartReload(float PLIGAAJEHBO);

	//  Slot: 6
	public abstract void SyncStartSegmentReload(float PLIGAAJEHBO, float NGBCHIBKHPF);

	//  Slot: 7
	public abstract void SyncStopReload(EPCOKPEBPOO EAGECFPGCCI);

	//  Slot: 8
	public abstract void SyncStartWeaponExpansionAbility();

	//  Slot: 9
	public abstract void SyncExecuteWeaponExpansionAbility(ONGKGHJPDDN MGFENPHILOD);

	//  Slot: 10
	public abstract void SyncExecuteWeaponExpansionAbilityState(EOLIMNPAEJH MGFENPHILOD);

	//  Slot: 11
	public abstract void SyncEndWeaponExpansionAbility();

	//  Slot: 12
	public abstract void SyncPickupInventory(LIHOPIABBFD EAGECFPGCCI);

	//  Slot: 13
	public abstract void SyncDropInventory(uint NLNDGKMDLGK, uint HJGNCIPPFDD, byte MKAGLAHMEAL, uint NLLOHOGHPCN);

	//  Slot: 14
	public abstract void SyncDropInventoryForDeath(OKFEIGJDMLC EAGECFPGCCI);

	//  Slot: 15
	public abstract void SyncUpdateScoreboardInventory(CPPKBELLLCH EAGECFPGCCI);

	//  Slot: 16
	public abstract void SyncUpdateTeamScoreboardInventory(List<HDNHCOECOEA> DLIBEGKKCEO);

	//  Slot: 17
	public abstract void SyncRemoveInventoryList(JJDPBKLOAAD EAGECFPGCCI);

	//  Slot: 18
	public abstract void SyncEquipmentChanged(KCBMEMFPBEC EAGECFPGCCI);

	//  Slot: 19
	public abstract void SyncEquipmentChangedForDeath(MBGKOOEKHKD EAGECFPGCCI);

	//  Slot: 20
	public abstract void SyncAttachmentChanged(JPIDKMGBAFL EAGECFPGCCI);

	//  Slot: 21
	public abstract void SyncUnEquipAttachment(JHKJAAIEFIK EAGECFPGCCI);

	//  Slot: 22
	public abstract void SyncSafeBoxInventoryChanged(KGDDGNPMNDG EAGECFPGCCI);

	//  Slot: 23
	public abstract void SyncAttachmentChangedForDeath(IMHOMJEGDAJ EAGECFPGCCI);

	//  Slot: 24
	public abstract void SyncPlayersVisibility(ulong PJNPMDCNNCA);

	//  Slot: 25
	public abstract void SyncStateWithServer(FBGKOBGBCEL EAGECFPGCCI);

	//  Slot: 26
	public abstract void SyncDoAction(EANOHJDNMHG EAGECFPGCCI);

	//  Slot: 27
	public abstract void SyncTryUseInventory(bool PPAJFEMKPLK, uint OFHHJCMGMFN);

	//  Slot: 28
	public abstract void SyncLoadoutRuntimeValue(CNLPCFDPDEA EAGECFPGCCI);

	//  Slot: 29
	public abstract void SyncStartWholeBodyFire(byte HKFDKOHDDEG, uint EGCFCOIJEHC);

	//  Slot: 30
	public abstract void SyncPlayEmotionAnimation(CNGBEKHLPLE EAGECFPGCCI);

	//  Slot: 31
	public abstract void SyncKnockDown(AHIAEDGKFCI EAGECFPGCCI);

	//  Slot: 32
	public abstract void SyncRevive(Player.COGAFBDFOMJ EOBEFGBCLKJ);

	//  Slot: 33
	public abstract void OnRequestResureTargetRes(PDNOBAHPAMB DHOAGPPIFPJ);

	//  Slot: 34
	public abstract void OnRequestStopResureTargetRes(HDCEJAAAGNI DHOAGPPIFPJ);

	//  Slot: 35
	public abstract void OnRequestExecuteTargetRes(AANJFCGOEFM DHOAGPPIFPJ);

	//  Slot: 36
	public abstract void OnRequestStopExecuteTargetRes(IMAGLPMJFKK DHOAGPPIFPJ);

	//  Slot: 37
	public abstract void RequestFoceSyncPosition();

	//  Slot: 38
	public abstract void SyncStartGrenade();

	//  Slot: 39
	public abstract void SyncStopGrenade();

	//  Slot: 40
	public abstract void SyncTriggerGrenade();

	//  Slot: 41
	public abstract void SyncInventoryInfo(LHADOGDEKAL DHOAGPPIFPJ);

	//  Slot: 42
	public abstract void SyncAttachmentInfo(List<FEGOOGGJBOF> GGOOBNLPJEP);

	//  Slot: 43
	public abstract void SyncTeleportInfo(FBGKOBGBCEL EAGECFPGCCI);
}
