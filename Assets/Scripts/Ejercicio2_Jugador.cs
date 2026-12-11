using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
#if UNITY_ANDROID
using UnityEngine.Android;
#endif

public class ControladorPersonajeGPS : MonoBehaviour
{
    public float velocidadMaxima = 5.0f;
    public float suavizadoRotacion = 5.0f;
    public float zonaMuerta = 0.1f;

    public float umbralSalto = 2.0f;
    public float cooldownSalto = 1.0f;
    private float tiempoUltimoSalto;

    public double latitudMin = 28.4800;
    public double latitudMax = 28.4900;
    public double longitudMin = -16.3250;
    public double longitudMax = -16.3100;
    public float tiempoLimiteFueraDeRango = 5.0f;

    private Animator animator;
    private float temporizadorFueraDeRango = 0f;
    private bool estaMuerto = false;
    private bool gpsIniciado = false;

    void Start()
    {
        animator = GetComponent<Animator>();
        Screen.orientation = ScreenOrientation.LandscapeLeft;
        StartCoroutine(IniciarServiciosUbicacion());
    }

    IEnumerator IniciarServiciosUbicacion()
    {
#if UNITY_ANDROID
        if (!Permission.HasUserAuthorizedPermission(Permission.FineLocation))
        {
            Permission.RequestUserPermission(Permission.FineLocation);
            // Esperar a que el usuario responda al diálogo de permisos
            yield return new WaitForSeconds(1f);
            while (!Permission.HasUserAuthorizedPermission(Permission.FineLocation))
            {
                yield return null;
            }
        }
#endif

        if (!Input.location.isEnabledByUser)
        {
            Debug.LogWarning("El GPS del dispositivo está apagado.");
            yield break;
        }

        Input.location.Start(1f, 0.5f);

        int maxEspera = 20;
        while (Input.location.status == LocationServiceStatus.Initializing && maxEspera > 0)
        {
            yield return new WaitForSeconds(1);
            maxEspera--;
        }

        if (maxEspera <= 0 || Input.location.status == LocationServiceStatus.Failed)
        {
            Debug.LogError("No se pudo iniciar el servicio de ubicación.");
            yield break;
        }

        Input.compass.enabled = true;
        gpsIniciado = true;
    }

    void Update()
    {
        OrientarAlNorte();

        if (!EstaDentroDeRangoGPS())
        {
            GestionarFueraDeRango();
            return;
        }
        else
        {
            GestionarVueltaAlRango();
        }

        ProcesarMovimiento();
        ProcesarAcciones();
    }

    void OrientarAlNorte()
    {
        if (!Input.compass.enabled) return;

        float rumboNorte = -Input.compass.trueHeading;
        Quaternion rotacionObjetivo = Quaternion.Euler(0, rumboNorte, 0);
        transform.rotation = Quaternion.Slerp(transform.rotation, rotacionObjetivo, Time.deltaTime * suavizadoRotacion);
    }

    bool EstaDentroDeRangoGPS()
    {
        if (!gpsIniciado || Input.location.status != LocationServiceStatus.Running)
            return false;

        double lat = Input.location.lastData.latitude;
        double lon = Input.location.lastData.longitude;

        return (lat >= latitudMin && lat <= latitudMax &&
                lon >= longitudMin && lon <= longitudMax);
    }

    void GestionarFueraDeRango()
    {
        if (animator != null) animator.SetFloat("Velocidad", 0f);
        temporizadorFueraDeRango += Time.deltaTime;

        if (temporizadorFueraDeRango >= tiempoLimiteFueraDeRango && !estaMuerto)
        {
            estaMuerto = true;
            if (animator != null) animator.SetTrigger("Death");
        }
    }

    void GestionarVueltaAlRango()
    {
        if (temporizadorFueraDeRango > 0f || estaMuerto)
        {
            temporizadorFueraDeRango = 0f;

            if (estaMuerto)
            {
                estaMuerto = false;
                if (animator != null) animator.Play("Idle");
            }
        }
    }

    void ProcesarMovimiento()
    {
        Vector3 aceleracion = Input.acceleration;

        float movX = aceleracion.x;
        float movZ = -aceleracion.y;

        if (Mathf.Abs(movX) < zonaMuerta) movX = 0f;
        if (Mathf.Abs(movZ) < zonaMuerta) movZ = 0f;

        Vector3 direccion = new Vector3(movX, 0f, movZ);

        if (direccion.magnitude > 1f)
            direccion.Normalize();

        transform.Translate(direccion * velocidadMaxima * Time.deltaTime, Space.Self);
        if (animator != null) animator.SetFloat("Velocidad", direccion.magnitude);
    }

    void ProcesarAcciones()
    {
        bool toqueDetectado = false;

        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            toqueDetectado = true;
        }
        else if (Input.touchCount > 0 && Input.GetTouch(0).phase == UnityEngine.TouchPhase.Began)
        {
            toqueDetectado = true;
        }

        if (toqueDetectado && animator != null)
        {
            animator.SetTrigger("Attack");
        }

        if (Input.acceleration.magnitude > umbralSalto && Time.time > tiempoUltimoSalto + cooldownSalto)
        {
            tiempoUltimoSalto = Time.time;
            if (animator != null) animator.SetTrigger("Jump");
        }
    }
}