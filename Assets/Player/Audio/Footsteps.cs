using FMOD.Studio;
using FMODUnity;
using UnityEngine;

public class Footsteps : MonoBehaviour
{
    private EventInstance footstepsSoundInstance;
    private EventInstance jumpSoundInstance;
    private EventInstance landSoundInstance;

    public EventReference footstepsEvent;
    public EventReference jumpEvent;
    public EventReference landEvent;

    private float distToGround = 0f;
    private float lastFootstepTime = 0f;

    [SerializeField]
    private PlayerMovement playerMovement;

    void Start()
    {
        distToGround = GetComponent<Collider>().bounds.extents.y;
        playerMovement.OnLanded += PlayLanding;
        playerMovement.OnDashStarted += PlayDashSound;
    }

    private void OnDestroy()
    {
        playerMovement.OnLanded -= PlayLanding;
        playerMovement.OnDashStarted -= PlayDashSound;
    }

    private void Update()
    {
        if (playerMovement.IsMoving && playerMovement.isGrounded)
        {
            float footstepInterval = playerMovement.isRunning ? 0.25f : 0.45f;

            if (Time.time - lastFootstepTime > footstepInterval)
            {
                lastFootstepTime = Time.time;
                PlayFootsteps();
            }
        }
    }

    public void PlayFootsteps()
    {
        RaycastHit hit;
        if (Physics.Raycast(transform.position, Vector3.down, out hit, distToGround + 0.5f))
        {
            int layerIndex = hit.collider.gameObject.layer;
            string layerName = LayerMask.LayerToName(layerIndex);
            PlaySurfaceSound(footstepsSoundInstance, footstepsEvent, layerName);
        }
    }

    private void PlayDash(EventInstance soundInstance, EventReference eventRef)
    {
        soundInstance = RuntimeManager.CreateInstance(eventRef);
        soundInstance.set3DAttributes(RuntimeUtils.To3DAttributes(gameObject.transform));
        soundInstance.start();
        soundInstance.release();
    }

    private void PlayDashSound()
    {
        PlayDash(jumpSoundInstance, jumpEvent);
    }

    private void PlayLanding()
    {
        RaycastHit hit;
        if (Physics.Raycast(transform.position, Vector3.down, out hit, distToGround + 0.5f))
        {
            int layerIndex = hit.collider.gameObject.layer;
            string layerName = LayerMask.LayerToName(layerIndex);
            PlaySurfaceSound(landSoundInstance, landEvent, layerName);
        }

    }

    private void PlaySurfaceSound(EventInstance soundInstance, EventReference eventRef, string layerName)
    {
        // Zmienna przechowuj¹ca parametr FMOD. Domyœlnie ustawiona na null/pusty string.
        string surfaceParameter = null;

        //Debug.Log(layerName);
        // Instrukcja SWITCH do mapowania Tagu na Parametr FMOD.
        switch (layerName)
        {
            case "Surface_Stone":
                surfaceParameter = "Stone";
                break;

            case "Surface_Gold":
                surfaceParameter = "Gold";
                break;

            case "Surface_Grass":
                surfaceParameter = "Grass";
                break;

            case "Surface_Water":
                surfaceParameter = "Water";
                break;
        }

        if (surfaceParameter != null)
        {
            soundInstance = RuntimeManager.CreateInstance(eventRef);
            soundInstance.set3DAttributes(RuntimeUtils.To3DAttributes(gameObject.transform));
            // Ustawia parametr FMOD na podstawie ustalonej wartoœci.
            soundInstance.setParameterByNameWithLabel("Footsteps", surfaceParameter);
            soundInstance.start();
            soundInstance.release();
        }
    }

    //public void IsJumpingTrue()
    //{
    //    isJumping = true;
    //}
}