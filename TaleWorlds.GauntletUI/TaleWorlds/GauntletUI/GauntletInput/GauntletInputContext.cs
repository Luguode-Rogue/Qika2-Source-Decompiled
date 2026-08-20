using System;
using System.Numerics;
using TaleWorlds.InputSystem;

namespace TaleWorlds.GauntletUI.GauntletInput
{
	// Token: 0x0200004A RID: 74
	public class GauntletInputContext : IReadonlyInputContext
	{
		// Token: 0x06000458 RID: 1112 RVA: 0x00011DE3 File Offset: 0x0000FFE3
		public GauntletInputContext(IInputContext inputContext)
		{
			this._inputContext = inputContext;
		}

		// Token: 0x06000459 RID: 1113 RVA: 0x00011DF2 File Offset: 0x0000FFF2
		public bool GetIsMouseActive()
		{
			return this._inputContext.GetIsMouseActive();
		}

		// Token: 0x0600045A RID: 1114 RVA: 0x00011DFF File Offset: 0x0000FFFF
		public Vector2 GetMousePosition()
		{
			if (this._isMousePositionOverridden)
			{
				return this._overrideMousePosition;
			}
			return this._inputContext.GetPointerPosition();
		}

		// Token: 0x0600045B RID: 1115 RVA: 0x00011E1B File Offset: 0x0001001B
		public Vector2 GetMouseMovement()
		{
			return new Vector2(this._inputContext.GetMouseMoveX(), this._inputContext.GetMouseMoveY());
		}

		// Token: 0x0600045C RID: 1116 RVA: 0x00011E38 File Offset: 0x00010038
		public InputKey[] GetClickKeys()
		{
			return Input.GetClickKeys();
		}

		// Token: 0x0600045D RID: 1117 RVA: 0x00011E3F File Offset: 0x0001003F
		public InputKey[] GetAlternateClickKeys()
		{
			return new InputKey[]
			{
				InputKey.RightMouseButton
			};
		}

		// Token: 0x0600045E RID: 1118 RVA: 0x00011E4F File Offset: 0x0001004F
		public float GetMouseScrollDelta()
		{
			return this._inputContext.GetDeltaMouseScroll();
		}

		// Token: 0x0600045F RID: 1119 RVA: 0x00011E5C File Offset: 0x0001005C
		public Vector2 GetControllerLeftStickState()
		{
			return (Vector2)this._inputContext.GetControllerLeftStickState();
		}

		// Token: 0x06000460 RID: 1120 RVA: 0x00011E6E File Offset: 0x0001006E
		public Vector2 GetControllerRightStickState()
		{
			return (Vector2)this._inputContext.GetControllerRightStickState();
		}

		// Token: 0x06000461 RID: 1121 RVA: 0x00011E80 File Offset: 0x00010080
		public void SetMousePositionOverride(Vector2 mousePosition)
		{
			this._isMousePositionOverridden = true;
			this._overrideMousePosition = mousePosition;
		}

		// Token: 0x06000462 RID: 1122 RVA: 0x00011E90 File Offset: 0x00010090
		public void ResetMousePositionOverride()
		{
			this._isMousePositionOverridden = false;
		}

		// Token: 0x04000228 RID: 552
		private readonly IInputContext _inputContext;

		// Token: 0x04000229 RID: 553
		private bool _isMousePositionOverridden;

		// Token: 0x0400022A RID: 554
		private Vector2 _overrideMousePosition;
	}
}
