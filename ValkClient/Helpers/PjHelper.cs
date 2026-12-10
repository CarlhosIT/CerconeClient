using ValkClient.Dtos;
using System.Collections.Generic;

namespace ValkClient.Helpers
{
    public static class PjHelper
    {
    

        public static PjsInfo? GetPjInfo(List<string> rows)
        {

            var pj = new PjsInfo
            {
                DataGeneral                 = new DataGeneral(),
                HabilidadesCombatientes     = new HabilidadesCombatientes(),
                HabilidadesNOCombatientes   = new HabilidadesNOCombatientes(),
                TitulosNobiliarios          = new TitulosNobiliarios(),

                Personaje   = Col(rows, 0),
                ID          = Col(rows, 1)
            };
            
            //Info General
            pj.DataGeneral.Clase                = Col(rows, 2);
            pj.DataGeneral.Raza                 = Col(rows, 3);
            pj.DataGeneral.Nacimiento           = Col(rows, 4);
            pj.DataGeneral.FechaConvercion      = Col(rows, 5);
            pj.DataGeneral.Sire                 = Col(rows, 6);
            pj.DataGeneral.Condicion            = Col(rows, 7);
            pj.DataGeneral.NCasaNobiliaria      = Col(rows, 8);
            pj.DataGeneral.EspCasaNobiliaria    = Col(rows, 9);
            pj.DataGeneral.TituloNobiliario     = Col(rows, 10);
            pj.DataGeneral.Rango                = Col(rows, 11);
            pj.DataGeneral.Profesion            = Col(rows, 12);
            pj.DataGeneral.Arma                 = Col(rows, 13);
            pj.DataGeneral.Armadura             = Col(rows, 14);
            pj.HP                               = Col(rows, 15);
            pj.Def                              = Col(rows, 16);
            pj.Mag                              = Col(rows, 17);
            pj.Valkens                          = [Col(rows, 18), Col(rows, 19)];
            pj.Inventario                       = Col(rows, 20);

            //habilidades combatientes
            pj.HabilidadesCombatientes.EspCasaNobiliaria = Col(rows, 21);
            pj.HabilidadesCombatientes.Linaje            = [Col(rows, 22), Col(rows, 23), Col(rows, 24)];
            pj.HabilidadesCombatientes.ArteDeGuerra      = [Col(rows, 25), Col(rows, 26), Col(rows, 27), Col(rows, 28), Col(rows, 29), Col(rows, 30), Col(rows, 31), Col(rows, 32), Col(rows, 33)];
            pj.HabilidadesCombatientes.LeccionesClase    = [Col(rows, 34), Col(rows, 35), Col(rows, 36), Col(rows, 37), Col(rows, 38), Col(rows, 39), Col(rows, 40), Col(rows, 41), Col(rows, 42)];
            //No combate skills
            pj.HabilidadesNOCombatientes.Exploracion    = [Col(rows, 43), Col(rows, 44)];
            pj.HabilidadesNOCombatientes.Investigacion  = [Col(rows, 45), Col(rows, 46)];
            pj.HabilidadesNOCombatientes.InutilizarM    = [Col(rows, 47), Col(rows, 48)];
            pj.HabilidadesNOCombatientes.Sigilo         = [Col(rows, 49), Col(rows, 50)];
            pj.HabilidadesNOCombatientes.Persuacion     = [Col(rows, 51), Col(rows, 52)];
            pj.HabilidadesNOCombatientes.Intimidacion   = [Col(rows, 53), Col(rows, 54)];
            pj.HabilidadesNOCombatientes.Voluntad       = [Col(rows, 55), Col(rows, 56)];
            pj.HabilidadesNOCombatientes.Percepcion     = [Col(rows, 57), Col(rows, 58)];
            pj.HabilidadesNOCombatientes.Fuerza         = [Col(rows, 59), Col(rows, 60)];
            //Titulos Nobiliarios
            pj.TitulosNobiliarios.Lord      = Col(rows, 61);
            pj.TitulosNobiliarios.Baron     = Col(rows, 62);
            pj.TitulosNobiliarios.Vizconde  = Col(rows, 63);
            pj.TitulosNobiliarios.Conde     = Col(rows, 64);
            pj.TitulosNobiliarios.Marques   = Col(rows, 65);
            pj.TitulosNobiliarios.Duque     = Col(rows, 66);
            //Recursos
            pj.Recursos.Madera      = Col(rows, 67);
            pj.Recursos.Minerales   = Col(rows, 68);
            pj.Recursos.Telas       = Col(rows, 69);
            pj.Recursos.Pieles      = Col(rows, 70);
            pj.Recursos.Gemas       = Col(rows, 71);
            pj.Recursos.Chatarra    = Col(rows, 72);
            pj.Recursos.Solventes   = Col(rows, 73);
            pj.Recursos.Plantas     = Col(rows, 74);
            pj.Recursos.Alimentos   = Col(rows, 75);
            pj.Recursos.Bebidas     = Col(rows, 76);
            //Costes
            pj.Mantenimiento        = Col(rows, 77);
            //DATA FINAL
            pj.Ataque = "1D20";
            return pj;
        }

        //Guardia por si las celdas estan completamente vacias, devuelve ""
        private static string Col(List<string> rows, int i) => i < rows.Count ? rows[i] ?? "" : "";

    }
}
