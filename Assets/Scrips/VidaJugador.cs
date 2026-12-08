using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

// Va en el PlayerArmature
public class VidaJugador : MonoBehaviour
{
    public int vidaMaxima = 100;
    public Text textoVida;
    public Text textoMensaje;

    [Header("Tono rojo al recibir danio")]
    public Color colorDanio = new Color(1f, 0.25f, 0.25f);
    public float brilloRojo = 0.6f;
    public float duracionRojo = 0.6f;

    int vida;
    bool terminado = false;
    float ultimoGolpe = -10f;

    // materiales del personaje (copias, para no cambiar los originales del proyecto)
    Material[] materiales;
    Color[] coloresOriginales;
    Color[] brillosOriginales;
    float tiempoRojo = 0f;

    void Start()
    {
        vida = vidaMaxima;
        ActualizarTexto();
        MostrarMensaje("");
        PrepararMateriales();
    }

    void Update()
    {
        // si se cae del mapa, pierde
        if (transform.position.y < -10f)
        {
            Perder();
        }

        // el rojo se va quitando poco a poco
        if (tiempoRojo > 0f)
        {
            tiempoRojo -= Time.deltaTime;
            PintarRojo(Mathf.Clamp01(tiempoRojo / duracionRojo));
        }
    }

    public void RecibirDanio(int cantidad)
    {
        // despues de un golpe tiene 1 segundo sin recibir danio
        if (terminado || Time.time - ultimoGolpe < 1f) return;
        ultimoGolpe = Time.time;

        vida -= cantidad;
        if (vida < 0) vida = 0;
        ActualizarTexto();

        tiempoRojo = duracionRojo;
        PintarRojo(1f);

        if (vida == 0)
        {
            Perder();
        }
    }

    public void Curar(int cantidad)
    {
        if (terminado) return;

        vida += cantidad;
        if (vida > vidaMaxima) vida = vidaMaxima;
        ActualizarTexto();
    }

    public void Ganar()
    {
        if (terminado) return;
        terminado = true;
        MostrarMensaje("¡GANASTE!");
        Invoke("IrAlMenu", 3f);
    }

    void Perder()
    {
        if (terminado) return;
        terminado = true;
        MostrarMensaje("PERDISTE");
        Invoke("Reiniciar", 2f);
    }

    void PrepararMateriales()
    {
        List<Material> lista = new List<Material>();

        // solo los modelos que se ven (Miku / Scorpion); los que estan apagados no cuentan
        foreach (Renderer r in GetComponentsInChildren<Renderer>())
        {
            if (!(r is SkinnedMeshRenderer) && !(r is MeshRenderer)) continue;

            foreach (Material m in r.materials)
            {
                if (m != null && m.HasProperty("_BaseColor")) lista.Add(m);
            }
        }

        materiales = lista.ToArray();
        coloresOriginales = new Color[materiales.Length];
        brillosOriginales = new Color[materiales.Length];

        for (int i = 0; i < materiales.Length; i++)
        {
            coloresOriginales[i] = materiales[i].GetColor("_BaseColor");

            // el brillo queda prendido pero en negro, asi no se nota hasta que recibe danio
            bool yaBrillaba = materiales[i].IsKeywordEnabled("_EMISSION") && materiales[i].HasProperty("_EmissionColor");
            brillosOriginales[i] = yaBrillaba ? materiales[i].GetColor("_EmissionColor") : Color.black;
            materiales[i].SetColor("_EmissionColor", brillosOriginales[i]);
            materiales[i].EnableKeyword("_EMISSION");
        }
    }

    // 0 = color normal, 1 = rojo completo
    void PintarRojo(float intensidad)
    {
        if (materiales == null) return;

        for (int i = 0; i < materiales.Length; i++)
        {
            Color rojizo = coloresOriginales[i] * colorDanio;
            rojizo.a = coloresOriginales[i].a;
            materiales[i].SetColor("_BaseColor", Color.Lerp(coloresOriginales[i], rojizo, intensidad));
            materiales[i].SetColor("_EmissionColor", Color.Lerp(brillosOriginales[i], colorDanio * brilloRojo, intensidad));
        }
    }

    void OnDestroy()
    {
        if (materiales == null) return;
        foreach (Material m in materiales) Destroy(m);
    }

    void ActualizarTexto()
    {
        if (textoVida != null) textoVida.text = "Vida: " + vida;
    }

    void MostrarMensaje(string mensaje)
    {
        if (textoMensaje != null) textoMensaje.text = mensaje;
    }

    void Reiniciar()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void IrAlMenu()
    {
        // si la escena menu no esta en Build Settings, se vuelve a empezar el nivel
        if (Application.CanStreamedLevelBeLoaded("menu"))
        {
            // el controlador de Starter Assets bloquea el mouse, lo liberamos para el menu
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            SceneManager.LoadScene("menu");
        }
        else
        {
            Reiniciar();
        }
    }
}
