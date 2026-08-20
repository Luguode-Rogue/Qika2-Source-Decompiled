using System;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.InputSystem;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade.Objects.Siege;

namespace TaleWorlds.MountAndBlade.Objects.Usables
{
	// Token: 0x020003AF RID: 943
	public class SiegeMachineStonePile : UsableMachine, ISpawnable
	{
		// Token: 0x060035AC RID: 13740 RVA: 0x000DD2A5 File Offset: 0x000DB4A5
		protected internal override void OnInit()
		{
			base.OnInit();
		}

		// Token: 0x060035AD RID: 13741 RVA: 0x000DD2B0 File Offset: 0x000DB4B0
		public override TextObject GetActionTextForStandingPoint(UsableMissionObject usableGameObject)
		{
			if (usableGameObject.GameEntity.HasTag(this.AmmoPickUpTag))
			{
				TextObject textObject = new TextObject("{=jfcceEoE}{PILE_TYPE} Pile", null);
				textObject.SetTextVariable("PILE_TYPE", new TextObject("{=1CPdu9K0}Stone", null));
				return textObject;
			}
			return null;
		}

		// Token: 0x060035AE RID: 13742 RVA: 0x000DD2F7 File Offset: 0x000DB4F7
		public override TextObject GetDescriptionText(WeakGameEntity gameEntity)
		{
			if (gameEntity.HasTag(this.AmmoPickUpTag))
			{
				TextObject textObject = new TextObject("{=bNYm3K6b}{KEY} Pick Up", null);
				textObject.SetTextVariable("KEY", HyperlinkTexts.GetKeyHyperlinkText(HotKeyManager.GetHotKeyId("CombatHotKeyCategory", 13), 1f));
				return textObject;
			}
			return null;
		}

		// Token: 0x060035AF RID: 13743 RVA: 0x000DD337 File Offset: 0x000DB537
		public void SetSpawnedFromSpawner()
		{
			this._spawnedFromSpawner = true;
		}

		// Token: 0x060035B0 RID: 13744 RVA: 0x000DD340 File Offset: 0x000DB540
		public override OrderType GetOrder(BattleSideEnum side)
		{
			return OrderType.None;
		}

		// Token: 0x040016CB RID: 5835
		private bool _spawnedFromSpawner;
	}
}
