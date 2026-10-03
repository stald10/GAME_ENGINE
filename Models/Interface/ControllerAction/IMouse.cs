using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GAMENGINE.Models.Interface.ControllerAction
{
    public interface IMouse
    {
        int GetX();
        int GetY();
        bool IsLeftMouseBtnPressed();
        bool IsRightMouseBtnPressed();
    }
}
