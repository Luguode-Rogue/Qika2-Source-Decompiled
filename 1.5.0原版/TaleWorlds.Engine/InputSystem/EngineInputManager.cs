using System;
using TaleWorlds.Engine.Options;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;

namespace TaleWorlds.Engine.InputSystem
{
	// Token: 0x020000AF RID: 175
	public class EngineInputManager : IInputManager
	{
		// Token: 0x06000FA0 RID: 4000 RVA: 0x00013A84 File Offset: 0x00011C84
		float IInputManager.GetMousePositionX()
		{
			return EngineApplicationInterface.IInput.GetMousePositionX();
		}

		// Token: 0x06000FA1 RID: 4001 RVA: 0x00013A90 File Offset: 0x00011C90
		float IInputManager.GetMousePositionY()
		{
			return EngineApplicationInterface.IInput.GetMousePositionY();
		}

		// Token: 0x06000FA2 RID: 4002 RVA: 0x00013A9C File Offset: 0x00011C9C
		float IInputManager.GetMouseScrollValue()
		{
			return EngineApplicationInterface.IInput.GetMouseScrollValue();
		}

		// Token: 0x06000FA3 RID: 4003 RVA: 0x00013AA8 File Offset: 0x00011CA8
		bool IInputManager.IsMouseActive()
		{
			return EngineApplicationInterface.IInput.IsMouseActive();
		}

		// Token: 0x06000FA4 RID: 4004 RVA: 0x00013AB4 File Offset: 0x00011CB4
		bool IInputManager.IsControllerConnected()
		{
			return EngineApplicationInterface.IInput.IsControllerConnected();
		}

		// Token: 0x06000FA5 RID: 4005 RVA: 0x00013AC0 File Offset: 0x00011CC0
		void IInputManager.PressKey(InputKey key)
		{
			EngineApplicationInterface.IInput.PressKey(key);
		}

		// Token: 0x06000FA6 RID: 4006 RVA: 0x00013ACD File Offset: 0x00011CCD
		void IInputManager.ClearKeys()
		{
			EngineApplicationInterface.IInput.ClearKeys();
		}

		// Token: 0x06000FA7 RID: 4007 RVA: 0x00013AD9 File Offset: 0x00011CD9
		int IInputManager.GetVirtualKeyCode(InputKey key)
		{
			return EngineApplicationInterface.IInput.GetVirtualKeyCode(key);
		}

		// Token: 0x06000FA8 RID: 4008 RVA: 0x00013AE6 File Offset: 0x00011CE6
		void IInputManager.SetClipboardText(string text)
		{
			EngineApplicationInterface.IInput.SetClipboardText(text);
		}

		// Token: 0x06000FA9 RID: 4009 RVA: 0x00013AF3 File Offset: 0x00011CF3
		string IInputManager.GetClipboardText()
		{
			return EngineApplicationInterface.IInput.GetClipboardText();
		}

		// Token: 0x06000FAA RID: 4010 RVA: 0x00013AFF File Offset: 0x00011CFF
		float IInputManager.GetMouseMoveX()
		{
			return EngineApplicationInterface.IInput.GetMouseMoveX();
		}

		// Token: 0x06000FAB RID: 4011 RVA: 0x00013B0B File Offset: 0x00011D0B
		float IInputManager.GetMouseMoveY()
		{
			return EngineApplicationInterface.IInput.GetMouseMoveY();
		}

		// Token: 0x06000FAC RID: 4012 RVA: 0x00013B17 File Offset: 0x00011D17
		float IInputManager.GetNormalizedMouseMoveX()
		{
			return EngineApplicationInterface.IInput.GetMouseMoveX() / Screen.RealScreenResolutionWidth;
		}

		// Token: 0x06000FAD RID: 4013 RVA: 0x00013B29 File Offset: 0x00011D29
		float IInputManager.GetNormalizedMouseMoveY()
		{
			return EngineApplicationInterface.IInput.GetMouseMoveY() / Screen.RealScreenResolutionHeight;
		}

		// Token: 0x06000FAE RID: 4014 RVA: 0x00013B3B File Offset: 0x00011D3B
		float IInputManager.GetGyroX()
		{
			return EngineApplicationInterface.IInput.GetGyroX();
		}

		// Token: 0x06000FAF RID: 4015 RVA: 0x00013B47 File Offset: 0x00011D47
		float IInputManager.GetGyroY()
		{
			return EngineApplicationInterface.IInput.GetGyroY();
		}

		// Token: 0x06000FB0 RID: 4016 RVA: 0x00013B53 File Offset: 0x00011D53
		float IInputManager.GetGyroZ()
		{
			return EngineApplicationInterface.IInput.GetGyroZ();
		}

		// Token: 0x06000FB1 RID: 4017 RVA: 0x00013B5F File Offset: 0x00011D5F
		float IInputManager.GetMouseSensitivity()
		{
			return EngineApplicationInterface.IInput.GetMouseSensitivity();
		}

		// Token: 0x06000FB2 RID: 4018 RVA: 0x00013B6B File Offset: 0x00011D6B
		float IInputManager.GetMouseDeltaZ()
		{
			return EngineApplicationInterface.IInput.GetMouseDeltaZ();
		}

		// Token: 0x06000FB3 RID: 4019 RVA: 0x00013B77 File Offset: 0x00011D77
		void IInputManager.UpdateKeyData(byte[] keyData)
		{
			EngineApplicationInterface.IInput.UpdateKeyData(keyData);
		}

		// Token: 0x06000FB4 RID: 4020 RVA: 0x00013B84 File Offset: 0x00011D84
		Vec2 IInputManager.GetKeyState(InputKey key)
		{
			return EngineApplicationInterface.IInput.GetKeyState(key);
		}

		// Token: 0x06000FB5 RID: 4021 RVA: 0x00013B91 File Offset: 0x00011D91
		bool IInputManager.IsKeyPressed(InputKey key)
		{
			return EngineApplicationInterface.IInput.IsKeyPressed(key);
		}

		// Token: 0x06000FB6 RID: 4022 RVA: 0x00013B9E File Offset: 0x00011D9E
		bool IInputManager.IsKeyDown(InputKey key)
		{
			return EngineApplicationInterface.IInput.IsKeyDown(key);
		}

		// Token: 0x06000FB7 RID: 4023 RVA: 0x00013BAB File Offset: 0x00011DAB
		bool IInputManager.IsKeyDownImmediate(InputKey key)
		{
			return EngineApplicationInterface.IInput.IsKeyDownImmediate(key);
		}

		// Token: 0x06000FB8 RID: 4024 RVA: 0x00013BB8 File Offset: 0x00011DB8
		bool IInputManager.IsKeyReleased(InputKey key)
		{
			return EngineApplicationInterface.IInput.IsKeyReleased(key);
		}

		// Token: 0x06000FB9 RID: 4025 RVA: 0x00013BC5 File Offset: 0x00011DC5
		Vec2 IInputManager.GetResolution()
		{
			return Screen.RealScreenResolution;
		}

		// Token: 0x06000FBA RID: 4026 RVA: 0x00013BCC File Offset: 0x00011DCC
		Vec2 IInputManager.GetDesktopResolution()
		{
			return Screen.DesktopResolution;
		}

		// Token: 0x06000FBB RID: 4027 RVA: 0x00013BD4 File Offset: 0x00011DD4
		void IInputManager.SetCursorPosition(int x, int y)
		{
			float num = 1f;
			float num2 = 1f;
			if (NativeOptions.GetConfig(NativeOptions.NativeOptionsType.DisplayMode) != 0f)
			{
				num = Input.DesktopResolution.X / Input.Resolution.X;
				num2 = Input.DesktopResolution.Y / Input.Resolution.Y;
			}
			EngineApplicationInterface.IInput.SetCursorPosition((int)((float)x * num), (int)((float)y * num2));
		}

		// Token: 0x06000FBC RID: 4028 RVA: 0x00013C49 File Offset: 0x00011E49
		void IInputManager.SetCursorFriction(float frictionValue)
		{
			EngineApplicationInterface.IInput.SetCursorFrictionValue(frictionValue);
		}

		// Token: 0x06000FBD RID: 4029 RVA: 0x00013C58 File Offset: 0x00011E58
		InputKey[] IInputManager.GetClickKeys()
		{
			InputKey inputKey = EngineApplicationInterface.IScreen.IsEnterButtonCross() ? InputKey.ControllerRDown : InputKey.ControllerRRight;
			if (NativeOptions.GetConfig(NativeOptions.NativeOptionsType.EnableTouchpadMouse) != 0f)
			{
				return new InputKey[]
				{
					InputKey.LeftMouseButton,
					inputKey,
					InputKey.ControllerLOptionTap
				};
			}
			return new InputKey[]
			{
				InputKey.LeftMouseButton,
				inputKey
			};
		}

		// Token: 0x06000FBE RID: 4030 RVA: 0x00013CB9 File Offset: 0x00011EB9
		public void SetRumbleEffect(float[] lowFrequencyLevels, float[] lowFrequencyDurations, int numLowFrequencyElements, float[] highFrequencyLevels, float[] highFrequencyDurations, int numHighFrequencyElements)
		{
			EngineApplicationInterface.IInput.SetRumbleEffect(lowFrequencyLevels, lowFrequencyDurations, numLowFrequencyElements, highFrequencyLevels, highFrequencyDurations, numHighFrequencyElements);
		}

		// Token: 0x06000FBF RID: 4031 RVA: 0x00013CCE File Offset: 0x00011ECE
		public void SetTriggerFeedback(byte leftTriggerPosition, byte leftTriggerStrength, byte rightTriggerPosition, byte rightTriggerStrength)
		{
			EngineApplicationInterface.IInput.SetTriggerFeedback(leftTriggerPosition, leftTriggerStrength, rightTriggerPosition, rightTriggerStrength);
		}

		// Token: 0x06000FC0 RID: 4032 RVA: 0x00013CDF File Offset: 0x00011EDF
		public void SetTriggerWeaponEffect(byte leftStartPosition, byte leftEnd_position, byte leftStrength, byte rightStartPosition, byte rightEndPosition, byte rightStrength)
		{
			EngineApplicationInterface.IInput.SetTriggerWeaponEffect(leftStartPosition, leftEnd_position, leftStrength, rightStartPosition, rightEndPosition, rightStrength);
		}

		// Token: 0x06000FC1 RID: 4033 RVA: 0x00013CF4 File Offset: 0x00011EF4
		public void SetTriggerVibration(float[] leftTriggerAmplitudes, float[] leftTriggerFrequencies, float[] leftTriggerDurations, int numLeftTriggerElements, float[] rightTriggerAmplitudes, float[] rightTriggerFrequencies, float[] rightTriggerDurations, int numRightTriggerElements)
		{
			EngineApplicationInterface.IInput.SetTriggerVibration(leftTriggerAmplitudes, leftTriggerFrequencies, leftTriggerDurations, numLeftTriggerElements, rightTriggerAmplitudes, rightTriggerFrequencies, rightTriggerDurations, numRightTriggerElements);
		}

		// Token: 0x06000FC2 RID: 4034 RVA: 0x00013D18 File Offset: 0x00011F18
		public void SetLightbarColor(float red, float green, float blue)
		{
			EngineApplicationInterface.IInput.SetLightbarColor(red, green, blue);
		}

		// Token: 0x06000FC3 RID: 4035 RVA: 0x00013D27 File Offset: 0x00011F27
		Input.ControllerTypes IInputManager.GetControllerType()
		{
			return (Input.ControllerTypes)EngineApplicationInterface.IInput.GetControllerType();
		}

		// Token: 0x06000FC4 RID: 4036 RVA: 0x00013D33 File Offset: 0x00011F33
		bool IInputManager.IsAnyTouchActive()
		{
			return EngineApplicationInterface.IInput.IsAnyTouchActive();
		}
	}
}
