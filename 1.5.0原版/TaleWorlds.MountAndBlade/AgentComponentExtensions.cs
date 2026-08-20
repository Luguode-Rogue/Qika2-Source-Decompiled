using System;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000108 RID: 264
	public static class AgentComponentExtensions
	{
		// Token: 0x06000D5D RID: 3421 RVA: 0x000185E0 File Offset: 0x000167E0
		public static float GetMorale(this Agent agent)
		{
			CommonAIComponent commonAIComponent = agent.CommonAIComponent;
			if (commonAIComponent != null)
			{
				return commonAIComponent.Morale;
			}
			return -1f;
		}

		// Token: 0x06000D5E RID: 3422 RVA: 0x00018604 File Offset: 0x00016804
		public static void SetMorale(this Agent agent, float morale)
		{
			CommonAIComponent commonAIComponent = agent.CommonAIComponent;
			if (commonAIComponent != null)
			{
				commonAIComponent.Morale = morale;
			}
		}

		// Token: 0x06000D5F RID: 3423 RVA: 0x00018624 File Offset: 0x00016824
		public static void ChangeMorale(this Agent agent, float delta)
		{
			CommonAIComponent commonAIComponent = agent.CommonAIComponent;
			if (commonAIComponent != null)
			{
				commonAIComponent.Morale += delta;
			}
		}

		// Token: 0x06000D60 RID: 3424 RVA: 0x0001864C File Offset: 0x0001684C
		public static bool IsRetreating(this Agent agent, bool isComponentAssured = true)
		{
			CommonAIComponent commonAIComponent = agent.CommonAIComponent;
			return commonAIComponent != null && commonAIComponent.IsRetreating;
		}

		// Token: 0x06000D61 RID: 3425 RVA: 0x0001866B File Offset: 0x0001686B
		public static void Retreat(this Agent agent, bool useCachingSystem = false)
		{
			CommonAIComponent commonAIComponent = agent.CommonAIComponent;
			if (commonAIComponent == null)
			{
				return;
			}
			commonAIComponent.Retreat(useCachingSystem);
		}

		// Token: 0x06000D62 RID: 3426 RVA: 0x0001867E File Offset: 0x0001687E
		public static void StopRetreatingMoraleComponent(this Agent agent)
		{
			CommonAIComponent commonAIComponent = agent.CommonAIComponent;
			if (commonAIComponent == null)
			{
				return;
			}
			commonAIComponent.StopRetreating();
		}

		// Token: 0x06000D63 RID: 3427 RVA: 0x00018690 File Offset: 0x00016890
		public static void SetBehaviorValueSet(this Agent agent, HumanAIComponent.BehaviorValueSet behaviorValueSet)
		{
			HumanAIComponent humanAIComponent = agent.HumanAIComponent;
			if (humanAIComponent == null)
			{
				return;
			}
			humanAIComponent.SetBehaviorValueSet(behaviorValueSet);
		}

		// Token: 0x06000D64 RID: 3428 RVA: 0x000186A3 File Offset: 0x000168A3
		public static void RefreshBehaviorValues(this Agent agent, MovementOrder.MovementOrderEnum movementOrder, ArrangementOrder.ArrangementOrderEnum arrangementOrder)
		{
			HumanAIComponent humanAIComponent = agent.HumanAIComponent;
			if (humanAIComponent == null)
			{
				return;
			}
			humanAIComponent.RefreshBehaviorValues(movementOrder, arrangementOrder);
		}

		// Token: 0x06000D65 RID: 3429 RVA: 0x000186B7 File Offset: 0x000168B7
		public static void SetAIBehaviorValues(this Agent agent, HumanAIComponent.AISimpleBehaviorKind behavior, float y1, float x2, float y2, float x3, float y3)
		{
			HumanAIComponent humanAIComponent = agent.HumanAIComponent;
			if (humanAIComponent == null)
			{
				return;
			}
			humanAIComponent.OverrideBehaviorParams(behavior, y1, x2, y2, x3, y3);
		}

		// Token: 0x06000D66 RID: 3430 RVA: 0x000186D2 File Offset: 0x000168D2
		public static void AIMoveToGameObjectEnable(this Agent agent, UsableMissionObject usedObject, IDetachment detachment, Agent.AIScriptedFrameFlags scriptedFrameFlags = Agent.AIScriptedFrameFlags.NoAttack)
		{
			agent.HumanAIComponent.MoveToUsableGameObject(usedObject, detachment, scriptedFrameFlags);
		}

		// Token: 0x06000D67 RID: 3431 RVA: 0x000186E2 File Offset: 0x000168E2
		public static void AIMoveToGameObjectDisable(this Agent agent)
		{
			agent.HumanAIComponent.MoveToClear();
		}

		// Token: 0x06000D68 RID: 3432 RVA: 0x000186EF File Offset: 0x000168EF
		public static bool AIMoveToGameObjectIsEnabled(this Agent agent)
		{
			return agent.AIStateFlags.HasAnyFlag(Agent.AIStateFlag.UseObjectMoving);
		}

		// Token: 0x06000D69 RID: 3433 RVA: 0x000186FE File Offset: 0x000168FE
		public static void AIDefendGameObjectEnable(this Agent agent, UsableMissionObject usedObject, IDetachment detachment)
		{
			agent.HumanAIComponent.StartDefendingGameObject(usedObject, detachment);
		}

		// Token: 0x06000D6A RID: 3434 RVA: 0x0001870D File Offset: 0x0001690D
		public static void AIDefendGameObjectDisable(this Agent agent)
		{
			agent.HumanAIComponent.StopDefendingGameObject();
		}

		// Token: 0x06000D6B RID: 3435 RVA: 0x0001871A File Offset: 0x0001691A
		public static bool AIDefendGameObjectIsEnabled(this Agent agent)
		{
			return agent.HumanAIComponent.IsDefending;
		}

		// Token: 0x06000D6C RID: 3436 RVA: 0x00018727 File Offset: 0x00016927
		public static bool AIInterestedInAnyGameObject(this Agent agent)
		{
			return agent.HumanAIComponent.IsInterestedInAnyGameObject();
		}

		// Token: 0x06000D6D RID: 3437 RVA: 0x00018734 File Offset: 0x00016934
		public static bool AIInterestedInGameObject(this Agent agent, UsableMissionObject usableMissionObject)
		{
			return agent.HumanAIComponent.IsInterestedInGameObject(usableMissionObject);
		}

		// Token: 0x06000D6E RID: 3438 RVA: 0x00018742 File Offset: 0x00016942
		public static void AIUseGameObjectEnable(this Agent agent)
		{
			agent.AIStateFlags |= Agent.AIStateFlag.UseObjectUsing;
		}

		// Token: 0x06000D6F RID: 3439 RVA: 0x00018753 File Offset: 0x00016953
		public static void AIUseGameObjectDisable(this Agent agent)
		{
			agent.AIStateFlags &= ~Agent.AIStateFlag.UseObjectUsing;
		}

		// Token: 0x06000D70 RID: 3440 RVA: 0x00018764 File Offset: 0x00016964
		public static bool AIUseGameObjectIsEnabled(this Agent agent)
		{
			return agent.AIStateFlags.HasAnyFlag(Agent.AIStateFlag.UseObjectUsing);
		}

		// Token: 0x06000D71 RID: 3441 RVA: 0x00018773 File Offset: 0x00016973
		public static Agent GetFollowedUnit(this Agent agent)
		{
			HumanAIComponent humanAIComponent = agent.HumanAIComponent;
			if (humanAIComponent == null)
			{
				return null;
			}
			return humanAIComponent.FollowedAgent;
		}

		// Token: 0x06000D72 RID: 3442 RVA: 0x00018786 File Offset: 0x00016986
		public static void SetFollowedUnit(this Agent agent, Agent followedUnit)
		{
			agent.HumanAIComponent.FollowAgent(followedUnit);
		}
	}
}
