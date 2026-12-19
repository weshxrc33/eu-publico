// Dll : Assembly-CSharp.dll
// Namespace: COW
public class GiveMeFiveAnimController : MonoBehaviour // TypeDefIndex: 27774
{

	// Fields
	public const string AnimFailName = "Failure";
	public static readonly int AnimFailHash; // 0x0
	public const string AnimTeammateFailName = "Failure_teammate";
	public static readonly int AnimTeammateFailHash; // 0x4
	public const string AnimFlightName = "flight";
	public static readonly int AnimFlightHash; // 0x8
	public const string AnimFlightEndName = "flight_01";
	public static readonly int AnimFlightEndHash; // 0xC
	public Animator animator; // 0x20

	// Methods

	// RVA: 0x4F60CB4 Offset: 0x4F60CB4 VA: 0x4F60CB4
	public void PlayFailAnim() { }

	// RVA: 0x4F60DE4 Offset: 0x4F60DE4 VA: 0x4F60DE4
	public void PlayTeammateFailAnim() { }

	// RVA: 0x4F60F14 Offset: 0x4F60F14 VA: 0x4F60F14
	public void PlayFlightAnim() { }

	// RVA: 0x4F61044 Offset: 0x4F61044 VA: 0x4F61044
	public void PlayFlightEndAnim() { }

	// RVA: 0x4F61174 Offset: 0x4F61174 VA: 0x4F61174
	public float GetFailAnimLength() { }

	// RVA: 0x4F6136C Offset: 0x4F6136C VA: 0x4F6136C
	public float GetTeammateFailAnimLength() { }

	// RVA: 0x4F61420 Offset: 0x4F61420 VA: 0x4F61420
	public float GetFlightEndAnimLength() { }

	// RVA: 0x4F61228 Offset: 0x4F61228 VA: 0x4F61228
	private float GetAnimLength(int animHash) { }

	// RVA: 0x4F614D4 Offset: 0x4F614D4 VA: 0x4F614D4
	public void .ctor() { }

	// RVA: 0x4F614DC Offset: 0x4F614DC VA: 0x4F614DC
	private static void .cctor() { }
}
