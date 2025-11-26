using SAPbouiCOM;
using System;
using System.Collections.Generic;
using System.Text;

namespace TESTE_Projeto.Controller
{
    class Eventos
    {
        public static void SBO_Application_AppEvent(BoAppEventTypes EventType)
        {
            switch(EventType)
            {
                case BoAppEventTypes.aet_ShutDown:
                case BoAppEventTypes.aet_CompanyChanged:
                case BoAppEventTypes.aet_FontChanged:
                case BoAppEventTypes.aet_LanguageChanged:
                case BoAppEventTypes.aet_ServerTerminition:
                    System.Windows.Forms.Application.Exit();
                    break;
                default:
                    break;
            }
        }

        public static void SBO_Application_MenuEvent(ref MenuEvent pVal, out bool BubbleEvent)
        {
            BubbleEvent = true;
            if (pVal.BeforeAction && pVal.MenuUID == "mDS_Teste")
            {
                vPainel.Form();
            }
        }
    }
}
