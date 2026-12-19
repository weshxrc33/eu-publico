// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
public class LevelSeafoodLittleGirl : BaseLevelObject, IEventContext // TypeDefIndex: 36415
{

	// Fields
	private List<LevelSeafoodLittleGirl_GirlModel> GCFMDEBDJMI; // 0x138
	private BJCFCJIOAIK DMPHAGFHFCM; // 0x140
	private float OHCBPAHNCHP; // 0x144
	private float EALPGPELMGI; // 0x148
	private float JCEFJNJLGAC; // 0x14C
	private float JNGLOEIEKLM; // 0x150
	private float BFFNILBMJLC; // 0x154
	private uint MCCHFPDCLOH; // 0x158
	private int FKINOLDIDAK; // 0x15C
	public Action onStateChangeCallback; // 0x160

	// Properties
	public BJCFCJIOAIK LAMIEKHHHDH { get; }
	public uint DKNNEGEGHFE { get; }
	public int MLMDCGJPACC { get; }
	public float LLJFAFKHFAA { get; }
	public float JFJEFLOENFC { get; }
	public float AJPEEFNFEAJ { get; }
	public float FEAEKNJAEPO { get; }

	// Methods

	// RVA: 0x673DA94 Offset: 0x673DA94 VA: 0x673DA94
	public BJCFCJIOAIK get_currState() { }

	// RVA: 0x673DAEC Offset: 0x673DAEC VA: 0x673DAEC
	public uint get_triggerPlayerId() { }

	// RVA: 0x673DB4C Offset: 0x673DB4C VA: 0x673DB4C
	public int get_readTextSpeedType() { }

	// RVA: 0x673DBAC Offset: 0x673DBAC VA: 0x673DBAC
	public float get_effectRange() { }

	// RVA: 0x673DC0C Offset: 0x673DC0C VA: 0x673DC0C
	public float get_gameEndTime() { }

	// RVA: 0x673DC6C Offset: 0x673DC6C VA: 0x673DC6C
	public float get_nextStateTime() { }

	// RVA: 0x673DCCC Offset: 0x673DCCC VA: 0x673DCCC
	public float get_readTextDuration() { }

	// RVA: 0x673DD2C Offset: 0x673DD2C VA: 0x673DD2C Slot: 68
	protected override string GetObjectTag() { }

	// RVA: 0x673DDB4 Offset: 0x673DDB4 VA: 0x673DDB4 Slot: 20
	protected override void OnStart() { }

	// RVA: 0x673DE18 Offset: 0x673DE18 VA: 0x673DE18 Slot: 26
	public override void OnUpdate(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x673DEA8 Offset: 0x673DEA8 VA: 0x673DEA8
	private void MLOIFLGCEML() { }

	// RVA: 0x673E438 Offset: 0x673E438 VA: 0x673E438 Slot: 73
	public override void SyncAction(object[] MKMFPEHLKJD) { }

	// RVA: 0x673E94C Offset: 0x673E94C VA: 0x673E94C
	private void KGOFLMOCELG(JDPMCFPLGJO HKFDKOHDDEG) { }

	// RVA: 0x673EE44 Offset: 0x673EE44 VA: 0x673EE44
	public void PlayStartGameAudio() { }

	// RVA: 0x673F014 Offset: 0x673F014 VA: 0x673F014 Slot: 18
	public override bool Recycle() { }

	// RVA: 0x673F11C Offset: 0x673F11C VA: 0x673F11C Slot: 22
	public override void OnRecycle() { }

	// RVA: 0x673F81C Offset: 0x673F81C VA: 0x673F81C
	public void .ctor() { }

	// RVA: 0x673F824 Offset: 0x673F824 VA: 0x673F824
	public void <>iFixBaseProxy_OnStart() { }

	// RVA: 0x673F82C Offset: 0x673F82C VA: 0x673F82C
	public void <>iFixBaseProxy_OnUpdate(float P0, float P1) { }

	// RVA: 0x673F834 Offset: 0x673F834 VA: 0x673F834
	public void <>iFixBaseProxy_SyncAction(object[] P0) { }

	// RVA: 0x673F83C Offset: 0x673F83C VA: 0x673F83C
	public bool <>iFixBaseProxy_Recycle() { }

	// RVA: 0x673F844 Offset: 0x673F844 VA: 0x673F844
	public void <>iFixBaseProxy_OnRecycle() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum PFBOAGEBBAJ // TypeDefIndex: 36414
{

	// Fields
	public int value__; // 0x0
	public const LevelSeafoodLittleGirl.PFBOAGEBBAJ Add = 0;
	public const LevelSeafoodLittleGirl.PFBOAGEBBAJ SyncGameState = 1;
}
