using UnityEngine;
using UnityEngine.UIElements;

public class DragController : MonoBehaviour
{
    public ArrowComposite arrowComposite;
    // public LineRenderer line;
    // public LineRenderer playerLine;
    public Rigidbody2D player;

    [Header("Slow Motion")]
    public float slowMoScale = 0.3f;
    public float slowMoSmooth = 0f;
    private float baseFixedDelta;

    public float dragLimit = 3f;
    public float forceToAdd = 10f;
    public float headingOffsetDeg = 45f;

    private Camera cam;
    private bool isDragging = false;

    private RigidbodyType2D initialBodyType;
    private float initialGravityScale;
    private bool hasLaunched = false;

    Vector2 lineStartScreen;

    Vector3 ScreenDeltaToWorldDelta(Vector2 screenDelta)
    {
        float worldPerPixel = (2f * cam.orthographicSize) / Screen.height;
        return new Vector3(screenDelta.x * worldPerPixel, screenDelta.y * worldPerPixel, 0f);
    }

    Vector3 MousePosition
    {
        get
        {
            Vector3 pos = cam.ScreenToWorldPoint(Input.mousePosition);
            pos.z = 0f;
            return pos;
        }
    }

    private void Start()
    {
        cam = Camera.main;
        baseFixedDelta = Time.fixedDeltaTime;

        initialBodyType = player.bodyType;
        initialGravityScale = player.gravityScale;

        player.velocity = Vector2.zero;
        player.angularVelocity = 0f;
        player.bodyType = RigidbodyType2D.Kinematic; // diam dulu
        player.gravityScale = 0f;
        player.Sleep();

        // line.positionCount = 2;
        // line.SetPosition(0, Vector2.zero);
        // line.SetPosition(1, Vector2.zero);
        // line.enabled = false;

        // if (playerLine != null)
        // {
        //     playerLine.positionCount = 2;
        //     playerLine.SetPosition(0, Vector2.zero);
        //     playerLine.SetPosition(1, Vector2.zero);
        //     playerLine.enabled = false;
        // }

        // Biar fisika tidak memutar kotak; kita yang atur rotasi sendiri
        player.freezeRotation = true;
        player.angularVelocity = 0f;

        // (Opsional) pastikan rotasi awal 0; rotasi akan diatur di FixedUpdate
        transform.rotation = Quaternion.identity;
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0) && !isDragging)
        {
            DragStart();
        }

        if (isDragging)
        {
            Drag();
        }

        if (Input.GetMouseButtonUp(0) && isDragging)
        {
            DragEnd();
        }

        // === SLOW MOTION ===
        bool wantSlowMo = Input.GetMouseButton(0) || isDragging;
        float targetScale = wantSlowMo ? slowMoScale : 1f;
        float t = 1f - Mathf.Exp(-slowMoSmooth * Time.unscaledDeltaTime);
        Time.timeScale = Mathf.Lerp(Time.timeScale, targetScale, t);
        Time.fixedDeltaTime = baseFixedDelta * Time.timeScale;
    }

    private void FixedUpdate()
    {
        RotateFromVelocity(player.velocity);
    }

    void RotateFromVelocity(Vector3 vector)
    {
        if (!isDragging)
        {
            Vector2 direction = vector;
            if (direction.sqrMagnitude > 0.0001f)
            {
                float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg + headingOffsetDeg;
                player.transform.rotation = Quaternion.Euler(0f, 0f, angle);
            }
        }
    }

    void DragStart()
    {
        isDragging = true;

        lineStartScreen = Input.mousePosition;     // <- titik layar
        // line.enabled = true;

        // opsional: init visual awal
        Vector3 startWorld = cam.ScreenToWorldPoint(new Vector3(lineStartScreen.x, lineStartScreen.y, 0f));
        startWorld.z = 0f;
        // line.SetPosition(0, startWorld);
        // line.SetPosition(1, startWorld);

        if (arrowComposite != null) arrowComposite.gameObject.SetActive(true);

        // if (playerLine != null)
        // {
        //     playerLine.enabled = true;
        //     playerLine.SetPosition(0, player.position);
        //     playerLine.SetPosition(1, player.position);
        // }
    }

    void DragEnd()
    {
        isDragging = false;
        // line.enabled = false;
        // if (playerLine != null) playerLine.enabled = false;
        if (arrowComposite != null) arrowComposite.gameObject.SetActive(false);

        if (!hasLaunched)
        {
            player.bodyType = RigidbodyType2D.Dynamic;
            player.gravityScale = initialGravityScale;
            player.WakeUp();
            hasLaunched = true;
        }

        Vector2 mouseScreen = (Vector2)Input.mousePosition;
        Vector2 screenDelta = mouseScreen - lineStartScreen;
        Vector3 worldDelta = ScreenDeltaToWorldDelta(screenDelta);

        // ketapel berlawanan arah? pakai -worldDelta. Searah? pakai +worldDelta.
        Vector3 impulse = (-worldDelta).normalized * forceToAdd;
        player.AddForce(impulse, ForceMode2D.Impulse);
    }

    void Drag()
    {
        // delta di layar: mouse - titik layar awal
        Vector2 mouseScreen = (Vector2)Input.mousePosition;
        Vector2 screenDelta = mouseScreen - lineStartScreen;

        // konversi ke world & clamp panjang
        Vector3 worldDelta = ScreenDeltaToWorldDelta(screenDelta);
        if (worldDelta.magnitude > dragLimit)
            worldDelta = worldDelta.normalized * dragLimit;

        // start dunia untuk 'line' = proyeksi titik layar awal (ikut kamera)
        Vector3 startWorld = cam.ScreenToWorldPoint(new Vector3(lineStartScreen.x, lineStartScreen.y, 0f));
        startWorld.z = 0f;

        // GARIS UTAMA (dari titik layar awal)
        // line.SetPosition(0, startWorld);
        // line.SetPosition(1, startWorld + worldDelta);

        // REPLIKA DARI PLAYER (vektor sama)
        Vector3 p = player.position;
        // if (playerLine != null)
        // {
        //     playerLine.SetPosition(0, p);
        //     playerLine.SetPosition(1, p - worldDelta);   // pakai +worldDelta (atau - kalau mau kebalikan)
        // }

        if (arrowComposite != null)
        {
            arrowComposite.LayoutArrow(p, p - worldDelta);
        }

        // rotasi saat drag (mis. searah worldDelta)
        RotateFromVelocity(worldDelta);
    }
}
