using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Matatena
{
    public class Logros : MonoBehaviour
{
        #region Fields
        public GameObject PanelDeLogros;
        [SerializeField] private GameObject logro1;
        [SerializeField] private GameObject logro2;
        [SerializeField] private GameObject logro3;
        [SerializeField] private GameObject logro4;
        [SerializeField] private GameObject logro5;
        [SerializeField] private GameObject logro6;
        [SerializeField] private GameObject logro7;
        #endregion

        #region PublicMethods
        public void Logro1()
        {
           if (logro1.activeSelf == false)
            {
                logro1.SetActive(true);
            }
        }

        public void Logro2()
        {
            if (logro2.activeSelf == false)
            {
                logro2.SetActive(true);
            }
        }

        public void Logro3()
        {
            if (logro3.activeSelf == false)
            {
                logro3.SetActive(true);
            }
        }

        public void Logro4()
        {
            if (logro4.activeSelf == false)
            {
                logro4.SetActive(true);
            }
        }

        public void Logro5()
        {
            if (logro5.activeSelf == false)
            {
                logro5.SetActive(true);
            }
        }

        public void Logro6()
        {
            if (logro6.activeSelf == false)
            {
                logro6.SetActive(true);
            }
        }

        public void Logro7()
        {
            if (logro7.activeSelf == false)
            {
                logro7.SetActive(true);
            }
        }

        #endregion
    }
}
