using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UIElements;

namespace Matatena
{
    public class GameControler : MonoBehaviour
    {
        #region Fields

        [SerializeField] private GameObject FinalScorePanel;
        [SerializeField] private GameObject BotZZZ;

        public List<GameObject> CarasDado;

        public BotZZZ bot;

        public Transform caja1;
        public Transform caja2;
        public Transform grid1;
        public Transform grid2;
        public Transform grid3;
        public Transform grid4;
        public Transform grid5;
        public Transform grid6;

        private GameObject dadoActual;
        public Turno turnoActual;

        public GridScore gridScore1;
        public GridScore gridScore2;
        public GridScore gridScore3;
        public GridScore gridScore4;
        public GridScore gridScore5;
        public GridScore gridScore6;

        public TextMeshProUGUI scoreJ1;
        public TextMeshProUGUI scoreJ2;

        public GameManagerUI GameManager;

        private int puntosJ1;
        private int puntosJ2;

        #endregion

        #region Callbacks
        void Start()
        {
            VaciarGrid(grid1);
            VaciarGrid(grid2);
            VaciarGrid(grid3);
            VaciarGrid(grid4);
            VaciarGrid(grid5);
            VaciarGrid(grid6);

            FinalScorePanel.SetActive(false);
            turnoActual = Turno.J1;
            LanzarDado();

        }

        void Update()
        {

            

        }
        #endregion

        #region PublicMethods

        public enum Turno
        {
            J1,
            J2
        }
        public void LanzarDado()
        {
            int random = Random.Range(0, CarasDado.Count);

            if (turnoActual == Turno.J1)
            {
                dadoActual = Instantiate(CarasDado[random]);
                dadoActual.transform.SetParent(caja1, false); 
                dadoActual.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
                grid1.GetComponent<GridScore>().ObtenerScore();
                grid2.GetComponent<GridScore>().ObtenerScore();
                grid3.GetComponent<GridScore>().ObtenerScore();

            }
            else
            {
                dadoActual = Instantiate(CarasDado[random]);
                dadoActual.transform.SetParent(caja2, false); 
                dadoActual.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
                grid4.GetComponent<GridScore>().ObtenerScore();
                grid5.GetComponent<GridScore>().ObtenerScore();
                grid6.GetComponent<GridScore>().ObtenerScore();

            }   
            Debug.Log("Dado lanzado: ");
            
        }

        public void MoverDado(Transform grid)
        {
            if (dadoActual != null)
            {
                dadoActual.transform.SetParent(grid);
                dadoActual.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
                dadoActual.transform.localScale = Vector3.one;
                dadoActual.transform.localRotation = Quaternion.identity;
                grid.GetComponent<GridScore>().EliminarEnOpuesto(dadoActual.GetComponent<Dado>().valor);

            }
            grid.GetComponent<GridScore>().ObtenerScore();
            ComprobarVictoria();    
            CambiarTurno();

        }

        public void CambiarTurno()
        {
            if (turnoActual == Turno.J1)
            {
                turnoActual = Turno.J2;
            }
            else
            {
                turnoActual = Turno.J1;
            }
            LanzarDado();
            iniciarTurno();
        }
        public void iniciarTurno()
        {
            if (turnoActual == Turno.J2 && BotZZZ.activeSelf)
            {
                StartCoroutine(TurnoBot());
            }
            
        }

        public void ComprobarVictoria()
        {
            bool j1Completo =
                grid1.childCount > 2 &&
                grid2.childCount > 2 &&
                grid3.childCount > 2;

            bool j2Completo =
                grid4.childCount > 2 &&
                grid5.childCount > 2 &&
                grid6.childCount > 2;

            if (j1Completo)
            {
                FinDelJuego(Turno.J1);
            }
            else if (j2Completo)
            {
                FinDelJuego(Turno.J2);
            }
        }
        void VaciarGrid(Transform grid)
        {
            for (int i = grid.childCount - 1; i >= 0; i--)
            {
                Destroy(grid.GetChild(i).gameObject);
            }
        }

        public void CalcularPuntos()
        {
            grid1.GetComponent<GridScore>().ObtenerScore();
            grid2.GetComponent<GridScore>().ObtenerScore();
            grid3.GetComponent<GridScore>().ObtenerScore();
            grid4.GetComponent<GridScore>().ObtenerScore();
            grid5.GetComponent<GridScore>().ObtenerScore();
            grid6.GetComponent<GridScore>().ObtenerScore();
            puntosJ1 = gridScore1.ObtenerScore() + gridScore2.ObtenerScore() + gridScore3.ObtenerScore();
            puntosJ2 = gridScore4.ObtenerScore() + gridScore5.ObtenerScore() + gridScore6.ObtenerScore();
        }
        #endregion

        #region PrivateMethods

        IEnumerator TurnoBot()
        {
            yield return null;
            yield return new WaitForSeconds(1f);
            bot.JugarTurnoBot();

            Debug.Log("BOT ACTIVO");
            

        }

        private void FinDelJuego(Turno ganador)
        {
            CalcularPuntos();
            FinalScorePanel.SetActive(true);
            caja1.gameObject.SetActive(false);
            caja2.gameObject.SetActive(false);

            scoreJ1.text = "Puntos J1: " + puntosJ1;
            scoreJ2.text = "Puntos J2: " + puntosJ2;

            if (puntosJ1 >= 162 || puntosJ2 >= 162)
            {
                GameManager.logro6 = true;
            }
        }
        #endregion

    }
}
