using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [SerializeField] private PaperCup cup;
    [SerializeField] private float speed = 1f;

    [SerializeField] private Camera camera;
    [SerializeField] private PlayerCamera playerCamera;

    public bool HasCup => cup != null;
    public PaperCup Cup => cup;

    private void Update()
    {
        if (HasCup)
        {
            Vector3 mousePosition = Mouse.current.position.ReadValue();

            mousePosition.z = Mathf.Abs(
                camera.transform.position.z - cup.transform.position.z
            );

            Vector3 worldPosition = camera.ScreenToWorldPoint(mousePosition);

            Vector3 pos = Vector3.Lerp(
                cup.transform.position,
                worldPosition,
                20f * Time.deltaTime
            );

            pos.z = playerCamera.HandOffset;

            cup.transform.position = pos;

            if (Mouse.current.rightButton.wasPressedThisFrame)
            {
                cup.Clear();
            }
        }

        if (Keyboard.current.aKey.wasPressedThisFrame)
        {
            playerCamera.RotateCamera(1);
        }
        else if (Keyboard.current.dKey.wasPressedThisFrame)
        {
            playerCamera.RotateCamera(-1);
        }
    }

    public PaperCup PutDownCup()
    {
        PaperCup putDownCup = cup;
        cup = null;

        return putDownCup;
    }

    public void GetCup(PaperCup cup)
    {
        if (cup == null || HasCup) return;

        this.cup = cup;
    }
}