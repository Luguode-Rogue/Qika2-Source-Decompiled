using System;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.Conversation
{
	// Token: 0x0200023D RID: 573
	public class MapConversationAgent : IAgent
	{
		// Token: 0x060022E6 RID: 8934 RVA: 0x0009A6E5 File Offset: 0x000988E5
		public MapConversationAgent(CharacterObject characterObject)
		{
			this._characterObject = characterObject;
		}

		// Token: 0x1700087F RID: 2175
		// (get) Token: 0x060022E7 RID: 8935 RVA: 0x0009A6F4 File Offset: 0x000988F4
		public BasicCharacterObject Character
		{
			get
			{
				return this._characterObject;
			}
		}

		// Token: 0x060022E8 RID: 8936 RVA: 0x0009A6FC File Offset: 0x000988FC
		public bool IsEnemyOf(IAgent agent)
		{
			return false;
		}

		// Token: 0x060022E9 RID: 8937 RVA: 0x0009A6FF File Offset: 0x000988FF
		public bool IsFriendOf(IAgent agent)
		{
			return true;
		}

		// Token: 0x17000880 RID: 2176
		// (get) Token: 0x060022EA RID: 8938 RVA: 0x0009A702 File Offset: 0x00098902
		public AgentState State
		{
			get
			{
				return AgentState.Active;
			}
		}

		// Token: 0x17000881 RID: 2177
		// (get) Token: 0x060022EB RID: 8939 RVA: 0x0009A705 File Offset: 0x00098905
		public IMissionTeam Team
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000882 RID: 2178
		// (get) Token: 0x060022EC RID: 8940 RVA: 0x0009A708 File Offset: 0x00098908
		public IAgentOriginBase Origin
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000883 RID: 2179
		// (get) Token: 0x060022ED RID: 8941 RVA: 0x0009A70B File Offset: 0x0009890B
		public float Age
		{
			get
			{
				return this.Character.Age;
			}
		}

		// Token: 0x060022EE RID: 8942 RVA: 0x0009A718 File Offset: 0x00098918
		public bool IsActive()
		{
			return true;
		}

		// Token: 0x060022EF RID: 8943 RVA: 0x0009A71B File Offset: 0x0009891B
		public void SetAsConversationAgent(bool set)
		{
		}

		// Token: 0x060022F0 RID: 8944 RVA: 0x0009A71D File Offset: 0x0009891D
		public void OnConversationStarted()
		{
		}

		// Token: 0x04000A23 RID: 2595
		private CharacterObject _characterObject;

		// Token: 0x04000A24 RID: 2596
		public bool DeliveredLine;
	}
}
