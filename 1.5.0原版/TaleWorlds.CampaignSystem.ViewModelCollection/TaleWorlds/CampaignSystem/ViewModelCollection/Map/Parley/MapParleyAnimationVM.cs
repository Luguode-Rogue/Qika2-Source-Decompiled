using System;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.ViewModelCollection.Map.Parley
{
	// Token: 0x02000037 RID: 55
	public class MapParleyAnimationVM : ViewModel
	{
		// Token: 0x0600057F RID: 1407 RVA: 0x0001E15A File Offset: 0x0001C35A
		public MapParleyAnimationVM(PartyBase parleyedParty, float animationDuration)
		{
			this._parleyedParty = parleyedParty;
			this.AnimationDuration = animationDuration;
			this.RefreshValues();
		}

		// Token: 0x06000580 RID: 1408 RVA: 0x0001E187 File Offset: 0x0001C387
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.ParleyTextObj.SetTextVariable("PARTY_NAME", this._parleyedParty.Name);
			this.ParleyText = this.ParleyTextObj.ToString();
		}

		// Token: 0x06000581 RID: 1409 RVA: 0x0001E1BC File Offset: 0x0001C3BC
		public override void OnFinalize()
		{
			base.OnFinalize();
			this._parleyedParty = null;
		}

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x06000582 RID: 1410 RVA: 0x0001E1CB File Offset: 0x0001C3CB
		// (set) Token: 0x06000583 RID: 1411 RVA: 0x0001E1D3 File Offset: 0x0001C3D3
		[DataSourceProperty]
		public string ParleyText
		{
			get
			{
				return this._parleyText;
			}
			set
			{
				if (this._parleyText != value)
				{
					this._parleyText = value;
					base.OnPropertyChangedWithValue<string>(value, "ParleyText");
				}
			}
		}

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x06000584 RID: 1412 RVA: 0x0001E1F6 File Offset: 0x0001C3F6
		// (set) Token: 0x06000585 RID: 1413 RVA: 0x0001E1FE File Offset: 0x0001C3FE
		[DataSourceProperty]
		public float AnimationDuration
		{
			get
			{
				return this._animationDuration;
			}
			set
			{
				if (this._animationDuration != value)
				{
					this._animationDuration = value;
					base.OnPropertyChangedWithValue(value, "AnimationDuration");
				}
			}
		}

		// Token: 0x04000259 RID: 601
		private readonly TextObject ParleyTextObj = new TextObject("{=LZbHWkCB}Parleying with {PARTY_NAME}", null);

		// Token: 0x0400025A RID: 602
		private PartyBase _parleyedParty;

		// Token: 0x0400025B RID: 603
		private string _parleyText;

		// Token: 0x0400025C RID: 604
		private float _animationDuration;
	}
}
