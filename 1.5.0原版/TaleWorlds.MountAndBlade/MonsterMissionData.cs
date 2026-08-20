using System;
using TaleWorlds.Core;
using TaleWorlds.Engine;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020002DF RID: 735
	public class MonsterMissionData : IMonsterMissionData
	{
		// Token: 0x17000805 RID: 2053
		// (get) Token: 0x06002AF8 RID: 11000 RVA: 0x000A6056 File Offset: 0x000A4256
		// (set) Token: 0x06002AF9 RID: 11001 RVA: 0x000A605E File Offset: 0x000A425E
		public Monster Monster { get; private set; }

		// Token: 0x17000806 RID: 2054
		// (get) Token: 0x06002AFA RID: 11002 RVA: 0x000A6067 File Offset: 0x000A4267
		public CapsuleData BodyCapsule
		{
			get
			{
				return new CapsuleData(this.Monster.BodyCapsuleRadius, this.Monster.BodyCapsulePoint1, this.Monster.BodyCapsulePoint2);
			}
		}

		// Token: 0x17000807 RID: 2055
		// (get) Token: 0x06002AFB RID: 11003 RVA: 0x000A608F File Offset: 0x000A428F
		public CapsuleData CrouchedBodyCapsule
		{
			get
			{
				return new CapsuleData(this.Monster.CrouchedBodyCapsuleRadius, this.Monster.CrouchedBodyCapsulePoint1, this.Monster.CrouchedBodyCapsulePoint2);
			}
		}

		// Token: 0x17000808 RID: 2056
		// (get) Token: 0x06002AFC RID: 11004 RVA: 0x000A60B7 File Offset: 0x000A42B7
		public MBActionSet ActionSet
		{
			get
			{
				if (!this._actionSet.IsValid && !string.IsNullOrEmpty(this.Monster.ActionSetCode))
				{
					this._actionSet = MBActionSet.GetActionSet(this.Monster.ActionSetCode);
				}
				return this._actionSet;
			}
		}

		// Token: 0x17000809 RID: 2057
		// (get) Token: 0x06002AFD RID: 11005 RVA: 0x000A60F4 File Offset: 0x000A42F4
		public MBActionSet FemaleActionSet
		{
			get
			{
				if (!this._femaleActionSet.IsValid && !string.IsNullOrEmpty(this.Monster.FemaleActionSetCode))
				{
					this._femaleActionSet = MBActionSet.GetActionSet(this.Monster.FemaleActionSetCode);
				}
				return this._femaleActionSet;
			}
		}

		// Token: 0x06002AFE RID: 11006 RVA: 0x000A6131 File Offset: 0x000A4331
		public MonsterMissionData(Monster monster)
		{
			this._actionSet = MBActionSet.InvalidActionSet;
			this._femaleActionSet = MBActionSet.InvalidActionSet;
			this.Monster = monster;
		}

		// Token: 0x0400105F RID: 4191
		private MBActionSet _actionSet;

		// Token: 0x04001060 RID: 4192
		private MBActionSet _femaleActionSet;
	}
}
