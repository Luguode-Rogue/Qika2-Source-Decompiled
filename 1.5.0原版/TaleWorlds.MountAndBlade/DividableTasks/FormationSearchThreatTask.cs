using System;

namespace TaleWorlds.MountAndBlade.DividableTasks
{
	// Token: 0x02000407 RID: 1031
	public class FormationSearchThreatTask : DividableTask
	{
		// Token: 0x06003845 RID: 14405 RVA: 0x000E7D30 File Offset: 0x000E5F30
		protected override bool UpdateExtra()
		{
			this._result = this._formation.HasUnitWithConditionLimitedRandom((Agent agent) => this._weapon.CanShootAtAgent(agent, 5), this._storedIndex, this._checkCountPerTick, out this._targetAgent);
			this._storedIndex += this._checkCountPerTick;
			return this._storedIndex >= this._formation.CountOfUnits || this._result;
		}

		// Token: 0x06003846 RID: 14406 RVA: 0x000E7D9A File Offset: 0x000E5F9A
		public void Prepare(Formation formation, RangedSiegeWeapon weapon)
		{
			base.ResetTaskStatus();
			this._formation = formation;
			this._weapon = weapon;
			this._storedIndex = 0;
			this._checkCountPerTick = (int)((float)this._formation.CountOfUnits * 0.1f) + 1;
		}

		// Token: 0x06003847 RID: 14407 RVA: 0x000E7DD2 File Offset: 0x000E5FD2
		public bool GetResult(out Agent targetAgent)
		{
			targetAgent = this._targetAgent;
			return this._result;
		}

		// Token: 0x06003848 RID: 14408 RVA: 0x000E7DE2 File Offset: 0x000E5FE2
		public FormationSearchThreatTask() : base(null)
		{
		}

		// Token: 0x04001817 RID: 6167
		private Agent _targetAgent;

		// Token: 0x04001818 RID: 6168
		private const float CheckCountRatio = 0.1f;

		// Token: 0x04001819 RID: 6169
		private RangedSiegeWeapon _weapon;

		// Token: 0x0400181A RID: 6170
		private Formation _formation;

		// Token: 0x0400181B RID: 6171
		private int _storedIndex;

		// Token: 0x0400181C RID: 6172
		private int _checkCountPerTick;

		// Token: 0x0400181D RID: 6173
		private bool _result;
	}
}
