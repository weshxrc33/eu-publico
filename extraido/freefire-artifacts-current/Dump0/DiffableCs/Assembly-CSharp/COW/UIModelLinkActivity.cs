// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelLinkActivity : UIBaseModel // TypeDefIndex: 26374
{

	// Fields
	public const uint PropID_LinkActivityInfo = 1;
	public const uint PropID_LinkActivityReward = 2;
	public const uint PropID_LinkEquipSet = 4;
	public const uint PropID_LinkPVEOpen = 8;
	private const string TipPrefKey = "LinkActivityProcess";
	private const string TipPrefEntryKey = "LinkActivityProcessEntry";
	private CSGetLinkageActivityInfoRes m_State; // 0x20
	public int RefreshHour; // 0x28
	public int EquipSetsId; // 0x2C

	// Properties
	public uint Day { get; }
	public uint ActivityId { get; }

	// Methods

	// RVA: 0x49FD6F8 Offset: 0x49FD6F8 VA: 0x49FD6F8 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x49FD758 Offset: 0x49FD758 VA: 0x49FD758
	public uint get_Day() { }

	// RVA: 0x49FD7B8 Offset: 0x49FD7B8 VA: 0x49FD7B8
	public uint get_ActivityId() { }

	// RVA: -1 Offset: -1
	private void SendServerRequest<T>(ServiceMessageTypeHTTP cmd, Action<T> callback, uint httpOp = 0) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79DFC90 Offset: 0x79DFC90 VA: 0x79DFC90
	|-UIModelLinkActivity.SendServerRequest<object>
	*/

	// RVA: 0x49FD818 Offset: 0x49FD818 VA: 0x49FD818
	public void GetLinkEquipSetInfoFromServer(uint httpOp = 0, bool updateEntryTick = true) { }

	// RVA: 0x49FD914 Offset: 0x49FD914 VA: 0x49FD914
	private string GetPrefKey(ETipsType type) { }

	// RVA: 0x49FD9F4 Offset: 0x49FD9F4 VA: 0x49FD9F4
	public void OnClearTipToday(ETipsType type) { }

	// RVA: 0x49FDB6C Offset: 0x49FDB6C VA: 0x49FDB6C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x49FDB80 Offset: 0x49FDB80 VA: 0x49FDB80
	private void <GetLinkEquipSetInfoFromServer>b__15_0(CSGetLinkEquipSetRes data) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass14_0<T> // TypeDefIndex: 26373
{

	// Fields
	public Action<T> callback; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B32670 Offset: 0x7B32670 VA: 0x7B32670
	|-UIModelLinkActivity.<>c__DisplayClass14_0<object>..ctor
	*/

	// RVA: -1 Offset: -1
	internal void <SendServerRequest>b__0(HttpErrorCode errorCode, object res) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B32678 Offset: 0x7B32678 VA: 0x7B32678
	|-UIModelLinkActivity.<>c__DisplayClass14_0<object>.<SendServerRequest>b__0
	*/
}
