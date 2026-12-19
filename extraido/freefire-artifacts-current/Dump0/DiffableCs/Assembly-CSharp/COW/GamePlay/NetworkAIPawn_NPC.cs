// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
internal class NetworkAIPawn_NPC : NetworkAIPawn // TypeDefIndex: 36856
{

	// Fields
	private const float KAECDFEALIA = 3;
	public NetworkAIPawn_NPC.ILDCFFNNNLL OnNPCTriggerEnter; // 0x2D0
	public NetworkAIPawn_NPC.KNHIAKMPCCG onNPCTalkingFinished; // 0x2D8
	public TextMesh m_NPCName; // 0x2E0
	public NPCPlayerGroupChatTrigger groupChatTrigger; // 0x2E8
	public Transform m_AvatarRoot; // 0x2F0
	public float m_SpecialAnimInterval; // 0x2F8
	public LevelPhotograph m_lvlPhotograph; // 0x300
	[HideInInspector]
	public uint NPCID; // 0x308
	[HideInInspector]
	public uint NPCDataID; // 0x30C
	[HideInInspector]
	public bool m_IsTalking; // 0x310
	private uint CENKHEMHLPP; // 0x314
	private float PPMICDDHOEL; // 0x318
	private AvatarManager BOMCDKLAAPD; // 0x320
	private Animator OOCGEBHFMHE; // 0x328
	private float DLIHPELKNCM; // 0x330
	private PartyNPCConfigData NLBFAMIPADH; // 0x338
	private UIHudPartyNPCChatBubbleController PHBCNPPLBJP; // 0x340
	private Quaternion LJGKNLDPMON; // 0x348
	private BoxCollider CMNENLAABLG; // 0x358
	private CapsuleCollider KALBEBFBIJF; // 0x360

	// Methods

	// RVA: 0x69E5978 Offset: 0x69E5978 VA: 0x69E5978
	public bool IsInteractive() { }

	// RVA: 0x69E59DC Offset: 0x69E59DC VA: 0x69E59DC Slot: 90
	public override void CreateInit(Transform DNJDEBJMCGP, ENOAOPGJCAB PJCHPJOHBAA) { }

	// RVA: 0x69E5EF0 Offset: 0x69E5EF0 VA: 0x69E5EF0 Slot: 94
	protected override void DLOCABBPOEF() { }

	// RVA: 0x69E6A20 Offset: 0x69E6A20 VA: 0x69E6A20 Slot: 95
	protected override void MJFOLHJAOHG(Transform CDHOHPLEAOL) { }

	// RVA: 0x69E63E0 Offset: 0x69E63E0 VA: 0x69E63E0
	private void MDKPIJLHMEB() { }

	// RVA: 0x69E6BDC Offset: 0x69E6BDC VA: 0x69E6BDC
	private void EMMEMJPNEIH(UMAData BHALEMFNGJN) { }

	// RVA: 0x69E6D0C Offset: 0x69E6D0C VA: 0x69E6D0C
	public void OnPlayerEnterTrigger() { }

	// RVA: 0x69E6D94 Offset: 0x69E6D94 VA: 0x69E6D94
	public void StartTalking(uint OCCOHHMJCFE, string MGFENPHILOD) { }

	// RVA: 0x69E6F94 Offset: 0x69E6F94 VA: 0x69E6F94 Slot: 26
	public override void OnUpdate(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x69E7274 Offset: 0x69E7274 VA: 0x69E7274 Slot: 98
	public override void UpdateBehavior(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x69E72EC Offset: 0x69E72EC VA: 0x69E72EC Slot: 99
	public override void UpdateKinematics(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x69E6A84 Offset: 0x69E6A84 VA: 0x69E6A84
	public void PlayNPCAnim(ResourceID DHOAGPPIFPJ, bool MIEDBCEDIEL = false, float JLOEJDIKKGO = 0) { }

	// RVA: 0x69E7364 Offset: 0x69E7364 VA: 0x69E7364
	private void EPPOFNGJKGD(string LJLEEIFBDKA, AnimRef JMILKHIGGKO) { }

	// RVA: 0x69E75DC Offset: 0x69E75DC VA: 0x69E75DC Slot: 72
	protected override void OnDead() { }

	// RVA: 0x69E797C Offset: 0x69E797C VA: 0x69E797C
	public void HideNPCName(bool FLFHHLKEJJG) { }

	// RVA: 0x69E79FC Offset: 0x69E79FC VA: 0x69E79FC
	public void OnStartInteract() { }

	// RVA: 0x69E7C6C Offset: 0x69E7C6C VA: 0x69E7C6C
	public void OnEndInteract() { }

	// RVA: 0x69E7CE0 Offset: 0x69E7CE0 VA: 0x69E7CE0
	public void .ctor() { }

	// RVA: 0x69E7DA0 Offset: 0x69E7DA0 VA: 0x69E7DA0
	public void <>iFixBaseProxy_CreateInit(Transform P0, ENOAOPGJCAB P1) { }

	// RVA: 0x69E7DA8 Offset: 0x69E7DA8 VA: 0x69E7DA8
	public void <>iFixBaseProxy_DLOCABBPOEF() { }

	// RVA: 0x69E7DB0 Offset: 0x69E7DB0 VA: 0x69E7DB0
	public void <>iFixBaseProxy_MJFOLHJAOHG(Transform P0) { }

	// RVA: 0x69E7DB8 Offset: 0x69E7DB8 VA: 0x69E7DB8
	public void <>iFixBaseProxy_OnUpdate(float P0, float P1) { }

	// RVA: 0x69E7DC0 Offset: 0x69E7DC0 VA: 0x69E7DC0
	public void <>iFixBaseProxy_UpdateBehavior(float P0, float P1) { }

	// RVA: 0x69E7DC8 Offset: 0x69E7DC8 VA: 0x69E7DC8
	public void <>iFixBaseProxy_UpdateKinematics(float P0, float P1) { }

	// RVA: 0x69E7DD0 Offset: 0x69E7DD0 VA: 0x69E7DD0
	public void <>iFixBaseProxy_OnDead() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class ILDCFFNNNLL : MulticastDelegate // TypeDefIndex: 36854
{

	// Methods

	// RVA: 0x69E8050 Offset: 0x69E8050 VA: 0x69E8050
	public void .ctor(object BOAAMDCEEAH, IntPtr PLKJLLFMOCH) { }

	// RVA: 0x69E8174 Offset: 0x69E8174 VA: 0x69E8174 Slot: 13
	public virtual void Invoke(NetworkAIPawn_NPC GMDLNNBJEIN);

	// RVA: 0x69E8188 Offset: 0x69E8188 VA: 0x69E8188 Slot: 14
	public virtual IAsyncResult BeginInvoke(NetworkAIPawn_NPC GMDLNNBJEIN, AsyncCallback PKDILIFGKIM, object BOAAMDCEEAH);

	// RVA: 0x69E81D8 Offset: 0x69E81D8 VA: 0x69E81D8 Slot: 15
	public virtual void EndInvoke(IAsyncResult CNHKMMFNBJG);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class KNHIAKMPCCG : MulticastDelegate // TypeDefIndex: 36855
{

	// Methods

	// RVA: 0x69E8254 Offset: 0x69E8254 VA: 0x69E8254
	public void .ctor(object BOAAMDCEEAH, IntPtr PLKJLLFMOCH) { }

	// RVA: 0x69E82F8 Offset: 0x69E82F8 VA: 0x69E82F8 Slot: 13
	public virtual void Invoke(uint OCCOHHMJCFE);

	// RVA: 0x69E830C Offset: 0x69E830C VA: 0x69E830C Slot: 14
	public virtual IAsyncResult BeginInvoke(uint OCCOHHMJCFE, AsyncCallback PKDILIFGKIM, object BOAAMDCEEAH);

	// RVA: 0x69E83C8 Offset: 0x69E83C8 VA: 0x69E83C8 Slot: 15
	public virtual void EndInvoke(IAsyncResult CNHKMMFNBJG);
}
