using System;

namespace TaleWorlds.CampaignSystem.Issues.IssueQuestTasks
{
	// Token: 0x0200039B RID: 923
	public class TalkToNpcQuestTask : QuestTaskBase
	{
		// Token: 0x0600365F RID: 13919 RVA: 0x000DEA2F File Offset: 0x000DCC2F
		public TalkToNpcQuestTask(Hero hero, Action onSucceededAction, DialogFlow dialogFlow = null) : base(dialogFlow, onSucceededAction, null, null)
		{
			this._character = hero.CharacterObject;
		}

		// Token: 0x06003660 RID: 13920 RVA: 0x000DEA47 File Offset: 0x000DCC47
		public TalkToNpcQuestTask(CharacterObject character, Action onSucceededAction, DialogFlow dialogFlow = null) : base(dialogFlow, onSucceededAction, null, null)
		{
			this._character = character;
		}

		// Token: 0x06003661 RID: 13921 RVA: 0x000DEA5A File Offset: 0x000DCC5A
		public bool IsTaskCharacter()
		{
			return this._character == CharacterObject.OneToOneConversationCharacter;
		}

		// Token: 0x06003662 RID: 13922 RVA: 0x000DEA69 File Offset: 0x000DCC69
		protected override void OnFinished()
		{
			this._character = null;
		}

		// Token: 0x06003663 RID: 13923 RVA: 0x000DEA72 File Offset: 0x000DCC72
		public override void SetReferences()
		{
		}

		// Token: 0x04000F44 RID: 3908
		private CharacterObject _character;
	}
}
