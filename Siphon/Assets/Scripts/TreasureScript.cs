using TMPro;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;
using UnityEngine.InputSystem;

public class TreasureScript : MonoBehaviour
{
    [SerializeField] private TMP_Text openButtonPrompt;
    [SerializeField] private InputActionReference openAction;
    [SerializeField] private AudioSource collectSound;
    private bool canInteract;
    private PlayerController player;
    private DirectorScript directorScript;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        openButtonPrompt.enabled = false;
        openButtonPrompt.text = openAction.action.GetBindingDisplayString();
        //UnityEngine.Debug.Log(openButtonPrompt.text);

        player = GameObject.Find("Player").GetComponent<PlayerController>();
        this.directorScript = FindFirstObjectByType<DirectorScript>();

        openAction.action.started += ctx =>
        {
            if (canInteract)
            {
                this.playerInteractedWithThisObject();
            }
                //ToggleOpen();
        };

    }

    void playerInteractedWithThisObject()
    {
        this.directorScript.treasureHasBeenGrabbed(this.gameObject.transform.position);

        if (!collectSound.isPlaying)
            collectSound.Play();

        this.canInteract = false;
        this.gameObject.SetActive(false);

    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player")) // Player can activate distractions when in their area.
        {
            openButtonPrompt.enabled = true;
            canInteract = true;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            openButtonPrompt.enabled = false;
            canInteract = false;
        }
    }

    private void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (!player)
                return;
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (!player)
                return;

            //player.isHiding = false;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
