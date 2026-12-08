using UnityEngine;


public class EmpujeJugador : MonoBehaviour
{
    public float frenado = 5f;

    CharacterController controller;
    Vector3 empuje;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    public void Empujar(Vector3 velocidad)
    {
        // mientras el cubo lo sigue tocando se queda con el empuje mas fuerte (no se suma cada frame)
        if (velocidad.sqrMagnitude > empuje.sqrMagnitude) empuje = velocidad;
    }

    void Update()
    {
        if (empuje.sqrMagnitude < 0.002f)
        {
            empuje = Vector3.zero;
            return;
        }

        Vector3 paso = empuje * Time.deltaTime;
        if (controller != null && controller.enabled) controller.Move(paso);
        else transform.position += paso;

        empuje = Vector3.Lerp(empuje, Vector3.zero, frenado * Time.deltaTime);
    }
}
