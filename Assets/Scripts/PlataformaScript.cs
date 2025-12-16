using UnityEngine;

public class PlataformaScript : MonoBehaviour
{
    Collider col;
    MeshRenderer mr;

    private bool contando = false;
    public float cantidadTiempo = 4f;
    private float cantidadActual;

    void Start()
    {
        col = GetComponent<Collider>();
        mr = GetComponent<MeshRenderer>();
        cantidadActual = cantidadTiempo;
    }

    // Update is called once per frame
    void Update()
    {
        Debug.Log(cantidadActual);
        if (contando)
        {
            cantidadActual -= Time.deltaTime;
            if (cantidadActual <= 0f)
            {
                Desactivar();
                if (cantidadActual < -cantidadTiempo)
                {
                    Desactivar(true);
                    contando = false;
                    cantidadActual = 0f;
                }
            }
        }
    }

    public void CuentaAtras()
    {
        if (!contando)
        {
            Debug.Log("empezando cuenta");
            contando = true;
            cantidadActual = cantidadTiempo;
        }

    }

    private void Desactivar(bool estado = false)
    {
        Debug.Log("desactivao");
        col.enabled = estado;
        mr.enabled = estado;
    }
}
