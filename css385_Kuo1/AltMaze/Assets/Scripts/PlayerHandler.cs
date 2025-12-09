using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;


public class PlayerHandler : MonoBehaviour
{
    [SerializeField]
    private float speed = 2f;

    private InputAction moveAction;

    private int collected = 0;

    public int level = 1;

    public int color = 0; //0 == red, 1 == blue

    GameObject[] WallsRed;
    GameObject[] WallsBlue;

    AudioManager audioManager;


    private void Awake()
    {
        moveAction?.Enable();

#if UNITY_WEBGL
        InputSystem.settings.updateMode = InputSettings.UpdateMode.ProcessEventsInDynamicUpdate;
#endif
        // Create an InputAction for 2D movement
        moveAction = new InputAction(
            name: "Move",
            type: InputActionType.Value,
            expectedControlType: "Vector2"
        );
        moveAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w")
            .With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a")
            .With("Right", "<Keyboard>/d");

        moveAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/upArrow")
            .With("Down", "<Keyboard>/downArrow")
            .With("Left", "<Keyboard>/leftArrow")
            .With("Right", "<Keyboard>/rightArrow");

        audioManager = GameObject.FindGameObjectsWithTag("Audio")[0].GetComponent<AudioManager>();

        WallsRed = GameObject.FindGameObjectsWithTag("WallsRed");
        WallsBlue = GameObject.FindGameObjectsWithTag("WallsBlue");

        color = 0;
        GetComponent<SpriteRenderer>().color = Color.red;
        // Red walls: pass through
        foreach (var w in WallsRed)
            w.GetComponent<Collider2D>().enabled = false;

        // Blue walls: solid
        foreach (var w in WallsBlue)
            w.GetComponent<Collider2D>().enabled = true;
    }

    private void Start()
    {
        Debug.Log("Start(): forcing moveAction.Enable()");
        moveAction.Enable(); 
    }

    public void OnEnable()
    {
        moveAction.Enable();
    }

    public void OnDisable()
    {
        moveAction.Disable();
    }

    private void Update()
    {
        Vector2 moveInput = moveAction.ReadValue<Vector2>();

        // Movement based on input
        Vector3 move = new Vector3(moveInput.x, moveInput.y, 0) * speed * Time.deltaTime;
        transform.Translate(move);

        if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed) Debug.Log("W pressed");
            if (Keyboard.current.aKey.isPressed) Debug.Log("A pressed");
        }
        else
        {
            Debug.Log("Keyboard.current is NULL");
        }

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "End")
        {
            if (collected == 3)
            {
                InGameUIHandler ui = FindFirstObjectByType<InGameUIHandler>();
                ui.gameOver();
                Debug.Log("Level complete!");
                audioManager.PlaySFX(audioManager.win);

            }
            else if (collected < 3)
            {
                Debug.Log("Find all the keys!");
            }
            else
            {
                Debug.Log("More than 3 keys collected (unexpected)");
            }


        }

        if (collision.gameObject.tag == "Keys")
        {
            Destroy(collision.gameObject);
            collected++;
            audioManager.PlaySFX(audioManager.keyCollected);
        }

        if (collision.gameObject.tag == "Walls")
        {

        }
    }
    public void colorSwap()
    {
        color = (color == 0 ? 1 : 0);

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (color == 0)
        {
            sr.color = Color.red;
            foreach (var w in WallsRed)
                w.GetComponent<Collider2D>().enabled = false;

            foreach (var w in WallsBlue)
                w.GetComponent<Collider2D>().enabled = true;
        }
        else
        {
            sr.color = Color.blue;
            foreach (var w in WallsRed)
                w.GetComponent<Collider2D>().enabled = true;

            foreach (var w in WallsBlue)
                w.GetComponent<Collider2D>().enabled = false;
        }
    }

    public int getCollected()
    {
        return collected;
    }

    public int getColor()
    {
        return color;
    }
}