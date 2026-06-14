using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class ScriptCambioScena : MonoBehaviour
{
    // Start is called before the first frame update
    public void ScenaSuccessiva()
    {//Codice che cambia alla prossima scena(se vai su unity -> file -> build settings, puoi vedere come sono ordinate le scene ma in questo momento
     // L'ordine è: Menu 0, Livello_1 1)
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void ScenaSuccessivaSpecifica(int i)
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + i);
    }

    public void ScenaPrecedente()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex - 1);
    }
}
