using System;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000180 RID: 384
	public class AttackEntityOrderSecondaryDetachment
	{
		// Token: 0x06001497 RID: 5271 RVA: 0x0004C092 File Offset: 0x0004A292
		public AttackEntityOrderSecondaryDetachment(GameEntity targetEntity)
		{
			this._targetEntity = targetEntity;
			this._surroundEntity = (this._targetEntity.GetFirstScriptOfType<CastleGate>() == null);
		}

		// Token: 0x06001498 RID: 5272 RVA: 0x0004C0B8 File Offset: 0x0004A2B8
		public void TickOccasionally(Formation formation)
		{
			foreach (IFormationUnit formationUnit in formation.Arrangement.GetAllUnits())
			{
				((Agent)formationUnit).SetScriptedTargetEntity(this._targetEntity.WeakEntity, this._surroundEntity ? Agent.AISpecialCombatModeFlags.SurroundAttackEntity : Agent.AISpecialCombatModeFlags.None, true);
			}
			foreach (Agent agent in formation.DetachedUnits)
			{
				if (agent.GetScriptedCombatFlags().HasAnyFlag(Agent.AISpecialCombatModeFlags.AttackEntity))
				{
					agent.DisableScriptedCombatMovement();
				}
			}
			foreach (Agent agent2 in formation.LooseDetachedUnits)
			{
				if (agent2.GetScriptedCombatFlags().HasAnyFlag(Agent.AISpecialCombatModeFlags.AttackEntity))
				{
					agent2.DisableScriptedCombatMovement();
				}
			}
		}

		// Token: 0x06001499 RID: 5273 RVA: 0x0004C1C8 File Offset: 0x0004A3C8
		public void Disband(Formation formation)
		{
			foreach (IFormationUnit formationUnit in formation.Arrangement.GetAllUnits())
			{
				Agent agent = (Agent)formationUnit;
				if (agent.GetScriptedCombatFlags().HasAnyFlag(Agent.AISpecialCombatModeFlags.AttackEntity))
				{
					agent.DisableScriptedCombatMovement();
				}
			}
			foreach (Agent agent2 in formation.DetachedUnits)
			{
				if (agent2.GetScriptedCombatFlags().HasAnyFlag(Agent.AISpecialCombatModeFlags.AttackEntity))
				{
					agent2.DisableScriptedCombatMovement();
				}
			}
			foreach (Agent agent3 in formation.LooseDetachedUnits)
			{
				if (agent3.GetScriptedCombatFlags().HasAnyFlag(Agent.AISpecialCombatModeFlags.AttackEntity))
				{
					agent3.DisableScriptedCombatMovement();
				}
			}
		}

		// Token: 0x0400057C RID: 1404
		private readonly GameEntity _targetEntity;

		// Token: 0x0400057D RID: 1405
		private readonly bool _surroundEntity;
	}
}
