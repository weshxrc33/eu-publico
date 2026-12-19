// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
internal interface OPLHPMKNDGE // TypeDefIndex: 36884
{

	// Methods

	//  Slot: 0
	public abstract GameObject GameObject();

	//  Slot: 1
	public abstract void RegisterPlayer(Player AJADHCKJJNP, GameObject MKMIJCJBEEB);

	//  Slot: 2
	public abstract void UnregisterPlayer();

	//  Slot: 3
	public abstract Player GetPlayer();

	//  Slot: 4
	public abstract void UpdateSkill(float JGPEBEGNBGC, float JFNNEFJACOK);

	//  Slot: 5
	public abstract void OnActSkillFinished(NLLCNBMIGEC EEMKBMKGCBG);

	//  Slot: 6
	public abstract void TryToCastActSkillByIndex(int KPOPBJOJPNH, bool EHEFAJPOBDC);

	//  Slot: 7
	public abstract void PlaySkillPhaseAnim(string DBNKNLHIMPK);

	//  Slot: 8
	public abstract void OnPlayerPlayAnim(AnimationID JPICNBIKLEM);

	//  Slot: 9
	public abstract void SetColliderEnable(bool OCGPBOOMGCP, int IAFEKOKHCND);

	//  Slot: 10
	public abstract bool IsRunningSkill();

	//  Slot: 11
	public abstract bool CheckSkillCanCast(int KPOPBJOJPNH);
}
