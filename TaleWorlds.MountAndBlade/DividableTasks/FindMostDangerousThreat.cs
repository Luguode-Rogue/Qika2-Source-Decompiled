using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;

namespace TaleWorlds.MountAndBlade.DividableTasks
{
	// Token: 0x02000406 RID: 1030
	public class FindMostDangerousThreat : DividableTask
	{
		// Token: 0x06003840 RID: 14400 RVA: 0x000E7A8E File Offset: 0x000E5C8E
		public FindMostDangerousThreat(DividableTask continueToTask = null) : base(continueToTask)
		{
			base.SetTaskFinished(false);
			this._formationSearchThreatTask = new FormationSearchThreatTask();
		}

		// Token: 0x06003841 RID: 14401 RVA: 0x000E7AAC File Offset: 0x000E5CAC
		protected override bool UpdateExtra()
		{
			bool flag = false;
			if (this._hasOngoingThreatTask)
			{
				if (this._formationSearchThreatTask.Update())
				{
					this._hasOngoingThreatTask = false;
					if (!(flag = this._formationSearchThreatTask.GetResult(out this._targetAgent)))
					{
						this._threats.Remove(this._currentThreat);
						this._currentThreat = null;
					}
				}
			}
			else
			{
				int num = 5;
				for (;;)
				{
					num--;
					flag = true;
					int num2 = -1;
					float num3 = float.MinValue;
					bool flag2 = false;
					for (int i = 0; i < this._threats.Count; i++)
					{
						Threat threat = this._threats[i];
						if (!flag2 || threat.ForceTarget)
						{
							if (!flag2 && threat.ForceTarget)
							{
								flag2 = true;
								num3 = threat.ThreatValue;
								num2 = i;
							}
							else if (threat.ThreatValue > num3)
							{
								num3 = threat.ThreatValue;
								num2 = i;
							}
						}
					}
					if (num2 >= 0)
					{
						this._currentThreat = this._threats[num2];
						if (this._currentThreat.Formation != null)
						{
							break;
						}
						if ((this._currentThreat.TargetableObject == null && this._currentThreat.Agent == null) || !this._weapon.CanShootAtThreat(this._currentThreat, 5))
						{
							if (!this._currentThreat.ForceTarget)
							{
								this._threats.RemoveAt(num2);
							}
							this._currentThreat = null;
							flag = false;
						}
					}
					if (flag || num <= 0)
					{
						goto IL_179;
					}
				}
				this._formationSearchThreatTask.Prepare(this._currentThreat.Formation, this._weapon);
				this._hasOngoingThreatTask = true;
				flag = false;
			}
			IL_179:
			return flag || this._threats.Count == 0;
		}

		// Token: 0x06003842 RID: 14402 RVA: 0x000E7C48 File Offset: 0x000E5E48
		public void Prepare(List<Threat> threats, RangedSiegeWeapon weapon)
		{
			base.ResetTaskStatus();
			this._hasOngoingThreatTask = false;
			this._weapon = weapon;
			this._threats = threats;
			foreach (Threat threat in this._threats)
			{
				threat.ThreatValue *= 0.9f + MBRandom.RandomFloat * 0.2f;
			}
			if (this._currentThreat != null)
			{
				this._currentThreat = this._threats.SingleOrDefault((Threat t) => t.Equals(this._currentThreat));
				if (this._currentThreat != null)
				{
					this._currentThreat.ThreatValue *= 2f;
				}
			}
		}

		// Token: 0x06003843 RID: 14403 RVA: 0x000E7D10 File Offset: 0x000E5F10
		public Threat GetResult(out Agent targetAgent)
		{
			targetAgent = this._targetAgent;
			return this._currentThreat;
		}

		// Token: 0x04001811 RID: 6161
		private Agent _targetAgent;

		// Token: 0x04001812 RID: 6162
		private FormationSearchThreatTask _formationSearchThreatTask;

		// Token: 0x04001813 RID: 6163
		private List<Threat> _threats;

		// Token: 0x04001814 RID: 6164
		private RangedSiegeWeapon _weapon;

		// Token: 0x04001815 RID: 6165
		private Threat _currentThreat;

		// Token: 0x04001816 RID: 6166
		private bool _hasOngoingThreatTask;
	}
}
