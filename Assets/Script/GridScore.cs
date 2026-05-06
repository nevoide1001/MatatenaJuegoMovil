using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using TMPro;

namespace Matatena
{
    public class GridScore : MonoBehaviour
    {

        #region Fields

        public TextMeshProUGUI scoreText;

        public GridScore gridOpuesto;

        public GameManagerUI gameManager;

        public int score;
        private int totalScore;
        private int repeticiones;
        #endregion

        #region public methods
        public int ObtenerScore()
        {
            List<Dado> dados = new List<Dado>();
            foreach (Transform child in transform)
            {
                if (child.TryGetComponent(out Dado d))
                {
                    dados.Add(d);
                }
            }

            int totalScore = 0;
            for (int i = 0; i < dados.Count; i++)
            {
                int valor = dados[i].valor;
                int repeticiones = contarRepeticiones(dados, valor);

                //Logros
                if (repeticiones == 2)
                {
                    gameManager.logro3 = true;
                }
                else if (repeticiones == 3)
                {
                    gameManager.logro4 = true;
                }
                
                totalScore += valor * repeticiones;
            }

            score = totalScore;
            scoreText.text = score.ToString();
            return totalScore;
        }

        public int contarRepeticiones(List<Dado> dados, int valor)
        {
            int repeticiones = 0;
            for (int i = 0; i < dados.Count; i++)
            {
                if (dados[i].valor == valor)
                {
                    repeticiones++;
                }
            }
            return repeticiones;

        }

        public void EliminarEnOpuesto(int valor)
        {
            List<Dado> dados = new List<Dado>();

            foreach (Transform child in gridOpuesto.transform)
            {
                if (child.TryGetComponent(out Dado d))
                {
                    dados.Add(d);
                }
            }
            for (int i = 0; i < dados.Count; i++)
            {
                if (dados[i].valor == valor)
                {
                    Destroy(dados[i].gameObject);
                    gameManager.logro5 = true;
                }

                

            }
           
        }
        #endregion
    }
}


