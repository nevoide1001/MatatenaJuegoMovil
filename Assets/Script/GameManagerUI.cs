using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UIElements;

namespace Matatena
{
    public class GameManagerUI : MonoBehaviour
    {
        #region Fields

        [SerializeField] private GameObject CanvasTitle;
        [SerializeField] private GameObject GameControler;
        [SerializeField] private GameObject FondoNegro;
        [SerializeField] private GameObject Jugador2TXT;
        [SerializeField] private GameObject BotTxt;
        [SerializeField] private GameObject BotZZZ;
        [SerializeField] private GameObject panelDeLogros;

        public Logros logros;

        public bool logro1 = false;
        public bool logro2 = false;
        public bool logro3 = false;
        public bool logro4 = false;
        public bool logro5 = false;
        public bool logro6 = false;
        public bool logro7 = false;

        #endregion

        #region Callbacks
        void Start()
        {
            CanvasTitle.SetActive(true);
            GameControler.SetActive(false);
            FondoNegro.SetActive(true);
            Jugador2TXT.SetActive(false);
            BotTxt.SetActive(false);
            BotZZZ.SetActive(false);
            panelDeLogros.SetActive(false);
        }
        
        void Update()
        {
            if (Input.GetKeyUp(KeyCode.Escape))
            {
                CanvasTitle.SetActive(true);
                GameControler.SetActive(false);
                FondoNegro.SetActive(true);
                Jugador2TXT.SetActive(false);
                BotTxt.SetActive(false);
                BotZZZ.SetActive(false);
                panelDeLogros.SetActive(false);

            }
        }
        #endregion

        #region PublicMethods

        public void StartGameJVSJ()
        {
            CanvasTitle.SetActive(false);
            GameControler.SetActive(true);
            FondoNegro.SetActive(false);
            Jugador2TXT.SetActive(true);
            BotTxt.SetActive(false);
            BotZZZ.SetActive(false);
            logro1 = true;
        }
        public void StartGameJVSBoot()
         {
            CanvasTitle.SetActive(false);
            GameControler.SetActive(true);
            FondoNegro.SetActive(false);
            Jugador2TXT.SetActive(false);
            BotTxt.SetActive(true);
            BotZZZ.SetActive(true);
            logro2 = true;
        }
        public void OpenClossePanelDeLogros()
        {
            if (panelDeLogros.activeSelf)
            {
                panelDeLogros.SetActive(false);
            }
            else
            {
                panelDeLogros.SetActive(true);

                if (logro1 == true)
                {
                    logros.Logro1();
                }

                if (logro2 == true)
                {
                    logros.Logro2();
                }

                if (logro3 == true)
                {
                    logros.Logro3();
                }

                if (logro4 == true)
                {
                    logros.Logro4();
                }

                if (logro5 == true)
                {
                    logros.Logro5();
                }

                if (logro6 == true)
                {
                    logros.Logro6();
                }

                if (logro7 == true)
                {
                    logros.Logro7();
                }
            }
        }

        public void ExitGame()
        {
            Application.Quit();
        }
        #endregion

    }
}
