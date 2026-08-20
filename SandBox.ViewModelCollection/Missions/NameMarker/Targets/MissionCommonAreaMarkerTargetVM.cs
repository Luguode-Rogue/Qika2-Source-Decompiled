using System;
using SandBox.Objects.AreaMarkers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Engine;
using TaleWorlds.Localization;

namespace SandBox.ViewModelCollection.Missions.NameMarker.Targets
{
	// Token: 0x02000039 RID: 57
	public class MissionCommonAreaMarkerTargetVM : MissionNameMarkerTargetVM<CommonAreaMarker>
	{
		// Token: 0x0600041B RID: 1051 RVA: 0x000113C8 File Offset: 0x0000F5C8
		public MissionCommonAreaMarkerTargetVM(CommonAreaMarker target) : base(target)
		{
			base.NameType = "Passage";
			base.IconType = "common_area";
			this.TargetAlley = Hero.MainHero.CurrentSettlement.Alleys[target.AreaIndex - 1];
			this.UpdateAlleyStatus();
			CampaignEvents.AlleyOwnerChanged.AddNonSerializedListener(this, new Action<Alley, Hero, Hero>(this.OnAlleyOwnerChanged));
			this.RefreshValues();
		}

		// Token: 0x0600041C RID: 1052 RVA: 0x00011437 File Offset: 0x0000F637
		public override void OnFinalize()
		{
			base.OnFinalize();
			CampaignEventDispatcher.Instance.RemoveListeners(this);
		}

		// Token: 0x0600041D RID: 1053 RVA: 0x0001144A File Offset: 0x0000F64A
		private void OnAlleyOwnerChanged(Alley alley, Hero newOwner, Hero oldOwner)
		{
			if (this.TargetAlley == alley && (newOwner == Hero.MainHero || oldOwner == Hero.MainHero))
			{
				this.UpdateAlleyStatus();
			}
		}

		// Token: 0x0600041E RID: 1054 RVA: 0x0001146B File Offset: 0x0000F66B
		public override void UpdatePosition(Camera missionCamera)
		{
			base.UpdatePositionWith(missionCamera, base.Target.GetPosition() + MissionNameMarkerHelper.DefaultHeightOffset);
		}

		// Token: 0x0600041F RID: 1055 RVA: 0x00011489 File Offset: 0x0000F689
		protected override TextObject GetName()
		{
			return base.Target.GetName();
		}

		// Token: 0x06000420 RID: 1056 RVA: 0x00011498 File Offset: 0x0000F698
		private void UpdateAlleyStatus()
		{
			if (this.TargetAlley != null)
			{
				Hero owner = this.TargetAlley.Owner;
				if (owner != null)
				{
					if (owner == Hero.MainHero)
					{
						base.NameType = "Friendly";
						base.IsFriendly = true;
						base.IsEnemy = false;
						return;
					}
					base.NameType = "Passage";
					base.IsFriendly = false;
					base.IsEnemy = true;
					return;
				}
				else
				{
					base.NameType = "Normal";
					base.IsFriendly = false;
					base.IsEnemy = false;
				}
			}
		}

		// Token: 0x04000221 RID: 545
		public readonly Alley TargetAlley;
	}
}
