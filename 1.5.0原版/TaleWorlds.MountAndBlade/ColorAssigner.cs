using System;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000330 RID: 816
	[ScriptComponentParams("ship_visual_only", "ShipColorAssigner")]
	public class ColorAssigner : ScriptComponentBehavior
	{
		// Token: 0x170008A5 RID: 2213
		// (get) Token: 0x06002E51 RID: 11857 RVA: 0x000B34A1 File Offset: 0x000B16A1
		public Color ShipColor
		{
			get
			{
				return this._color;
			}
		}

		// Token: 0x170008A6 RID: 2214
		// (get) Token: 0x06002E52 RID: 11858 RVA: 0x000B34A9 File Offset: 0x000B16A9
		public Color RamDebrisColor
		{
			get
			{
				return this._ramDebrisColor;
			}
		}

		// Token: 0x06002E54 RID: 11860 RVA: 0x000B34DA File Offset: 0x000B16DA
		protected internal override void OnInit()
		{
			base.OnInit();
			this.SetColor(base.GameEntity);
		}

		// Token: 0x06002E55 RID: 11861 RVA: 0x000B34EE File Offset: 0x000B16EE
		protected internal override void OnEditorInit()
		{
			base.OnEditorInit();
			this.SetColor(base.GameEntity);
		}

		// Token: 0x06002E56 RID: 11862 RVA: 0x000B3502 File Offset: 0x000B1702
		protected internal override void OnEditorVariableChanged(string variableName)
		{
			if (variableName == "Set Colors" || variableName == "Factor Color")
			{
				this.SetColor(base.GameEntity);
			}
		}

		// Token: 0x06002E57 RID: 11863 RVA: 0x000B352A File Offset: 0x000B172A
		public void SetColor(WeakGameEntity entity)
		{
			entity.SetColorToAllMeshesWithTagRecursive(this._color.ToUnsignedInteger(), "auto_factor_color");
		}

		// Token: 0x04001252 RID: 4690
		[EditableScriptComponentVariable(true, "Factor Color")]
		private Color _color = Color.White;

		// Token: 0x04001253 RID: 4691
		[EditableScriptComponentVariable(true, "Ram Debris Color")]
		private Color _ramDebrisColor = Color.White;

		// Token: 0x04001254 RID: 4692
		[EditableScriptComponentVariable(true, "Set Colors")]
		private SimpleButton _refreshButton = new SimpleButton();
	}
}
