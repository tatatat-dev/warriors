using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace warriors
{
    public static class ProjectileManager
    {
       private static List<Arrow> arrowList = new List<Arrow>(); 
       public static void AddArrow(Vector2 pos, int facingAngleDeg, Team team)
       {
            arrowList.Add(new Arrow(team, facingAngleDeg, pos));
       }
       
       public static void UpdateAll()
        {
            for (int i = arrowList.Count-1; i >= 0; i--)
            {
                if (arrowList[i].isIAlive == false) arrowList.Remove(arrowList[i]);
                arrowList[i].Update();
            }
        }
    }
}
