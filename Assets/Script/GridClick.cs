using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Matatena
{
    public class GridClick : MonoBehaviour, IPointerClickHandler
    {
        #region Properties
        public GameControler controller;
        public int maxItems = 3;
        #endregion

        #region PublicMethods
        public void OnPointerClick(PointerEventData eventData)
        {
            if (transform.childCount >= maxItems)
            {
                Debug.Log("No se pueden colocar más objetos en esta casilla.");
                return;
            }
            controller.MoverDado(transform);
        }
        #endregion

    }
}
