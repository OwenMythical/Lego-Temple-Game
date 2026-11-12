using System.Collections;
using System.Collections.Generic;
using Unity.LEGO.Minifig;
using UnityEngine;

public class Cutscene : MonoBehaviour
{
    public Camera Main;
    public Camera CutsceneCam;
    public MinifigController Controller;

    void Start()
    {
        StartCoroutine(Timer());
    }

    IEnumerator Timer()
    {
        yield return new WaitForSeconds(8f);
        Main.enabled = true;
        CutsceneCam.enabled = false;
        Controller.SetInputEnabled(true);
    }
}
