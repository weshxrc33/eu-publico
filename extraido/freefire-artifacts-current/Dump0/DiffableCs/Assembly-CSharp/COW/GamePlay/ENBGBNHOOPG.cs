// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
internal interface ENBGBNHOOPG : JMFCHMAHLBB // TypeDefIndex: 37936
{

	// Properties
	public abstract bool IMIPPAPHMKE { get; }
	public abstract bool IIIAPBLNCOI { get; }
	public abstract Action MAJEPKNNLCA { set; }
	public abstract Action HPOPGJFJPME { set; }

	// Methods

	//  Slot: 0
	public abstract bool get_IsGrounded();

	//  Slot: 1
	public abstract bool get_IsMovingUp();

	//  Slot: 2
	public abstract void Init(NAALCLJBNEO BHALEMFNGJN, Transform IICKLDDDBGA, bool LNNELHKPJFC);

	//  Slot: 3
	public abstract void OnGetOn(Player GMDLNNBJEIN);

	//  Slot: 4
	public abstract void OnGetOff(Player GMDLNNBJEIN);

	//  Slot: 5
	public abstract void SetVisible(bool JBIJFIGOFMH);

	//  Slot: 6
	public abstract void Jump();

	//  Slot: 7
	public abstract void StopJump();

	//  Slot: 8
	public abstract void Dash();

	//  Slot: 9
	public abstract void StopDash();

	//  Slot: 10
	public abstract void ApplyAxisControl(Vector3 AAIFMDEMBJB);

	//  Slot: 11
	public abstract void OnForceSync(Vector3 EEHKKEKAPAH);

	//  Slot: 12
	public abstract bool DriverHasInput();

	//  Slot: 13
	public abstract void set_OnEnterWater(Action JMBIHKHIHFF);

	//  Slot: 14
	public abstract void set_OnEnterRoom(Action JMBIHKHIHFF);
}
