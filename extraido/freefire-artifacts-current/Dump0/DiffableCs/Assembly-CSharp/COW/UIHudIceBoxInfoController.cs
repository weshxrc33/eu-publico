// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudIceBoxInfoController : UIHudNameBaseController // TypeDefIndex: 21496
{

	// Fields
	private LevelObjectIceBox m_Target; // 0x108
	private UIHudIceBoxInfoView m_View; // 0x110
	private Vector3 m_TrackPosition; // 0x118

	// Methods

	// RVA: 0x35DED5C Offset: 0x35DED5C VA: 0x35DED5C
	public void Bind(LevelObjectIceBox target) { }

	// RVA: 0x35DEDCC Offset: 0x35DEDCC VA: 0x35DEDCC Slot: 56
	protected override Vector3 TargetPosition() { }

	// RVA: 0x35DEF3C Offset: 0x35DEF3C VA: 0x35DEF3C
	public static ResourceID GetResourceID() { }

	// RVA: 0x35DEFE8 Offset: 0x35DEFE8 VA: 0x35DEFE8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x35DF190 Offset: 0x35DF190 VA: 0x35DF190 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x35DF1F4 Offset: 0x35DF1F4 VA: 0x35DF1F4
	public void UpdateProgress(float gameTime, float beginTime, float endTime) { }

	// RVA: 0x35DF330 Offset: 0x35DF330 VA: 0x35DF330 Slot: 57
	protected override bool NeedAutoScaleByDistance() { }

	// RVA: 0x35DF390 Offset: 0x35DF390 VA: 0x35DF390
	public void .ctor() { }

	// RVA: 0x35DF398 Offset: 0x35DF398 VA: 0x35DF398
	public Vector3 <>iFixBaseProxy_TargetPosition() { }

	// RVA: 0x35DF3A0 Offset: 0x35DF3A0 VA: 0x35DF3A0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x35DF3A8 Offset: 0x35DF3A8 VA: 0x35DF3A8
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x35DF3B0 Offset: 0x35DF3B0 VA: 0x35DF3B0
	public bool <>iFixBaseProxy_NeedAutoScaleByDistance() { }
}
