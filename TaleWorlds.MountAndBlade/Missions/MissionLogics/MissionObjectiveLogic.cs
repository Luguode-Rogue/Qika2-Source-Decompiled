using System;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.Missions.Objectives;

namespace TaleWorlds.MountAndBlade.Missions.MissionLogics
{
	// Token: 0x020003EF RID: 1007
	public class MissionObjectiveLogic : MissionLogic
	{
		// Token: 0x17000A1E RID: 2590
		// (get) Token: 0x06003790 RID: 14224 RVA: 0x000E6193 File Offset: 0x000E4393
		public MissionObjective CurrentObjective
		{
			get
			{
				return this._currentObjective;
			}
		}

		// Token: 0x06003792 RID: 14226 RVA: 0x000E61A4 File Offset: 0x000E43A4
		public void StartObjective(MissionObjective objective)
		{
			if (objective == null || objective.IsStarted || objective.IsCompleted)
			{
				Debug.FailedAssert("Trying to start an invalid mission objective.", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\Missions\\MissionLogics\\MissionObjectiveLogic.cs", "StartObjective", 20);
				return;
			}
			this.CompleteCurrentObjective();
			this._currentObjective = objective;
			if (this._currentObjective != null && this._currentObjective.GetIsActivationRequirementsMet())
			{
				this.StartObjectiveAux();
			}
		}

		// Token: 0x06003793 RID: 14227 RVA: 0x000E6203 File Offset: 0x000E4403
		private void StartObjectiveAux()
		{
			Debug.Print("Mission: Start objective: " + this._currentObjective.UniqueId, 0, Debug.DebugColor.White, 17592186044416UL);
			this._currentObjective.Start();
		}

		// Token: 0x06003794 RID: 14228 RVA: 0x000E6238 File Offset: 0x000E4438
		public void CompleteCurrentObjective()
		{
			if (this._currentObjective == null)
			{
				return;
			}
			Debug.Print("Mission: Complete objective: " + this._currentObjective.UniqueId, 0, Debug.DebugColor.White, 17592186044416UL);
			this._currentObjective.Complete();
			this._currentObjective = null;
		}

		// Token: 0x06003795 RID: 14229 RVA: 0x000E6288 File Offset: 0x000E4488
		public override void OnMissionTick(float dt)
		{
			base.OnMissionTick(dt);
			if (this._currentObjective != null && !this._currentObjective.IsStarted && this._currentObjective.GetIsActivationRequirementsMet())
			{
				this.StartObjectiveAux();
			}
			MissionObjective currentObjective = this._currentObjective;
			if (currentObjective != null)
			{
				currentObjective.Tick(dt);
			}
			if (this._currentObjective != null && this._currentObjective.IsStarted && this._currentObjective.GetIsCompletionRequirementsMet())
			{
				this.CompleteCurrentObjective();
			}
		}

		// Token: 0x040017E9 RID: 6121
		private MissionObjective _currentObjective;
	}
}
