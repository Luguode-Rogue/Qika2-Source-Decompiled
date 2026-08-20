using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ViewModelCollection;
using TaleWorlds.Core.ViewModelCollection.ImageIdentifiers;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SandBox.ViewModelCollection.Nameplate
{
	// Token: 0x0200001B RID: 27
	public class PartyPlayerNameplateVM : PartyNameplateVM
	{
		// Token: 0x060002A7 RID: 679 RVA: 0x0000BC93 File Offset: 0x00009E93
		public PartyPlayerNameplateVM()
		{
			this.IsMainParty = true;
		}

		// Token: 0x060002A8 RID: 680 RVA: 0x0000BCB0 File Offset: 0x00009EB0
		public void InitializePlayerNameplate(Action resetCamera)
		{
			this._isPartyHeroVisualDirty = true;
			this._resetCamera = resetCamera;
			bool isPrisonerBind;
			if (this.IsMainParty && base.Party.LeaderHero == null)
			{
				Hero mainHero = Hero.MainHero;
				isPrisonerBind = (mainHero != null && mainHero.IsAlive);
			}
			else
			{
				isPrisonerBind = false;
			}
			this._isPrisonerBind = isPrisonerBind;
			this.MainHeroVisual = new CharacterImageIdentifierVM(CampaignUIHelper.GetCharacterCode(Hero.MainHero.CharacterObject, false));
		}

		// Token: 0x060002A9 RID: 681 RVA: 0x0000BD15 File Offset: 0x00009F15
		public override void Clear()
		{
			base.Clear();
			base.IsInSettlement = true;
			base.IsVisibleOnMap = false;
			this.MainHeroVisual = null;
		}

		// Token: 0x060002AA RID: 682 RVA: 0x0000BD34 File Offset: 0x00009F34
		public override void RefreshDynamicProperties(bool forceUpdate)
		{
			base.RefreshDynamicProperties(forceUpdate);
			if ((this.IsMainParty && MathF.Abs(Hero.MainHero.Age - this._latestMainHeroAge) >= 1f) || forceUpdate)
			{
				this._latestMainHeroAge = Hero.MainHero.Age;
				this._isPartyHeroVisualDirty = true;
			}
			if (this._isPartyHeroVisualDirty || forceUpdate)
			{
				this._mainHeroVisualBind = new CharacterImageIdentifierVM(SandBoxUIHelper.GetCharacterCode(Hero.MainHero.CharacterObject, false));
				this._isPartyHeroVisualDirty = false;
			}
			bool isPrisonerBind;
			if (this.IsMainParty && base.Party.LeaderHero == null)
			{
				Hero mainHero = Hero.MainHero;
				isPrisonerBind = (mainHero != null && mainHero.IsAlive);
			}
			else
			{
				isPrisonerBind = false;
			}
			this._isPrisonerBind = isPrisonerBind;
		}

		// Token: 0x060002AB RID: 683 RVA: 0x0000BDE9 File Offset: 0x00009FE9
		public override void RefreshBinding()
		{
			base.RefreshBinding();
			this.IsPrisoner = this._isPrisonerBind;
		}

		// Token: 0x060002AC RID: 684 RVA: 0x0000BE00 File Offset: 0x0000A000
		public override void RefreshPosition()
		{
			Vec3 vec = (base.Party.Position + base.Party.EventPositionAdder).AsVec3();
			Vec3 worldSpacePosition = vec + new Vec3(0f, 0f, 0.8f, -1f);
			this._latestX = 0f;
			this._latestY = 0f;
			this._latestW = 0f;
			MBWindowManager.WorldToScreenInsideUsableArea(this._mapCamera, vec, ref this._latestX, ref this._latestY, ref this._latestW);
			this._partyPositionBind = new Vec2(this._latestX, this._latestY);
			this._isHighBind = (this._mapCamera.Position.Distance(vec) >= 110f);
			this._isBehindBind = (this._latestW < 0f);
			MBWindowManager.WorldToScreenInsideUsableArea(this._mapCamera, worldSpacePosition, ref this._latestX, ref this._latestY, ref this._latestW);
			this._headPositionBind = new Vec2(this._latestX, this._latestY);
			base.DistanceToCamera = vec.Distance(this._mapCamera.Position);
		}

		// Token: 0x060002AD RID: 685 RVA: 0x0000BF2D File Offset: 0x0000A12D
		public void ExecuteSetCameraPosition()
		{
			this._resetCamera();
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x060002AE RID: 686 RVA: 0x0000BF3A File Offset: 0x0000A13A
		// (set) Token: 0x060002AF RID: 687 RVA: 0x0000BF42 File Offset: 0x0000A142
		[DataSourceProperty]
		public bool IsMainParty
		{
			get
			{
				return this._isMainParty;
			}
			set
			{
				if (value != this._isMainParty)
				{
					this._isMainParty = value;
					base.OnPropertyChangedWithValue(value, "IsMainParty");
				}
			}
		}

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x060002B0 RID: 688 RVA: 0x0000BF60 File Offset: 0x0000A160
		// (set) Token: 0x060002B1 RID: 689 RVA: 0x0000BF68 File Offset: 0x0000A168
		[DataSourceProperty]
		public bool IsPrisoner
		{
			get
			{
				return this._isPrisoner;
			}
			set
			{
				if (value != this._isPrisoner)
				{
					this._isPrisoner = value;
					base.OnPropertyChangedWithValue(value, "IsPrisoner");
				}
			}
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x060002B2 RID: 690 RVA: 0x0000BF86 File Offset: 0x0000A186
		// (set) Token: 0x060002B3 RID: 691 RVA: 0x0000BF8E File Offset: 0x0000A18E
		[DataSourceProperty]
		public CharacterImageIdentifierVM MainHeroVisual
		{
			get
			{
				return this._mainHeroVisual;
			}
			set
			{
				if (value != this._mainHeroVisual)
				{
					this._mainHeroVisual = value;
					base.OnPropertyChangedWithValue<CharacterImageIdentifierVM>(value, "MainHeroVisual");
				}
			}
		}

		// Token: 0x04000154 RID: 340
		private float _latestMainHeroAge = -1f;

		// Token: 0x04000155 RID: 341
		private bool _isPartyHeroVisualDirty;

		// Token: 0x04000156 RID: 342
		private Action _resetCamera;

		// Token: 0x04000157 RID: 343
		private CharacterImageIdentifierVM _mainHeroVisualBind;

		// Token: 0x04000158 RID: 344
		private bool _isPrisonerBind;

		// Token: 0x04000159 RID: 345
		private bool _isMainParty;

		// Token: 0x0400015A RID: 346
		private bool _isPrisoner;

		// Token: 0x0400015B RID: 347
		private CharacterImageIdentifierVM _mainHeroVisual;
	}
}
