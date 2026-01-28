using UnityEngine;

public class CameraMenuTransition : MonoBehaviour
{
    public Camera menuCamera;
    public Camera gameplayCamera;          
    public GameplayCameraFollow gameplay;

    public Transform menuPoint;
    public Transform gameplayPoint;

    public float transitionSpeed = 2f;

    private bool transitioning = false;
    private gameManager gm;

    void Start()
    {
        gm = FindFirstObjectByType<gameManager>();

        // --- Auto-Fix Missing References ---
        if (menuCamera == null) menuCamera = GetComponent<Camera>();
        
        if (gameplay == null) gameplay = FindFirstObjectByType<GameplayCameraFollow>();

        // If gameplayCamera reference is missing, try to get it from gameplay script's object
        if (gameplayCamera == null && gameplay != null)
            gameplayCamera = gameplay.GetComponent<Camera>();

        // If gameplayPoint is missing, create one dynamically based on gameplay camera or player
        if (gameplayPoint == null && gameplay != null)
        {
            GameObject autoPoint = new GameObject("AutoGameplayPoint");
            if (gameplay.player != null)
            {
                // Calculate where the camera SHOULD be based on player + offset
                autoPoint.transform.position = gameplay.player.position + gameplay.offset;
            }
            else
            {
                // Fallback to current gameplay camera position
                autoPoint.transform.position = gameplay.transform.position;
            }
            autoPoint.transform.rotation = gameplay.transform.rotation;
            gameplayPoint = autoPoint.transform;
            Debug.Log("Auto-generated missing gameplayPoint");
        }

        // If menuPoint is missing, use current menu camera position
        if (menuPoint == null && menuCamera != null)
        {
            GameObject autoMenu = new GameObject("AutoMenuPoint");
            autoMenu.transform.position = menuCamera.transform.position;
            autoMenu.transform.rotation = menuCamera.transform.rotation;
            menuPoint = autoMenu.transform;
             Debug.Log("Auto-generated missing menuPoint");
        }
        // -----------------------------------

        // Initial state
        if (menuCamera != null) 
        {
            menuCamera.enabled = true;
            if (menuPoint != null)
            {
                menuCamera.transform.position = menuPoint.position;
                menuCamera.transform.rotation = menuPoint.rotation;
            }
        }

        if (gameplayCamera != null) gameplayCamera.enabled = false;

        if (gameplay != null) gameplay.followEnabled = false;
    }

    void Update()
    {
        if (!transitioning) return;

        // Determine the EXACT target position where the gameplay camera sits relative to the player
        Vector3 targetPos;
        Quaternion targetRot;

        if (gameplay != null && gameplay.player != null)
        {
            // Calculate ideal gameplay camera position
            targetPos = gameplay.player.position + gameplay.offset;
            // Calculate ideal rotation (looking at player + slight offset usually, or just current gameplay rot)
            // Assuming the gameplay camera has a fixed rotation set in inspector, we use the gameplay camera's object rotation
            // But better: use the gameplayPoint rotation if set, OR the gameplay camera's current rotation
            targetRot = gameplay.transform.rotation; 
        }
        else if (gameplayPoint != null)
        {
            targetPos = gameplayPoint.position;
            targetRot = gameplayPoint.rotation;
        }
        else
        {
            // Fallback
            targetPos = menuCamera.transform.position;
            targetRot = menuCamera.transform.rotation;
        }

        // Lerp Position
        menuCamera.transform.position = Vector3.Lerp(
            menuCamera.transform.position,
            targetPos,
            Time.deltaTime * transitionSpeed
        );

        // Lerp Rotation
        menuCamera.transform.rotation = Quaternion.Lerp(
            menuCamera.transform.rotation,
            targetRot,
            Time.deltaTime * transitionSpeed
        );

        // Check distance to finish
        if (Vector3.Distance(menuCamera.transform.position, targetPos) < 0.1f)
        {
            menuCamera.transform.position = targetPos;
            menuCamera.transform.rotation = targetRot;
            FinishTransition();
        }
    }

    void FinishTransition()
    {
        transitioning = false;

        if (gameplay == null) 
        {
            Debug.LogError("Gameplay ref missing in FinishTransition");
            return; 
        }

        // Force-enable gameplay camera
        gameplay.gameObject.SetActive(true);

        Camera gameplayCam = gameplay.GetComponent<Camera>();
        if (gameplayCam != null) gameplayCam.enabled = true;

        // Disable menu camera ONLY (not the GameObject)
        if (menuCamera != null) menuCamera.enabled = false;

        gameplay.transform.position = menuCamera.transform.position;
        gameplay.transform.rotation = menuCamera.transform.rotation;

        gameplay.followEnabled = true;

        if (gm != null)
            gm.cameraReady = true;
    }


    public void StartCameraTransition()
    {
        transitioning = true;
    }
}


 
 /*using UnityEngine;

public class CameraMenuTransition : MonoBehaviour
{
    public Transform menuCameraPoint;
    public Transform gameplayCameraPoint;
    public Transform player;

    public float transitionSpeed = 2f;
    public Vector3 offset;
    public Camera gameplayCamera;

    private bool transitioning = false;
    private bool followPlayer = false;

    private gameManager gm;

    void Start()
    {
        gm = FindFirstObjectByType<gameManager>();

        transform.position = menuCameraPoint.position;
        transform.rotation = menuCameraPoint.rotation;

        followPlayer = false;
    }

    void Update()
    {
        if (!transitioning) return;

        transform.position = Vector3.Lerp(
            transform.position,
            gameplayCameraPoint.position,
            Time.deltaTime * transitionSpeed
        );

        transform.rotation = Quaternion.Lerp(
            transform.rotation,
            gameplayCameraPoint.rotation,
            Time.deltaTime * transitionSpeed
        );

        if (Vector3.Distance(transform.position, gameplayCameraPoint.position) < 0.05f)
        {
            transitioning = false;
            followPlayer = true;

            // SNAP EXACT POSITION (important)
            transform.position = gameplayCameraPoint.position;
            transform.rotation = gameplayCameraPoint.rotation;

            gm.cameraReady = true;
        }
    }

    void LateUpdate()
    {
        if (!followPlayer) return;

        // Camera follows player EXACTLY (no delay)
        transform.position = new Vector3(
            gameplayCameraPoint.position.x,
            gameplayCameraPoint.position.y,
            player.position.z + offset.z
        );

        transform.rotation = gameplayCameraPoint.rotation;
    }

   void FinishTransition()
{
    transitioning = false;

    // Copy transform so there is no jump
    gameplayCamera.transform.position = transform.position;
    gameplayCamera.transform.rotation = transform.rotation;

   
    GetComponent<Camera>().enabled = false;

    
    gameplayCamera.enabled = true;

    gameManager gm = FindFirstObjectByType<gameManager>();
    if (gm != null)
        gm.cameraReady = true;
}

void cameraReadyNotify()
{
    gameManager gm = FindFirstObjectByType<gameManager>();
    if (gm != null)
        gm.cameraReady = true;
}

    public void StartCameraTransition()
    {
        transitioning = true;
    }
}


*/