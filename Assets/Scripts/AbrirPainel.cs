using UnityEngine;

public class GerenciadorDePaineis : MonoBehaviour
{
    // Ativa o painel enviado pelo botão
    public void Abrir(GameObject painel)
    {
        if (painel != null) painel.SetActive(true);
    }

    // Desativa o painel enviado pelo botão
    public void Fechar(GameObject painel)
    {
        if (painel != null) painel.SetActive(false);
    }

    // Alterna o estado do painel enviado pelo botão
    public void Alternar(GameObject painel)
    {
        if (painel != null)
        {
            painel.SetActive(!painel.activeSelf);
        }
    }
}


