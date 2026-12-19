// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
internal interface FDAJGPHKDCE // TypeDefIndex: 34184
{

	// Properties
	public abstract Vector3 LHLEJEDBFPB { get; }
	public abstract Quaternion BMAMOGIHJAI { get; }
	public abstract GameObject CAENNIMHMID { get; }
	public abstract bool MGGJOOBMILN { get; }
	public abstract Collider JJIHKPIGKFK { get; set; }
	public abstract bool DAHBOABJLAI { get; }
	public abstract bool APDDBBOIFFM { get; }

	// Methods

	//  Slot: 0
	public abstract Vector3 get_Position();

	//  Slot: 1
	public abstract Quaternion get_Rotation();

	//  Slot: 2
	public abstract GameObject get_gameObject();

	//  Slot: 3
	public abstract bool IsVisible();

	//  Slot: 4
	public abstract bool IsStreamerVisible();

	//  Slot: 5
	public abstract bool get_IsDead();

	//  Slot: 6
	public abstract float GetAttackableRadius();

	//  Slot: 7
	public abstract Vector3 GetAttackableCenterWS();

	//  Slot: 8
	public abstract Vector3 GetHitDamagePos();

	//  Slot: 9
	public abstract Collider get_LockedAimingCollider();

	//  Slot: 10
	public abstract void set_LockedAimingCollider(Collider JMBIHKHIHFF);

	//  Slot: 11
	public abstract bool NeedAssit();

	//  Slot: 12
	public abstract bool CanAssitByWeapon(Player GBPMNNACEMP, LLKBKJNHFAO GFAPOPBAAMJ);

	//  Slot: 13
	public abstract bool IsSameTeamWithPlayerID(HMGPJFPFGNN IFAFBFBKMDG);

	//  Slot: 14
	public abstract bool get_CanBeLockedByAimAssist();

	//  Slot: 15
	public abstract bool get_IsMovableEntity();

	//  Slot: 16
	public abstract bool CanAssistByUGC(float LLAJHDGCGFD);

	//  Slot: 17
	public abstract string GetUGCEntityID();

	//  Slot: 18
	public abstract uint GetAttackableID();

	//  Slot: 19
	public abstract JCLCCLCFPOO GetAttackableType();

	//  Slot: 20
	public abstract void TakeDamage(AIKKFGIADLN FNIELMFKOPC, EMCCNFPLHJJ NBCEFJNLMLL, List<float> PFLNDMICGGL, uint JIFLHHMFAGE = 0);

	//  Slot: 21
	public abstract void TakeHealing(OMGJELFMHJN MGNKIGDPOFJ, List<float> PFLNDMICGGL);
}
