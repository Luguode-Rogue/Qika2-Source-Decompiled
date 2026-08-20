using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.SceneInformationPopupTypes;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace NavalDLC.SceneInformationPopupTypes
{
	// Token: 0x0200007F RID: 127
	public class NavalSaveSisterSceneNotificationItem : SceneNotificationData
	{
		// Token: 0x17000176 RID: 374
		// (get) Token: 0x0600090D RID: 2317 RVA: 0x0003F629 File Offset: 0x0003D829
		// (set) Token: 0x0600090E RID: 2318 RVA: 0x0003F631 File Offset: 0x0003D831
		public Hero MainHero { get; private set; }

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x0600090F RID: 2319 RVA: 0x0003F63A File Offset: 0x0003D83A
		// (set) Token: 0x06000910 RID: 2320 RVA: 0x0003F642 File Offset: 0x0003D842
		public Hero Sister { get; private set; }

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x06000911 RID: 2321 RVA: 0x0003F64B File Offset: 0x0003D84B
		public override string SceneID
		{
			get
			{
				return "cutscene_saving_sister";
			}
		}

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x06000912 RID: 2322 RVA: 0x0003F652 File Offset: 0x0003D852
		public override SceneNotificationData.RelevantContextType RelevantContext
		{
			get
			{
				return SceneNotificationData.RelevantContextType.Map;
			}
		}

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x06000913 RID: 2323 RVA: 0x0003F655 File Offset: 0x0003D855
		public override TextObject TitleText
		{
			get
			{
				return new TextObject("{=kpBuCL0h}The danger has passed. Your sister is now out of harm's way.", null);
			}
		}

		// Token: 0x06000914 RID: 2324 RVA: 0x0003F662 File Offset: 0x0003D862
		public NavalSaveSisterSceneNotificationItem(Hero mainHero, Hero sister, Action onCloseAction)
		{
			this.MainHero = mainHero;
			this.Sister = sister;
			this._onCloseAction = onCloseAction;
		}

		// Token: 0x06000915 RID: 2325 RVA: 0x0003F680 File Offset: 0x0003D880
		public override SceneNotificationData.SceneNotificationCharacter[] GetSceneNotificationCharacters()
		{
			new List<SceneNotificationData.SceneNotificationCharacter>();
			Equipment overridenEquipment = this.MainHero.BattleEquipment.Clone(false);
			CampaignSceneNotificationHelper.RemoveWeaponsFromEquipment(ref overridenEquipment, true, false);
			Equipment overridenEquipment2 = this.Sister.BattleEquipment.Clone(false);
			CampaignSceneNotificationHelper.RemoveWeaponsFromEquipment(ref overridenEquipment2, true, false);
			Equipment overridenEquipment3 = this.Sister.BattleEquipment.Clone(false);
			CampaignSceneNotificationHelper.RemoveWeaponsFromEquipment(ref overridenEquipment3, true, false);
			return new SceneNotificationData.SceneNotificationCharacter[]
			{
				CampaignSceneNotificationHelper.CreateNotificationCharacterFromHero(this.MainHero, overridenEquipment, false, default(BodyProperties), uint.MaxValue, uint.MaxValue, false),
				CampaignSceneNotificationHelper.CreateNotificationCharacterFromHero(this.Sister, overridenEquipment2, false, default(BodyProperties), uint.MaxValue, uint.MaxValue, false),
				CampaignSceneNotificationHelper.CreateNotificationCharacterFromHero(this.Sister, overridenEquipment3, false, default(BodyProperties), uint.MaxValue, uint.MaxValue, false)
			};
		}

		// Token: 0x06000916 RID: 2326 RVA: 0x0003F74A File Offset: 0x0003D94A
		public override void OnCloseAction()
		{
			base.OnCloseAction();
			Action onCloseAction = this._onCloseAction;
			if (onCloseAction == null)
			{
				return;
			}
			onCloseAction();
		}

		// Token: 0x0400053B RID: 1339
		private readonly Action _onCloseAction;
	}
}
