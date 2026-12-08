using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Plan de progresion del juego: que jefes salen en cada nivel y que escenas se usan.
///
/// Crealo UNA vez: clic derecho en Project > Create > DokiDoki > Run Plan,
/// guardalo EXACTAMENTE en  Assets/Resources/RunPlan  (la carpeta debe llamarse "Resources").
/// El juego lo encuentra solo: no hay que arrastrarlo a ninguna escena.
/// </summary>
[CreateAssetMenu(menuName = "DokiDoki/Run Plan", fileName = "RunPlan")]
public class RunPlan : ScriptableObject
{
    [Serializable]
    public class RunDefinition
    {
        public string label = "Nivel";
        [Min(1)] public int runNumber = 1;
        [Tooltip("Jefes de este nivel y el minuto en que aparece cada uno. Puedes repetir el mismo jefe varias veces")]
        public List<BossSpawn> bosses = new List<BossSpawn>();
    }

    [Header("Progresion")]
    [Tooltip("Cuantos niveles se pueden JUGAR. El siguiente a estos es la animacion final")]
    [Min(1)] public int playableRuns = 3;
    public List<RunDefinition> runs = new List<RunDefinition>();

    [Header("Escenas (nombres EXACTOS, y deben estar en Build Profiles)")]
    [Tooltip("Cinematica que se ve al pulsar Jugar, antes del gameplay. Vacio = ninguna")]
    public string introScene = "";
    [Tooltip("Activado: la cinematica sale antes de cada nivel. Desactivado: solo antes del nivel 1")]
    public bool introEveryRun = true;
    public string gameplayScene = "Level_1";
    [Tooltip("Animacion final (el 'nivel 4'). Se ve al superar el ultimo nivel jugable")]
    public string endingScene = "";
    [Tooltip("Escena a la que se va cuando termina la animacion final")]
    public string afterEndingScene = "MainMenu";

    static RunPlan instance;

    /// <summary>El plan, cargado desde Assets/Resources/RunPlan. Puede ser null si no existe.</summary>
    public static RunPlan Instance
    {
        get
        {
            if (instance == null) instance = Resources.Load<RunPlan>("RunPlan");
            return instance;
        }
    }

    public RunDefinition Get(int run)
    {
        foreach (var r in runs) if (r.runNumber == run) return r;
        return null;
    }

    /// <summary>¿Es el ultimo nivel que se puede jugar?</summary>
    public bool IsLastPlayable(int run) => run >= playableRuns;

    /// <summary>¿Este numero de nivel ya es la animacion final (no se juega)?</summary>
    public bool IsEnding(int run) => run > playableRuns;
}