// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetGameplaySurveySettingRes // TypeDefIndex: 9356
{

	// Fields
	[ProtoMember(1)]
	public List<GameplaySurveyDesc> survey_descs; // 0x10
	[ProtoMember(3)]
	public List<GameplayFeedbackQuestionDesc> feedback_question_descs; // 0x18
	[ProtoMember(4)]
	public List<GameplayFeedbackOptionDesc> feedback_option_descs; // 0x20
	[ProtoMember(5)]
	public List<QuickFeedbackQuestDesc> quick_feedback_quest_descs; // 0x28

	// Methods

	// RVA: 0x3CB2F6C Offset: 0x3CB2F6C VA: 0x3CB2F6C
	public void .ctor() { }
}
