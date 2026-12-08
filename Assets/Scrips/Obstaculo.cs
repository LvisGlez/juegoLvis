using UnityEngine;
using StarterAssets;

// Va en pinchos, lava, bloques que se mueven, etc. (el collider debe ser Is Trigger)
public class Obstaculo : MonoBehaviour
{
    public int danio = 20;

    [Header("Movimiento")]
    public bool moverse = false;
    public float distancia = 4f;
    public float velocidad = 7f;
    public float desfase = 0f;
    public float velocidadGiro = 0f;

    [Header("Empuje")]
    public bool empujar = false;
    public float fuerzaEmpuje = 12f;

    [Header("Rebote (opcional)")]
    public bool rebotar = false;
    public float alturaRebote = 1.5f;

    Vector3 posicionInicial;
    Vector3 posicionAnterior;
    Vector3 velocidadActual;

    void Start()
    {
        posicionInicial = transform.position;
        posicionAnterior = transform.position;
    }

    void Update()
    {
        if (moverse)
        {
            // va y viene de izquierda a derecha
            float x = Mathf.PingPong(Time.time * velocidad + desfase, distancia * 2) - distancia;
            transform.position = posicionInicial + Vector3.right * x;
        }

        if (velocidadGiro != 0)
        {
            transform.Rotate(0, velocidadGiro * Time.deltaTime, 0);
        }

        // hacia donde se esta moviendo (sirve para empujar en esa direccion)
        if (Time.deltaTime > 0) velocidadActual = (transform.position - posicionAnterior) / Time.deltaTime;
        posicionAnterior = transform.position;
    }

    void OnTriggerEnter(Collider other)
    {
        Danar(other);
    }

    // si se queda parado encima sigue perdiendo vida
    void OnTriggerStay(Collider other)
    {
        Danar(other);
    }

    void Danar(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            VidaJugador vida = other.GetComponent<VidaJugador>();
            if (vida != null) vida.RecibirDanio(danio);

            if (empujar) Empujar(other);
            if (rebotar) Rebotar(other);
        }
    }

    // lo avienta hacia arriba como un salto
    void Rebotar(Collider other)
    {
        ThirdPersonController controlador = other.GetComponent<ThirdPersonController>();
        if (controlador != null) controlador.Impulsar(alturaRebote);
    }

    void Empujar(Collider other)
    {
        EmpujeJugador empuje = other.GetComponent<EmpujeJugador>();
        if (empuje == null) empuje = other.gameObject.AddComponent<EmpujeJugador>();

        // lo saca del cubo hacia afuera (solo de lado, no hacia arriba)
        Vector3 direccion = other.transform.position - transform.position;
        direccion.y = 0;

        // si el cubo viene hacia el jugador, lo avienta en la direccion en la que se mueve
        Vector3 movimiento = velocidadActual;
        movimiento.y = 0;
        if (Vector3.Dot(movimiento, direccion) > 0)
        {
            direccion = direccion.normalized + movimiento.normalized;
        }

        if (direccion.sqrMagnitude < 0.001f) direccion = -other.transform.forward;
        empuje.Empujar(direccion.normalized * fuerzaEmpuje);
    }
}
