// Dll : Assembly-CSharp.dll
// Namespace: COW
public class ReportFeedbackMailData : CSVBaseData // TypeDefIndex: 11839
{

	// Fields
	public EMail.ReportMailType MailType; // 0x10
	public string MailTitle; // 0x18
	public string Content1; // 0x20
	public string Content2; // 0x28
	public string Content3; // 0x30
	public string GotoUrl; // 0x38
	public uint GoPos; // 0x40
	public string SubGoPos; // 0x48
	public string GotoKey; // 0x50

	// Methods

	// RVA: 0x4F38310 Offset: 0x4F38310 VA: 0x4F38310 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4F3843C Offset: 0x4F3843C VA: 0x4F3843C Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x4F3872C Offset: 0x4F3872C VA: 0x4F3872C
	public void .ctor() { }

	// RVA: 0x4F387B4 Offset: 0x4F387B4 VA: 0x4F387B4
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4F38800 Offset: 0x4F38800 VA: 0x4F38800
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
