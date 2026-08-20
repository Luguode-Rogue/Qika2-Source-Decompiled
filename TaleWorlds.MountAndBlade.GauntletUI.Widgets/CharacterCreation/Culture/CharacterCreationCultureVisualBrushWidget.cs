using System;
using System.Collections.Generic;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.TwoDimension;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.CharacterCreation.Culture
{
	// Token: 0x02000189 RID: 393
	public class CharacterCreationCultureVisualBrushWidget : BrushWidget
	{
		// Token: 0x1700073A RID: 1850
		// (get) Token: 0x0600146D RID: 5229 RVA: 0x00037B1A File Offset: 0x00035D1A
		// (set) Token: 0x0600146E RID: 5230 RVA: 0x00037B22 File Offset: 0x00035D22
		public bool UseSmallVisuals { get; set; } = true;

		// Token: 0x1700073B RID: 1851
		// (get) Token: 0x0600146F RID: 5231 RVA: 0x00037B2B File Offset: 0x00035D2B
		// (set) Token: 0x06001470 RID: 5232 RVA: 0x00037B33 File Offset: 0x00035D33
		public ParallaxItemBrushWidget Layer1Widget { get; set; }

		// Token: 0x1700073C RID: 1852
		// (get) Token: 0x06001471 RID: 5233 RVA: 0x00037B3C File Offset: 0x00035D3C
		// (set) Token: 0x06001472 RID: 5234 RVA: 0x00037B44 File Offset: 0x00035D44
		public ParallaxItemBrushWidget Layer2Widget { get; set; }

		// Token: 0x1700073D RID: 1853
		// (get) Token: 0x06001473 RID: 5235 RVA: 0x00037B4D File Offset: 0x00035D4D
		// (set) Token: 0x06001474 RID: 5236 RVA: 0x00037B55 File Offset: 0x00035D55
		public ParallaxItemBrushWidget Layer3Widget { get; set; }

		// Token: 0x1700073E RID: 1854
		// (get) Token: 0x06001475 RID: 5237 RVA: 0x00037B5E File Offset: 0x00035D5E
		// (set) Token: 0x06001476 RID: 5238 RVA: 0x00037B66 File Offset: 0x00035D66
		public ParallaxItemBrushWidget Layer4Widget { get; set; }

		// Token: 0x06001477 RID: 5239 RVA: 0x00037B6F File Offset: 0x00035D6F
		public CharacterCreationCultureVisualBrushWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06001478 RID: 5240 RVA: 0x00037B88 File Offset: 0x00035D88
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (this._isFirstFrame)
			{
				this._alphaTarget = (float)(string.IsNullOrEmpty(this.CurrentCultureId) ? 0 : 1);
				this.SetGlobalAlphaRecursively(this._alphaTarget);
				ParallaxItemBrushWidget layer1Widget = this.Layer1Widget;
				if (layer1Widget != null)
				{
					layer1Widget.RegisterBrushStatesOfWidget();
				}
				ParallaxItemBrushWidget layer2Widget = this.Layer2Widget;
				if (layer2Widget != null)
				{
					layer2Widget.RegisterBrushStatesOfWidget();
				}
				ParallaxItemBrushWidget layer3Widget = this.Layer3Widget;
				if (layer3Widget != null)
				{
					layer3Widget.RegisterBrushStatesOfWidget();
				}
				ParallaxItemBrushWidget layer4Widget = this.Layer4Widget;
				if (layer4Widget != null)
				{
					layer4Widget.RegisterBrushStatesOfWidget();
				}
				this._isFirstFrame = false;
			}
			this.SetGlobalAlphaRecursively(Mathf.Lerp(base.ReadOnlyBrush.GlobalAlphaFactor, this._alphaTarget, dt * 10f));
		}

		// Token: 0x06001479 RID: 5241 RVA: 0x00037C38 File Offset: 0x00035E38
		private void SetCultureVisual(string newCultureId)
		{
			if (string.IsNullOrEmpty(newCultureId))
			{
				this._alphaTarget = 0f;
				return;
			}
			if (this.UseSmallVisuals)
			{
				Sprite sprite = base.Context.SpriteData.GetSprite("CharacterCreation\\Culture\\" + newCultureId);
				if (sprite == null)
				{
					sprite = base.Context.SpriteData.GetSprite("CharacterCreation\\Culture\\blank_culture");
				}
				using (Dictionary<string, Style>.ValueCollection.Enumerator enumerator = base.Brush.Styles.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						Style style = enumerator.Current;
						StyleLayer[] layers = style.GetLayers();
						for (int i = 0; i < layers.Length; i++)
						{
							layers[i].Sprite = sprite;
						}
					}
					goto IL_EC;
				}
			}
			ParallaxItemBrushWidget layer1Widget = this.Layer1Widget;
			if (layer1Widget != null)
			{
				layer1Widget.SetState(newCultureId);
			}
			ParallaxItemBrushWidget layer2Widget = this.Layer2Widget;
			if (layer2Widget != null)
			{
				layer2Widget.SetState(newCultureId);
			}
			ParallaxItemBrushWidget layer3Widget = this.Layer3Widget;
			if (layer3Widget != null)
			{
				layer3Widget.SetState(newCultureId);
			}
			ParallaxItemBrushWidget layer4Widget = this.Layer4Widget;
			if (layer4Widget != null)
			{
				layer4Widget.SetState(newCultureId);
			}
			IL_EC:
			this._alphaTarget = 1f;
		}

		// Token: 0x1700073F RID: 1855
		// (get) Token: 0x0600147A RID: 5242 RVA: 0x00037D4C File Offset: 0x00035F4C
		// (set) Token: 0x0600147B RID: 5243 RVA: 0x00037D54 File Offset: 0x00035F54
		[Editor(false)]
		public string CurrentCultureId
		{
			get
			{
				return this._currentCultureId;
			}
			set
			{
				if (this._currentCultureId != value)
				{
					this._currentCultureId = value;
					base.OnPropertyChanged<string>(value, "CurrentCultureId");
					this.SetCultureVisual(value);
					this.SetGlobalAlphaRecursively(1f);
				}
			}
		}

		// Token: 0x17000740 RID: 1856
		// (get) Token: 0x0600147C RID: 5244 RVA: 0x00037D89 File Offset: 0x00035F89
		// (set) Token: 0x0600147D RID: 5245 RVA: 0x00037D91 File Offset: 0x00035F91
		[Editor(false)]
		public bool IsBig
		{
			get
			{
				return this._isBig;
			}
			set
			{
				if (this._isBig != value)
				{
					this._isBig = value;
					base.OnPropertyChanged(value, "IsBig");
				}
			}
		}

		// Token: 0x04000948 RID: 2376
		private float _alphaTarget;

		// Token: 0x04000949 RID: 2377
		private bool _isFirstFrame = true;

		// Token: 0x0400094A RID: 2378
		private string _currentCultureId;

		// Token: 0x0400094B RID: 2379
		private bool _isBig;
	}
}
