// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
[RequireComponent]
[RequireComponent]
public class HGEventTrigger : MonoBehaviour // TypeDefIndex: 34667
{

	// Fields
	[Header("***UID cannot be less than 1")]
	public int UID; // 0x20
	[Header("***When EventDurationSec is less than 0, it indicates an infinite duration until other event or other logic interrupt it ")]
	public float EventDurationSec; // 0x24
	public List<LevelRoom> TriggerRoomList; // 0x28
	[Header("--------------------------------------------------")]
	[Header("set door disable when event end")]
	public HGEventDoor Door; // 0x30
	public LevelBuffECATriggerObject BuffTrigger; // 0x38
	public bool IsEventEndClearAllAI; // 0x40
	public bool IsEventEndStopSpawnAI; // 0x41
	public HLKCCFEHPAC ActiveType; // 0x44
	public string EventKey; // 0x48
	public string EventIconResIDName; // 0x50
	public GameObject EventActiveEffect; // 0x58
	public string EventActiveSoundResIDName; // 0x60
	public bool IsHideMarkPoint; // 0x68
	public Transform MarkPoint; // 0x70
	private bool KPOMFFDHDPO; // 0x78
	private Dictionary<HGEventTriggerHelper, bool> GGPHGADEELP; // 0x80

	// Properties
	public bool PHDPCIGEAML { get; }

	// Methods

	// RVA: 0x5FA7508 Offset: 0x5FA7508 VA: 0x5FA7508
	public bool get_IsUsed() { }

	// RVA: 0x5FA7568 Offset: 0x5FA7568 VA: 0x5FA7568
	private void Start() { }

	// RVA: 0x5FA76D4 Offset: 0x5FA76D4 VA: 0x5FA76D4
	public void OnPlayerEnterTrigger(BGJFPPHDPOL AJCGACNEOCD, HGEventTriggerHelper PBPFJOFALNB) { }

	// RVA: 0x5FA79A8 Offset: 0x5FA79A8 VA: 0x5FA79A8
	public void OnPlayerExitTrigger(BGJFPPHDPOL AJCGACNEOCD, HGEventTriggerHelper PBPFJOFALNB) { }

	// RVA: 0x5FA7CCC Offset: 0x5FA7CCC VA: 0x5FA7CCC
	public void PostActive() { }

	// RVA: 0x5FA7AA0 Offset: 0x5FA7AA0 VA: 0x5FA7AA0
	private void NHGGGFEILCJ(BGJFPPHDPOL LNNELHKPJFC) { }

	// RVA: 0x5FA78C4 Offset: 0x5FA78C4 VA: 0x5FA78C4
	public void NotifyGSTriggerAction() { }

	// RVA: 0x5FA8030 Offset: 0x5FA8030 VA: 0x5FA8030
	public void GSSyncClinetIsUsed() { }

	// RVA: 0x5FA8088 Offset: 0x5FA8088 VA: 0x5FA8088
	public void .ctor() { }
}
