using UnityEngine;

namespace Brinebell
{
    public sealed partial class BrinebellGame
    {
        static readonly Color ink = new Color32(9, 28, 54, 242);
        static readonly Color deep = new Color32(4, 20, 42, 205);
        static readonly Color foam = new Color32(255, 249, 222, 255);
        static readonly Color mint = new Color32(101, 244, 210, 255);
        static readonly Color gold = new Color32(255, 196, 69, 255);
        static readonly Color faded = new Color32(166, 201, 210, 255);
        static readonly Color[] flavorColors = { mint, new Color32(255, 126, 111, 255), gold, foam };
        static readonly string[] sizes = { "cm", "m", "km" };
        static readonly string[] scales = { "TIDE POOL", "SKY ISLANDS", "LUNAR ORBIT" };
        Font body, heading;
        GUIStyle label;
        float width;
        float Mid => width * .5f;
        float HudScale => Mathf.Min(Screen.width / (touchMode ? 1120f : 960f), Screen.height / 720f);

        void OnGUI()
        {
            if (label == null)
            {
                body = Resources.Load<Font>("Body");
                heading = Resources.Load<Font>("Heading");
                label = new GUIStyle { clipping = TextClipping.Clip };
            }
            float scale = HudScale;
            width = Screen.width / scale;
            Matrix4x4 before = GUI.matrix;
            GUI.matrix = Matrix4x4.TRS(new Vector3(0, (Screen.height - 720 * scale) / 2, 0),
                Quaternion.identity, Vector3.one * scale);
            switch (page)
            {
                case Page.Title: Title(); break;
                case Page.Dive: DiveHud(); break;
                case Page.Journal: Journal(); break;
                case Page.Finish: Victory(); break;
                default: PauseMenu(); break;
            }
            GUI.matrix = before;
        }

        static void Box(float x, float y, float w, float h, Color color, float radius = 12)
        {
            if (w <= 0) return;
            GUI.DrawTexture(new Rect(x,y,w,h), Texture2D.whiteTexture, ScaleMode.StretchToFill,
                true, 0, color, 0, radius);
        }

        void Text(float x, float y, float w, string text, int size, Color color, bool centered = false, bool bold = false)
        {
            label.font = bold ? heading : body;
            label.fontSize = size;
            label.normal.textColor = color;
            label.alignment = centered ? TextAnchor.MiddleCenter : TextAnchor.MiddleLeft;
            GUI.Label(new Rect(x,y,w,size * 1.4f), text, label);
        }

        bool Button(float x, float y, float w, string title, bool primary = false, bool enabled = true)
        {
            var area = new Rect(x,y,w,48);
            bool hover = enabled && area.Contains(Event.current.mousePosition);
            Color fill = primary ? gold : new Color32(28, 65, 88, 255);
            Box(x,y,w,48,hover ? mint : fill);
            Text(x,y+10,w,title,20,!enabled ? faded : hover || primary ? ink : foam,true);
            return enabled && GUI.Button(area, GUIContent.none, GUIStyle.none);
        }

        void Title()
        {
            float x = Mathf.Max(48, width * .09f);
            Box(x-32,115,489,480,ink,30);
            Text(x,157,420,"A REEF-TO-MOON FEAST",19,mint);
            Text(x-2,158,436,"BRINEBELL",104,foam,false,true);
            Text(x,308,430,"Start small. Take a bite of the Bell Moon.",22,foam);
            Text(x,354,425,touchMode ? "Steer with the left pad. Drag to look around." : "Swim with WASD and aim with the mouse.",18,faded);
            Text(x,380,425,touchMode ? "Hold BITE to feed. Tap your pearls to upgrade." : "Hold left click to feed. Open your log with Tab.",18,faded);
            string action = run.Finished ? "View your voyage" : hasSave ? "Continue  /  " + run.Place : "Dive in";
            if (Button(x,445,420,action,true)) StartDive();
            Text(x,516,420,touchMode ? "Push the pad to its edge to sprint" : "Space rises    /    Ctrl dives    /    Shift sprints",17,faded,true);
#if UNITY_STANDALONE && !UNITY_EDITOR
            if (Button(width-148,648,124,"Quit")) Application.Quit();
#endif
        }

        void DiveHud()
        {
            Box(24,24,270,110,deep,18);
            Text(44,34,235,run.Place.ToUpperInvariant(),24,foam,false,true);
            Box(44,82,228,8,new Color32(62,91,110,255),4);
            Box(44,82,228 * run.Growth,8,mint,4);
            Text(44,96,239,"Mass  " + run.Mass + " / " + run.Goal + "     •     " +
                (1 + run.Growth * 8).ToString("0.0") + " " + sizes[run.stage],17,mint);
            Box(width-220,24,196,81,deep);
            Text(width-220,32,196,run.pearls + " PEARLS",24,gold,true,true);
            Text(width-220,69,196,touchMode ? "Tap for upgrades" : "Tab    Log & upgrades",16,foam,true);

            if (transition > 0)
                Text(Mid-178,40,356,scales[run.stage]+"    "+(run.Route+1)+" / 9",24,foam,true,true);
            if (toastTime > 0)
            {
                Box(Mid-165,112,330,38,deep);
                Text(Mid-165,118,330,notification,18,gold,true);
            }
            bool ready = target != null && run.Ready(target.Kind) && !(target.Kind==3 && run.Shielded);
            Color aim = ready && target.Distance <= run.Reach ? mint : foam;
            float r = 5 + 4 * surge;
            Box(Mid-r-2,358-r,2*r+4,2*r+4,deep,20);
            Box(Mid-r,360-r,2*r,2*r,aim,20);
            if (target != null)
            {
                Box(Mid-155,405,310,82,deep);
                Text(Mid-155,410,310,target.Body.name,22,flavorColors[target.Kind],true,true);
                string hint = touchMode ? "Hold BITE to eat" : "Hold left click to bite";
                int required = target.Kind == 3 ? run.Goal : Voyage.Threshold[target.Kind];
                if (target.Kind==3 && run.Shielded) hint = "Shield up";
                else if (!ready)
                    hint = run.Mass < required
                        ? "Requires " + required + " mass"
                        : "Taste " + Voyage.Food[run.stage*4 + 2] + " first";
                else if (target.Distance > run.Reach) hint = "Swim closer";
                Text(Mid-155,442,310,hint,17,foam,true);
                Box(Mid-125,473,250 * target.Hp / target.Max,5,aim,3);
            }
            if (run.Shielded) MarkGuide(feast.Beacon);
            else if (guide != null && guide != target && (tracking || run.Ready(3))) MarkGuide(guide.Body);
            if (touchMode) DrawTouchControls();
            Box(Mid-225,602,450,94,deep,18);
            string objective = run.Shielded ? "Swim through the tide ring to break the shield"
                : run.Ready(3) ? "Devour the " + run.Meal(3) + "    /    Phase " + (run.seals+1) + " of " + (run.Locks+1)
                : run.Mass >= run.Goal ? "Taste the " + run.Meal(2)
                : "Grow to " + run.Goal + " mass    /    " + (touchMode ? "Hold FIND" : "Right click") + " to track food";
            Text(Mid-225,611,450,objective,18,foam,true);
            if (run.frenzy > 0)
                Text(Mid-225,643,450,"FRENZY    x2 POWER & PEARLS    " + Mathf.CeilToInt(run.frenzy) + "s",22,gold,true,true);
            else
            {
                for (int i = 0; i < 3; i++)
                    Box(Mid-192+i*23,657,16,16,(run.flavors & (1 << i)) == 0 ? Color.gray : flavorColors[i],8);
                string timer = run.chainTime > 0 ? "    " + Mathf.CeilToInt(run.chainTime) + "s" : "";
                Text(Mid-105,652,317,"Chain three flavors for frenzy" + timer,17,mint);
            }
        }

        void MarkGuide(Transform focus)
        {
            Vector3 screen = eye.WorldToViewportPoint(focus.position);
            float x = (screen.x-.5f) * width;
            float y = (.5f-screen.y) * 720;
            if (screen.z < 0)
            {
                x = x > 0 ? -width : width;
                y = -y;
            }
            float reduction = Mathf.Max(1, Mathf.Abs(x)/(Mid-110), Mathf.Abs(y)/190);
            x = Mid + x/reduction;
            y = 360 + y/reduction;
            if (run.Shielded && Mathf.Abs(x-Mid)<100 && Mathf.Abs(y-360)<50) y -= 98;
            Box(x-93,y-19,186,38,ink);
            Text(x-93,y-13,186,focus.name,18,gold,true);
        }

        void Journal()
        {
            float x = Mid-427;
            Box(x,48,854,624,ink,24);
            Text(x+36,70,560,"FEEDING LOG",48,foam,false,true);
            Text(x+654,90,176,run.pearls+" pearls",24,gold,true);
            for (int i = 0; i < 3; i++)
            {
                float left = x + 36 + i * 265;
                int level = run.levels[i];
                Text(left,155,238,Voyage.Traits[i] + "    " + level + " / " + Voyage.MaxLevel,21,mint);
                string prefix = touchMode ? "" : "[" + (i+1) + "]   ";
                string price = level == Voyage.MaxLevel ? "Maxed" : prefix + run.Cost(i) + " pearls";
                bool available = level < Voyage.MaxLevel && run.pearls >= run.Cost(i);
                if (Button(left,199,246,price,available,available)) Upgrade(i);
                Text(left,290,244,Voyage.Realms[i].ToUpperInvariant(),27,gold,false,true);
                for (int j = 0; j < 4; j++)
                {
                    int index = 4*i + j;
                    float row = 345 + 40*j;
                    bool found = j == 3 ? (run.medals & (1 << (i*9+6))) != 0 : run.Found(index);
                    Box(left,row+6,14,14,found ? flavorColors[j] : Color.gray,7);
                    Text(left+27,row,219,found ? Voyage.Food[index] : "Undiscovered",18,found ? foam : faded);
                }
            }
            Text(x,506,854,run.Stars+" / 27 stars    •    Earn one each for a guardian, a flavor chain and eating all 19 meals.",18,mint,true);
            Text(x,536,854,"Chain three flavors within 12 seconds of each other to double bite force and pearl rewards.",17,faded,true);
            if (Button(Mid-126,580,252,"Return to dive",true)) StartDive();
        }

        void PauseMenu()
        {
            float x = Mid-250;
            Box(x,99,500,522,ink,25);
            if (page == Page.Restart)
            {
                Text(x,168,500,"START OVER?",50,foam,true,true);
                Text(x,260,500,"This replaces your saved voyage.",20,faded,true);
                if (Button(x+60,364,380,"Start a new voyage",true)) Restart();
                if (Button(x+60,430,380,"Cancel")) Open(Page.Paused);
                return;
            }
            Text(x,116,500,"PAUSED",48,foam,true,true);
            Text(x,197,500,touchMode ? "Left pad swims   /   Drag to aim   /   Hold BITE to eat" : "WASD swim   /   Space rise   /   Ctrl dive   /   Shift sprint",17,foam,true);
            Text(x,226,500,touchMode ? "Hold FIND to track   /   Tap pearls to open the log" : "Left click bites   /   Right click tracks   /   Tab opens log",17,foam,true);
            Text(x+48,285,125,"Look speed",18,mint);
            sensitivity = GUI.HorizontalSlider(new Rect(x+181,292,265,22),sensitivity,.5f,5);
            Text(x+48,336,125,"Volume",18,mint);
            AudioListener.volume = GUI.HorizontalSlider(new Rect(x+181,343,265,22),AudioListener.volume,0,1);
            if (Button(x+48,405,404,"Resume",true)) { Save(); StartDive(); }
            if (Button(x+48,470,404,"New voyage")) Open(Page.Restart);
            if (Button(x+48,535,404,"Save and return to title")) { Save(); Open(Page.Title); }
        }

        void Victory()
        {
            int seconds = (int)run.elapsed;
            Box(Mid-320,151,640,418,ink,28);
            Text(Mid-320,191,640,"THE MOON IS YOURS",60,gold,true,true);
            Text(Mid-320,302,640,"Nine dives complete    /    " + run.Stars + " of 27 stars",23,foam,true);
            string duration = (seconds / 60) + ":" + (seconds % 60).ToString("00");
            Text(Mid-320,350,640,run.eaten + " swallowed     /     " + duration + "     /     " + run.pearls + " pearls left",20,mint,true);
            if (Button(Mid-174,456,348,"Dive again",true)) Restart();
        }
    }
}
