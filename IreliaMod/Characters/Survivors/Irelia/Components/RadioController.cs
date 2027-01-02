using RoR2;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace IreliaMod.Survivors.Irelia.Components
{
    internal class RadioController : MonoBehaviour
    {

        private CharacterBody body;

        private void Awake()
        {
            body = GetComponent<CharacterBody>();
        }

        private void Update()
        {

        }

        private bool IsOwner()
        {
            return body && body.hasEffectiveAuthority && body.isPlayerControlled;
        }

        private void OnDestroy()
        {
            StopRadio();
        }

        public void PlayRadio()
        {
            if (!IsOwner())
                return;

            if (!IreliaConfig.radio.Value)
                return;

            Util.PlaySound("Play_Radio", gameObject);
        }

        public void StopRadio()
        {
            if (!IsOwner())
                return;

            Util.PlaySound("Stop_Radio", gameObject);
        }

    }
}
