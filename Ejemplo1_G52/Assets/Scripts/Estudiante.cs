using UnityEngine;
using System;

namespace packagePersona 
{
    public class Estudiante
    {
        private string codeE;
        private string nameCarreraE;

        public Estudiante()
        {
        }

        public Estudiante(string codeE, string nameCarreraE)
        {
            this.codeE = codeE;
            this.nameCarreraE = nameCarreraE;
        }

        public string CodeE { get => codeE; set => codeE = value; }
        public string NameCarreraE { get => nameCarreraE; set => nameCarreraE = value; }
    }
}