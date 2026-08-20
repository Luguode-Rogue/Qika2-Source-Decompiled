using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer
{
	// Token: 0x0200008F RID: 143
	public class MultiplayerTeamPlayerAvatarButtonWidget : ButtonWidget
	{
		// Token: 0x060007D7 RID: 2007 RVA: 0x00016D69 File Offset: 0x00014F69
		public MultiplayerTeamPlayerAvatarButtonWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x060007D8 RID: 2008 RVA: 0x00016D7D File Offset: 0x00014F7D
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (!this._isInitialized && this.AvatarImage != null)
			{
				this._originalAvatarImageAlpha = this.AvatarImage.ReadOnlyBrush.GlobalAlphaFactor;
				this.UpdateGlobalAlpha();
				this._isInitialized = true;
			}
		}

		// Token: 0x060007D9 RID: 2009 RVA: 0x00016DBC File Offset: 0x00014FBC
		private void UpdateGlobalAlpha()
		{
			if (this._isInitialized)
			{
				float num = this.IsDead ? this.DeathAlphaFactor : 1f;
				float globalAlphaFactor = num * this._originalAvatarImageAlpha;
				this.SetGlobalAlphaRecursively(num);
				this.AvatarImage.Brush.GlobalAlphaFactor = globalAlphaFactor;
			}
		}

		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x060007DA RID: 2010 RVA: 0x00016E08 File Offset: 0x00015008
		// (set) Token: 0x060007DB RID: 2011 RVA: 0x00016E10 File Offset: 0x00015010
		[DataSourceProperty]
		public bool IsDead
		{
			get
			{
				return this._isDead;
			}
			set
			{
				if (this._isDead != value)
				{
					this._isDead = value;
					base.OnPropertyChanged(value, "IsDead");
					this.UpdateGlobalAlpha();
				}
			}
		}

		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x060007DC RID: 2012 RVA: 0x00016E34 File Offset: 0x00015034
		// (set) Token: 0x060007DD RID: 2013 RVA: 0x00016E3C File Offset: 0x0001503C
		[DataSourceProperty]
		public float DeathAlphaFactor
		{
			get
			{
				return this._deathAlphaFactor;
			}
			set
			{
				if (this._deathAlphaFactor != value)
				{
					this._deathAlphaFactor = value;
					base.OnPropertyChanged(value, "DeathAlphaFactor");
				}
			}
		}

		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x060007DE RID: 2014 RVA: 0x00016E5A File Offset: 0x0001505A
		// (set) Token: 0x060007DF RID: 2015 RVA: 0x00016E62 File Offset: 0x00015062
		[DataSourceProperty]
		public ImageIdentifierWidget AvatarImage
		{
			get
			{
				return this._avatarImage;
			}
			set
			{
				if (this._avatarImage != value)
				{
					this._avatarImage = value;
					base.OnPropertyChanged<ImageIdentifierWidget>(value, "AvatarImage");
				}
			}
		}

		// Token: 0x04000370 RID: 880
		private bool _isInitialized;

		// Token: 0x04000371 RID: 881
		private float _originalAvatarImageAlpha = 1f;

		// Token: 0x04000372 RID: 882
		private bool _isDead;

		// Token: 0x04000373 RID: 883
		private float _deathAlphaFactor;

		// Token: 0x04000374 RID: 884
		private ImageIdentifierWidget _avatarImage;
	}
}
