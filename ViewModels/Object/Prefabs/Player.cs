using GAMENGINE.ViewModels.Object;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;
using R3;

namespace GAMENGINE.ViewModels.Object.Prefabs
{
    public class Player : GameObject
    {
        private float health = 100;

        public void Damage(float damage) 
        {
            health -= damage;
        }

    }
}
