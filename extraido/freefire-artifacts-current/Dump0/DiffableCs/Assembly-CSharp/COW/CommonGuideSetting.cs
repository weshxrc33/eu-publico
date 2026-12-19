// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CommonGuideSetting // TypeDefIndex: 20181
{

	// Fields
	public const int PERMANENT_HINT = -1;
	public TutorialUIType DisplayType; // 0x10
	public float HideDelay; // 0x14
	public string HintText; // 0x18
	public string ParamText; // 0x20
	public Vector3 HandFrom; // 0x28
	public Vector3 HandTo; // 0x34
	public bool UseLocalPosKeepInScreen; // 0x40

	// Methods

	// RVA: 0x2F836F4 Offset: 0x2F836F4 VA: 0x2F836F4
	public void .ctor() { }

	// RVA: 0x2F83770 Offset: 0x2F83770 VA: 0x2F83770
	public void .ctor(TutorialUIType dType, string hint, string param, float delay = 0, Vector3 handFrom, Vector3 handTo) { }
}
