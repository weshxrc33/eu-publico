// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
internal interface IAGFFDHGHBP // TypeDefIndex: 37923
{

	// Properties
	public abstract bool JLHHHKHHBDH { get; }

	// Methods

	//  Slot: 0
	public abstract void Init(CarInWaterParam GMDLNNBJEIN, VehicleControllerInterface GDODMJMMAEM);

	//  Slot: 1
	public abstract void EnterWaterTrigger(Collider IOKLCGOOKLO);

	//  Slot: 2
	public abstract void UpdateInWater(float JGPEBEGNBGC, float JFNNEFJACOK);

	//  Slot: 3
	public abstract bool CheckEnteredWater(int GPBEOBIOCGK);

	//  Slot: 4
	public abstract bool HasExitedWater();

	//  Slot: 5
	public abstract void ExitWater(bool DJAPGDOLPOC);

	//  Slot: 6
	public abstract void PlayTransformingAnim(bool IKFEMMHCFIK, bool ACGKNDNPAMM);

	//  Slot: 7
	public abstract bool get_IsPlayingShapeAnim();

	//  Slot: 8
	public abstract bool CheckExitedWater(int GPBEOBIOCGK);
}
