using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Matatena
{
    public class BotZZZ : MonoBehaviour
    {
        #region Fields

        public GameControler gameControler;

        public List<Transform> gridsBot;
        public int maxPorGrid = 3;

        #endregion
        #region public methods
        
        public void JugarTurnoBot()
        {
            List<Transform> gridsDisponibles = new List<Transform>();
            foreach (Transform grid in gridsBot)
            {
                if (grid.childCount < maxPorGrid)
                {
                    gridsDisponibles.Add(grid);
                }
            }
            if (gridsDisponibles.Count > 0)
            {
                Transform gridSeleccionada = gridsDisponibles[Random.Range(0, gridsDisponibles.Count)];
                gameControler.MoverDado(gridSeleccionada);
            }
            Debug.Log("Grids disponibles: " + gridsBot.Count);

        }

        #endregion

    }
}
