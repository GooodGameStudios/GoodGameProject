using FMOD.Studio;
using FMODUnity;
using UnityEngine;
using static UnityEngine.LowLevelPhysics2D.PhysicsLayers;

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
    }

    private void Update()
    {
        if (playerMovement.IsMoving)
        {
            float footstepInterval = playerMovement.isRunning ? 0.2f : 0.35f;

            if (Time.time - lastFootstepTime > footstepInterval)
            {
                lastFootstepTime = Time.time;
                PlayFootsteps();
            }
        }

        if (playerMovement.isDashing)
        {
            PlayDash(jumpSoundInstance, jumpEvent);
        }


    }

    //#LANDING
    private void OnCollisionEnter(Collision col)
    {
        if (playerMovement.jumpRequested || playerMovement.wallJumpRequested)
        {
            PlayLanding();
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

    //private void PlayJump()
    //{
    //    if (IsGrounded())
    //    {
    //        RaycastHit hit;
    //        if (Physics.Raycast(transform.position, Vector3.down, out hit, distToGround + 0.5f))
    //        {
    //            int layerIndex = hit.collider.gameObject.layer;
    //            string layerName = LayerMask.LayerToName(layerIndex);
    //            PlaySurfaceSound(jumpSoundInstance, jumpEvent, layerName);
    //        }
    //        isGrounded = false;
    //        isJumping = true;
    //    }
    //}

    private void PlayDash(EventInstance soundInstance, EventReference eventRef)
    {
        soundInstance = RuntimeManager.CreateInstance(eventRef);
        soundInstance.set3DAttributes(RuntimeUtils.To3DAttributes(gameObject.transform));
        soundInstance.start();
        soundInstance.release();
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

        Debug.Log(layerName);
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
            soundInstance.setParameterByNameWithLabel("Footsteps Surface", surfaceParameter);
            soundInstance.start();
            soundInstance.release();
        }
    }

    //public void IsJumpingTrue()
    //{
    //    isJumping = true;
    //}
}