using UnityEngine;

namespace Brinebell
{
    public sealed partial class BrinebellGame : MonoBehaviour
    {
        enum Page { Title, Dive, Journal, Paused, Finish, Restart }
        const string SaveKey = "brinebell.voyage";
        readonly Feast feast = new Feast();
        Voyage run;
        Camera eye;
        Material sky;
        Swimmer pilot;
        Crumbs crumbs;
        Fins fins;
        Chimes sfx;
        Tides score;
        Page page;
        Feast.Serving target, guide;
        string notification;
        float toastTime, cooldown, surge, transition;
        float sensitivity = 2.2f;
        bool hasSave;
        int ignoreThrough;

        void Awake()
        {
            touchMode = Application.isMobilePlatform;
            if (touchMode) Application.targetFrameRate = 60;
            Part.Load();
            eye = new GameObject("Swimmer").AddComponent<Camera>();
            eye.tag = "MainCamera";
            eye.nearClipPlane = .025f;
            eye.farClipPlane = 120;
            eye.fieldOfView = 72;
            eye.clearFlags = CameraClearFlags.Skybox;
            eye.gameObject.AddComponent<AudioListener>();
            pilot = eye.gameObject.AddComponent<Swimmer>();
            crumbs = eye.gameObject.AddComponent<Crumbs>();
            fins = eye.gameObject.AddComponent<Fins>();
            sfx = gameObject.AddComponent<Chimes>();
            score = gameObject.AddComponent<Tides>();
            sky = new Material(Resources.Load<Shader>("Seascape"));
            RenderSettings.skybox = sky;
            ReadSave();
            EnterRealm();
            Open(Page.Title);
        }

        void ReadSave()
        {
            if (PlayerPrefs.HasKey(SaveKey))
            {
                try { run = JsonUtility.FromJson<Voyage>(PlayerPrefs.GetString(SaveKey)); }
                catch (System.ArgumentException) { run = null; }
            }
            if (run != null && run.stage == 2 && run.Gone(Voyage.Crown) && run.bossDamage == 0)
            {
                run.leg = 2;
                run.bossDamage = run.Health(3);
                run.seals = run.Locks;
            }
            hasSave = run != null && run.Valid();
            if (!hasSave) run = new Voyage();
            sensitivity = Mathf.Clamp(PlayerPrefs.GetFloat("brinebell.look", 2.2f), .5f, 5);
            AudioListener.volume = Mathf.Clamp01(PlayerPrefs.GetFloat("brinebell.volume", .8f));
        }

        void Save()
        {
            PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(run));
            PlayerPrefs.SetFloat("brinebell.look", sensitivity);
            PlayerPrefs.SetFloat("brinebell.volume", AudioListener.volume);
            PlayerPrefs.Save();
            hasSave = true;
        }

        void EnterRealm()
        {
            sky.SetFloat("_Stage", run.stage);
            sky.SetTexture("_Horizon", Resources.Load<Texture2D>("Horizon"+run.stage));
            Color mist = run.stage == 0 ? new Color(.05f,.68f,.74f,.044f)
                : run.stage == 1 ? new Color(.99f,.7f,.55f,.032f) : new Color(.14f,.08f,.32f,.017f);
            Shader.SetGlobalVector("_Mist", (Vector4)mist);
            Shader.SetGlobalVector("_SunDir", new Vector4(-.4f,.8f,-.5f,0));
            pilot.ResetPose();
            crumbs.Clear();
            feast.Build(run);
            target = guide = null;
            toastTime = surge = cooldown = 0;
            score.PlayStage(run.stage);
            Shader.SetGlobalFloat("_Route",run.Route);
            transition = 1.2f;
        }

        void Open(Page next)
        {
            fingers.Clear();
            page = next;
            bool playing = page == Page.Dive;
            Time.timeScale = playing || page == Page.Title ? 1 : 0;
            Cursor.lockState = playing && !touchMode ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !playing || touchMode;
            ignoreThrough = Time.frameCount + 1;
        }

        void StartDive()
        {
            if (page == Page.Title) pilot.ResetPose();
            Open(run.Finished ? Page.Finish : Page.Dive);
        }

        void Restart()
        {
            run = new Voyage();
            EnterRealm();
            Save();
            StartDive();
        }

        void Upgrade(int trait)
        {
            if (run.Buy(trait))
            {
                sfx.Buy();
                Save();
                Notify(Voyage.Traits[trait] + " upgraded");
            }
            else sfx.Denied();
        }

        void Notify(string text)
        {
            notification = text;
            toastTime = 1.6f;
        }

        void Update()
        {
            if (page == Page.Title)
            {
                float t = Time.time;
                eye.transform.SetPositionAndRotation(new Vector3(-1.1f, 4.1f + Mathf.Sin(t)*.15f,-11.5f),
                    Quaternion.Euler(5, -7 + Mathf.Sin(t*.3f)*4, 0));
                if (Input.GetKeyDown(KeyCode.Return)) StartDive();
                return;
            }
            if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P))
            {
                if (page == Page.Dive) { Save(); Open(Page.Paused); }
                else if (page == Page.Restart) Open(Page.Paused);
                else if (!run.Finished) StartDive();
                return;
            }
            if (Input.GetKeyDown(KeyCode.Tab) && (page == Page.Dive || page == Page.Journal))
            {
                if (page == Page.Dive) Open(Page.Journal);
                else StartDive();
                return;
            }
            if (page == Page.Dive || page == Page.Journal)
            {
                if (Input.GetKeyDown(KeyCode.Alpha1)) Upgrade(0);
                if (Input.GetKeyDown(KeyCode.Alpha2)) Upgrade(1);
                if (Input.GetKeyDown(KeyCode.Alpha3)) Upgrade(2);
            }
            if (page != Page.Dive || Time.frameCount <= ignoreThrough) return;
            ReadControls();
            if (page != Page.Dive) return;
            float dt = Time.deltaTime;
            run.Tick(dt);
            toastTime -= dt;
            cooldown -= dt;
            transition -= dt;
            surge = Mathf.MoveTowards(surge, 0, dt * 6);
            pilot.Swim(dt, run.Speed, sensitivity, stick, lookDelta, lift);
            target = feast.Aim(eye.transform, run, out guide, tracking);
            feast.ResolveOverlap(eye.transform);
            if (feast.UpdateRing(eye.transform,run))
            {
                Notify("Shield broken! Double bite force");
                sfx.Frenzy();
                Save();
            }
            fins.Frenzy = run.frenzy > 0;
            float fov = 72 + run.Growth * 5 + pilot.Speed * .32f + (fins.Frenzy ? 5 : 0) - surge * 6;
            eye.fieldOfView = Mathf.Lerp(eye.fieldOfView, fov, 1 - Mathf.Exp(-dt * 15));
            if (biting && cooldown <= 0) Bite();
        }

        void Bite()
        {
            if (target == null) return;
            if (!run.Ready(target.Kind) || target.Distance > run.Reach)
            {
                if (bitePressed) sfx.Denied();
                return;
            }
            cooldown = run.frenzy > 0 ? .125f : .265f;
            surge = 1;
            fins.Snap();
            Vector3 point = eye.transform.position + eye.transform.forward * target.Distance;
            int damage = target.Kind == 3 ? run.Strike() : run.Power;
            if (damage == 0) return;
            bool eaten = target.Chomp(point,damage);
            if (target.Kind == 3 && run.Shielded)
            {
                Notify("Swim through the golden ring!");
                sfx.Buy();
                Save();
            }
            sfx.Bite(target.Kind % 3, eaten);
            crumbs.Burst(point, flavorColors[target.Kind], eaten);
            if (!eaten) return;

            int kind = target.Kind;
            int previous = run.flavors;
            int payout = run.Swallow(target.Slot);
            Notify(target.Body.name + "    +" + payout + " pearls");
            if (previous != 0 && run.flavors == 0 && kind != 3) sfx.Frenzy();
            target = null;
            guide = null;
            if (run.Finished)
            {
                sfx.Win();
                Open(Page.Finish);
            }
            else if (kind == 3)
            {
                run.Ascend();
                sfx.Ascend();
                EnterRealm();
            }
            Save();
        }

        void OnApplicationFocus(bool focused)
        {
            if (!focused && page == Page.Dive) { Save(); Open(Page.Paused); }
        }

        void OnApplicationPause(bool paused)
        {
            if (paused && run != null) Save();
        }

        void OnDestroy()
        {
            Time.timeScale = 1;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            feast.Clear();
            if (eye) Destroy(eye.gameObject);
            Destroy(sky);
            Part.Unload();
        }
    }
}
