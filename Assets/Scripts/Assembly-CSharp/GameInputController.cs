using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class GameInputController : MonoBehaviour, IJoystickListener
{
	public static GameInputController instance;

	public JoystickController myJoystick;

	public Vector2 mouseDelta = Vector2.zero;

	public RectTransform shootBtnRect;

	public Text mouseDeltaTestLabel;

	private Vector2 joystickDelta = Vector2.zero;

	public ShootBtnMode shootBtnMode;

	public LongTapButton shootLongTapBtn;

	public GameObject shootNormalBtn;

	public GameObject sniperModeBtn;

	[SerializeField]
	private Toggle autoshootToggle;

	public static Action RotationStarted;

	public static Action RotationFinished;

	[HideInInspector]
	public Vector2 moveOffset;

	private Vector2 baseMoveOffset;

	public bool autoshootEnabled;

	public static Action<bool> AutoshootToggled;

	private float _inwWidthGrad;

	private float _inwHeightGrad;

	private int fingerId = -1;

	private Vector3 startTouchPos;

	private bool isMousePressed;

	public Vector3 prevTouchPos = Vector3.zero;

	public Vector3 curTouchPos = Vector3.zero;

	private float shootBtnDownTime;

	private float jumpBtnDownTime;

	private void Awake()
	{
		instance = this;
		myJoystick.myInputListener = this;
		EnterSniperMode(false);
		autoshootEnabled = StorageController.AutoshootEnabled;
		autoshootToggle.isOn = autoshootEnabled;
		shootNormalBtn.SetActive(!autoshootEnabled);
	}

	private IEnumerator start()
	{
		GameController.MatchFinidhed += StopAll;
		yield return null;
	}

	private void OnDestroy()
	{
		GameController.MatchFinidhed -= StopAll;
	}

	private bool plusHardwareControls;
	private bool plusHardwareControlsDetected;
	private Vector2 plusMouseLookDelta;
	private const float PlusMouseSensitivity = 2.2f;
	private const float PlusPadLookSensitivity = 95f;

	private void Update()
	{
		UpdatePlusHardwareControls();
		if (!plusHardwareControls)
		{
			UpdateMouseDeltaMove();
		}
	}

	private bool PlusInventoryIsOpen()
	{
		return GameWindow.instance != null && GameWindow.instance.inventaryWidget != null && GameWindow.instance.inventaryWidget.IsOpen;
	}

	private bool PlusHasConnectedGamepad()
	{
		string[] names = Input.GetJoystickNames();
		for (int i = 0; i < names.Length; i++)
		{
			if (!string.IsNullOrEmpty(names[i])) return true;
		}
		return false;
	}

	private void UpdatePlusHardwareControls()
	{
		bool gamepadConnected = PlusHasConnectedGamepad();
		bool keyboardActivity = Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.Q) || Input.GetKey(KeyCode.R) || Input.GetKey(KeyCode.Space) || Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift) || Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.Alpha1) || Input.GetKey(KeyCode.Alpha2) || Input.GetKey(KeyCode.Alpha3) || Input.GetKey(KeyCode.Alpha4) || Input.GetKey(KeyCode.Alpha5) || Input.GetKey(KeyCode.Alpha6) || Input.GetKey(KeyCode.Alpha7) || Input.GetKey(KeyCode.Alpha8) || Input.GetKey(KeyCode.Alpha9);
		bool mouseAvailable = Input.mousePresent && Input.touchCount == 0 && (Mathf.Abs(Input.GetAxisRaw("Mouse X")) > 0.01f || Mathf.Abs(Input.GetAxisRaw("Mouse Y")) > 0.01f || Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1));
		if (gamepadConnected || mouseAvailable || keyboardActivity) plusHardwareControlsDetected = true;
		plusHardwareControls = !GameController.isMobile || plusHardwareControlsDetected;
		if (GameWindow.instance != null && GameWindow.instance.PlayerControlsPanel != null)
			GameWindow.instance.PlayerControlsPanel.gameObject.SetActive(!plusHardwareControls);
		if (!plusHardwareControls || GameController.instance == null || GameController.instance.OurPlayer == null)
		{
			if (!plusHardwareControls) { Cursor.lockState = CursorLockMode.None; Cursor.visible = true; }
			return;
		}

		CharacterMotor player = GameController.instance.OurPlayer;
		bool inventoryOpen = PlusInventoryIsOpen();

		if (inventoryOpen)
		{
			Cursor.lockState = CursorLockMode.None;
			Cursor.visible = true;
			player.moveNormalDir = Vector2.zero;
			if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Q) || (gamepadConnected && Input.GetKeyDown(KeyCode.JoystickButton6)))
			{
				GameWindow.instance.ShowInventary(false);
			}
			if (Input.GetKeyDown(KeyCode.Alpha1)) GameWindow.instance.inventaryWidget.SelectCategoryByIndex(0);
			if (Input.GetKeyDown(KeyCode.Alpha2)) GameWindow.instance.inventaryWidget.SelectCategoryByIndex(1);
			if (Input.GetKeyDown(KeyCode.Alpha3)) GameWindow.instance.inventaryWidget.SelectCategoryByIndex(2);
			if (Input.GetKeyDown(KeyCode.Alpha4)) GameWindow.instance.inventaryWidget.SelectCategoryByIndex(3);
			if (Input.GetKeyDown(KeyCode.Alpha5)) GameWindow.instance.inventaryWidget.SelectCategoryByIndex(4);
			if (Input.GetKeyDown(KeyCode.Alpha6)) GameWindow.instance.inventaryWidget.SelectCategoryByIndex(5);
			if (Input.GetKeyDown(KeyCode.Alpha7)) GameWindow.instance.inventaryWidget.SelectCategoryByIndex(6);
			if (Input.GetKeyDown(KeyCode.Alpha8)) GameWindow.instance.inventaryWidget.SelectCategoryByIndex(7);
			if (Input.GetKeyDown(KeyCode.Alpha9)) GameWindow.instance.inventaryWidget.SelectCategoryByIndex(8);
			return;
		}

		Cursor.lockState = CursorLockMode.Locked;
		Cursor.visible = false;
		Vector2 move = Vector2.zero;
		if (Input.GetKey(KeyCode.A)) move.x -= 1f;
		if (Input.GetKey(KeyCode.D)) move.x += 1f;
		if (Input.GetKey(KeyCode.W)) move.y += 1f;
		if (Input.GetKey(KeyCode.S)) move.y -= 1f;
		if (gamepadConnected)
		{
			Vector2 padMove = new Vector2(Input.GetAxisRaw("PlusPadMoveX"), Input.GetAxisRaw("PlusPadMoveY"));
			if (padMove.sqrMagnitude > move.sqrMagnitude) move = padMove;
		}
		player.moveNormalDir = Vector2.ClampMagnitude(move, 1f);

		if (Input.GetKeyDown(KeyCode.Space) || (gamepadConnected && Input.GetKeyDown(KeyCode.JoystickButton1))) player.Jump();
		if (Input.GetMouseButtonDown(0)) player.StartShoot();
		if (Input.GetMouseButtonUp(0)) player.StopShooting();
		if (Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.RightShift) || (gamepadConnected && Input.GetKeyDown(KeyCode.JoystickButton4)))
		{
			if (GameWindow.instance != null && GameWindow.instance.inventoryInputController != null) GameWindow.instance.inventoryInputController.SelectBtnClick();
		}
		if (Input.GetKeyDown(KeyCode.Q) || (gamepadConnected && Input.GetKeyDown(KeyCode.JoystickButton6))) GameWindow.instance.ShowInventary(true);
		if (Input.GetKeyDown(KeyCode.R) || (gamepadConnected && Input.GetKeyDown(KeyCode.JoystickButton2))) ReloadBtnClickSafe();
		if (gamepadConnected && Input.GetKeyDown(KeyCode.JoystickButton0)) player.StartShoot();
		if (gamepadConnected && Input.GetKeyUp(KeyCode.JoystickButton0)) player.StopShooting();
		if (gamepadConnected && Input.GetKeyDown(KeyCode.JoystickButton3)) ChangeCameraType();
		if (gamepadConnected && Input.GetKeyDown(KeyCode.JoystickButton7)) GameWindow.instance.OnPause();

		Vector2 rotate = Vector2.zero;
		if (Input.GetKey(KeyCode.LeftArrow)) rotate.x -= 1f;
		if (Input.GetKey(KeyCode.RightArrow)) rotate.x += 1f;
		if (Input.GetKey(KeyCode.UpArrow)) rotate.y += 1f;
		if (Input.GetKey(KeyCode.DownArrow)) rotate.y -= 1f;
		if (gamepadConnected && Input.GetKey(KeyCode.JoystickButton12)) rotate.y += 1f;
		if (gamepadConnected && Input.GetKey(KeyCode.JoystickButton13)) rotate.y -= 1f;
		if (gamepadConnected && Input.GetKey(KeyCode.JoystickButton14)) rotate.x -= 1f;
		if (gamepadConnected && Input.GetKey(KeyCode.JoystickButton15)) rotate.x += 1f;
		if (rotate != Vector2.zero && player.playerInventaryManager != null) player.playerInventaryManager.SetRotationDelta(rotate * 2f);

		if (gamepadConnected)
		{
			float lookX = Input.GetAxis("PlusPadLookX");
			float lookY = Input.GetAxis("PlusPadLookY");
			moveOffset.x += lookX * PlusPadLookSensitivity * Time.deltaTime;
			moveOffset.y -= lookY * PlusPadLookSensitivity * Time.deltaTime;
		}
		plusMouseLookDelta = new Vector2(Input.GetAxisRaw("Mouse X"), Input.GetAxisRaw("Mouse Y"));
		moveOffset.x += plusMouseLookDelta.x * PlusMouseSensitivity;
		moveOffset.y -= plusMouseLookDelta.y * PlusMouseSensitivity;
		moveOffset.y = Mathf.Clamp(moveOffset.y, -70f, 60f);
	}

	private void ReloadBtnClickSafe()
	{
		if (GameController.instance != null && GameController.instance.OurPlayer != null && GameController.instance.OurPlayer.playerWeaponManager != null && GameController.instance.OurPlayer.playerWeaponManager.CurrentWeapon != null)
			GameController.instance.OurPlayer.playerWeaponManager.CurrentWeapon.Reload();
	}

	private void OnGUI()
	{
		if (!plusHardwareControls || PlusInventoryIsOpen() || GameController.instance == null || GameController.instance.OurPlayer == null) return;
		float x = 18f; float y = Screen.height - 138f;
		GUI.Box(new Rect(x, y, 164f, 118f), "MOVIMENTO");
		GUI.Label(new Rect(x + 61f, y + 22f, 40f, 22f), "W");
		GUI.Label(new Rect(x + 37f, y + 45f, 40f, 22f), "A");
		GUI.Label(new Rect(x + 61f, y + 45f, 40f, 22f), "S");
		GUI.Label(new Rect(x + 85f, y + 45f, 40f, 22f), "D");
		GUI.Label(new Rect(x + 10f, y + 70f, 150f, 18f), "Shift: pegar bloco | Q: itens");
		GUI.Label(new Rect(x + 10f, y + 89f, 150f, 18f), "Mouse: mirar | Clique: atirar");
		float mx = Screen.width - 142f;
		float my = Screen.height - 92f;
		GUI.Box(new Rect(mx, my, 124f, 70f), "MOUSE LOOK");
		string direction = (plusMouseLookDelta.sqrMagnitude < 0.01f) ? "·" : ((Mathf.Abs(plusMouseLookDelta.x) > Mathf.Abs(plusMouseLookDelta.y)) ? ((plusMouseLookDelta.x > 0f) ? "DIREITA →" : "← ESQUERDA") : ((plusMouseLookDelta.y > 0f) ? "↑ CIMA" : "BAIXO ↓"));
		GUI.Label(new Rect(mx + 8f, my + 31f, 108f, 24f), direction);
	}

	public void OnAutoshootToggle(bool toggle)
	{
		autoshootEnabled = autoshootToggle.isOn;
		StorageController.AutoshootEnabled = autoshootEnabled;
		shootNormalBtn.SetActive(!autoshootEnabled);
		if (AutoshootToggled != null)
		{
			AutoshootToggled(autoshootEnabled);
		}
	}

	public void UpdateMouseDeltaMove()
	{
		if (fingerId == -1)
		{
			return;
		}
		if (GameController.isMobile)
		{
			if (fingerId != -1)
			{
				Touch[] touches = Input.touches;
				for (int i = 0; i < touches.Length; i++)
				{
					Touch touch = touches[i];
					if (touch.fingerId == fingerId)
					{
						prevTouchPos = curTouchPos;
						curTouchPos = touch.position;
					}
				}
			}
			else
			{
				prevTouchPos = curTouchPos;
			}
		}
		else if (fingerId == 1)
		{
			prevTouchPos = curTouchPos;
			curTouchPos = Input.mousePosition;
		}
		else
		{
			mouseDelta = Vector2.zero;
		}
		if (moveOffset.y >= 60f && mouseDelta.y > 0f)
		{
			startTouchPos = curTouchPos;
			baseMoveOffset = moveOffset;
		}
		if (moveOffset.y <= -70f && mouseDelta.y < 0f)
		{
			startTouchPos = curTouchPos;
			baseMoveOffset = moveOffset;
		}
		mouseDelta = curTouchPos - prevTouchPos;
		moveOffset = curTouchPos - startTouchPos;
		moveOffset.x *= _inwWidthGrad;
		moveOffset.y *= _inwHeightGrad;
		moveOffset += baseMoveOffset;
		moveOffset.y = Mathf.Clamp(moveOffset.y, -70f, 60f);
	}

	public void EnterSniperMode(bool enter)
	{
		_inwWidthGrad = 1f / (float)Screen.width * (float)((!enter) ? 320 : 50);
		_inwHeightGrad = 1f / (float)Screen.height * ((!enter) ? ((float)Screen.height * 1f / (float)Screen.width * 320f) : 50f);
	}

	public bool DoesRectContainPoint(RectTransform rect, Vector2 point)
	{
		return RectTransformUtility.RectangleContainsScreenPoint(rect, point, GameWindow.instance.gameWindowCanvas.worldCamera);
	}

	public bool IsDragging()
	{
		if (Input.GetMouseButton(0) && mouseDelta.sqrMagnitude > 9f)
		{
			return true;
		}
		return false;
	}

	public void EnterSniperModeBtnClick()
	{
		CarOrPlayerSwitcher.instance.ToggleSniperMode();
	}

	public void ShootBtnDown()
	{
		GeneralListenerAreaTouchDown();
		if (shootBtnMode == ShootBtnMode.ShootOnDown)
		{
			GameController.instance.OurPlayer.StartShoot();
		}
	}

	public void ShootBtnUp()
	{
		GeneralListenerAreaTouchUp();
		if (shootBtnMode == ShootBtnMode.ShootOnDown)
		{
			GameController.instance.OurPlayer.StopShooting();
			return;
		}
		GameController.instance.OurPlayer.StartShoot();
		GameController.instance.OurPlayer.StopShooting();
	}

	public void ShootBtnUp(float holdDuration)
	{
		GeneralListenerAreaTouchUp();
		GameController.instance.OurPlayer.StartShoot(holdDuration);
	}

	public void OnJumpBtn()
	{
		GameController.instance.OurPlayer.Jump();
		jumpBtnDownTime = Time.time;
	}

	public void OnJumpBtnUp()
	{
	}

	private IEnumerator JumpBtnCRT()
	{
		float t = 0.3f;
		if (GameController.instance.OurPlayer.timeInAir > 0.12f)
		{
			t = 0f;
		}
		yield return null;
		while (!(Time.time - jumpBtnDownTime > t))
		{
			yield return null;
		}
		GameController.instance.OurPlayer.myJetPack.StartFlight();
	}

	public void ChangeCameraType()
	{
		if (!Camera.main.GetComponent<FPSCamera>().enabled)
		{
			Camera.main.GetComponent<FPSCamera>().enabled = true;
			Camera.main.GetComponent<TPSCamera>().enabled = false;
		}
		else if (!Camera.main.GetComponent<TPSCamera>().enabled)
		{
			Camera.main.GetComponent<TPSCamera>().enabled = true;
			Camera.main.GetComponent<FPSCamera>().enabled = false;
		}
	}

	public void StopAll()
	{
		GameController.instance.OurPlayer.myJetPack.StopFlight();
		GeneralListenerAreaTouchUp();
		myJoystick.StopActions();
	}

	public void EnterCarBtnClick()
	{
		CarOrPlayerSwitcher.instance.EnterCar();
	}

	public void LeaveCarBtnClick()
	{
		CarOrPlayerSwitcher.instance.GetOutFromCar();
	}

	public void GeneralListenerAreaTouchDown()
	{
		if (GameController.isMobile)
		{
			Touch[] touches = Input.touches;
			for (int i = 0; i < touches.Length; i++)
			{
				Touch touch = touches[i];
				if (touch.phase == TouchPhase.Began)
				{
					fingerId = touch.fingerId;
					curTouchPos = touch.position;
					prevTouchPos = curTouchPos;
					startTouchPos = touch.position;
				}
			}
		}
		else
		{
			fingerId = 1;
			curTouchPos = Input.mousePosition;
			prevTouchPos = curTouchPos;
			startTouchPos = Input.mousePosition;
		}
		if (RotationStarted != null)
		{
			RotationStarted();
		}
	}

	public void GeneralListenerAreaTouchUp()
	{
		if (GameController.isMobile)
		{
			Touch[] touches = Input.touches;
			foreach (Touch touch in touches)
			{
				if (touch.fingerId == fingerId)
				{
					fingerId = -1;
				}
			}
		}
		else
		{
			fingerId = -1;
		}
		prevTouchPos = curTouchPos;
		baseMoveOffset = moveOffset;
		if (RotationFinished != null)
		{
			RotationFinished();
		}
	}

	public void SetDelta(Vector2 delta)
	{
		joystickDelta = delta;
		if ((bool)GameController.instance.OurPlayer)
		{
			GameController.instance.OurPlayer.moveNormalDir = joystickDelta;
		}
	}

	public void SetShootBtnMode(ShootBtnMode mode)
	{
		shootBtnMode = mode;
	}

	public void ShowSniperModeBtn(bool show)
	{
		sniperModeBtn.SetActive(show);
	}

	public void OnToggleCamerasBtnTap()
	{
		CarOrPlayerSwitcher.instance.TottleCameras();
	}

	public void GrenadeThrowBtnClick(int grenadeType)
	{
		GameController.instance.OurPlayer.ThrowGrenade(grenadeType);
	}

	public void ReloadBtnClick()
	{
		GameController.instance.OurPlayer.playerWeaponManager.CurrentWeapon.Reload();
	}
}
