// Dll : Assembly-CSharp.dll
// Namespace: 
public class LevelWeRunRetreatPoint : BaseLevelObject // TypeDefIndex: 185
{

	// Fields
	private string m_Letter; // 0x138
	private MeshRenderer m_AreaMeshRenderer; // 0x140
	private Material m_AreaMeshMat; // 0x148
	private bool isLocalPlayerEnter; // 0x150

	// Properties
	public string Letter { get; set; }

	// Methods

	// RVA: 0x1559868 Offset: 0x1559868 VA: 0x1559868
	public void set_Letter(string value) { }

	// RVA: 0x1559880 Offset: 0x1559880 VA: 0x1559880
	public string get_Letter() { }

	// RVA: 0x1559888 Offset: 0x1559888 VA: 0x1559888 Slot: 68
	protected override string GetObjectTag() { }

	// RVA: 0x15598CC Offset: 0x15598CC VA: 0x15598CC
	public void OnLocalPlayerExit() { }

	// RVA: 0x15599D0 Offset: 0x15599D0 VA: 0x15599D0
	public void OnLocalPlayerEnter() { }

	// RVA: 0x15598D4 Offset: 0x15598D4 VA: 0x15598D4
	private void RefreshEnterEffect() { }

	// RVA: 0x15599DC Offset: 0x15599DC VA: 0x15599DC Slot: 22
	public override void OnRecycle() { }

	// RVA: 0x15599E4 Offset: 0x15599E4 VA: 0x15599E4 Slot: 18
	public override bool Recycle() { }

	// RVA: 0x1559AAC Offset: 0x1559AAC VA: 0x1559AAC Slot: 73
	public override void SyncAction(object[] param) { }

	// RVA: 0x1559AB4 Offset: 0x1559AB4 VA: 0x1559AB4 Slot: 81
	protected override void OnModelShowed() { }

	// RVA: 0x1559BBC Offset: 0x1559BBC VA: 0x1559BBC Slot: 20
	protected override void OnStart() { }

	// RVA: 0x1559C6C Offset: 0x1559C6C VA: 0x1559C6C Slot: 24
	protected override void OnOnDestroy() { }

	// RVA: 0x1559D28 Offset: 0x1559D28 VA: 0x1559D28
	public void .ctor() { }
}
