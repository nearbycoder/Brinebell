using UnityEngine;

namespace Brinebell
{
    public sealed partial class BrinebellGame
    {
        enum Gesture { Move, Look, Eat, Track, Up, Down, Menu, Book }
        readonly System.Collections.Generic.Dictionary<int, Gesture> fingers = new();
        Vector2 stick, lookDelta;
        float lift;
        bool biting, tracking, bitePressed;
        bool touchMode;

        Rect TouchArea(Gesture action)
        {
            switch (action)
            {
                case Gesture.Move: return new Rect(42, 462, 192, 192);
                case Gesture.Eat: return new Rect(width - 186, 481, 144, 144);
                case Gesture.Track: return new Rect(width - 167, 359, 106, 106);
                case Gesture.Up: return new Rect(width - 306, 451, 98, 98);
                case Gesture.Down: return new Rect(width - 306, 559, 98, 98);
                case Gesture.Menu: return new Rect(width - 144, 122, 120, 60);
                case Gesture.Book: return new Rect(width - 220, 24, 196, 81);
                default: return default;
            }
        }

        Gesture BeginGesture(Vector2 point)
        {
            for (Gesture g = Gesture.Eat; g <= Gesture.Book; g++)
                if (TouchArea(g).Contains(point)) return g;
            return point.x < width * .36f && point.y > 320 ? Gesture.Move : Gesture.Look;
        }

        void ReadControls()
        {
            stick = lookDelta = Vector2.zero;
            lift = 0;
            biting = bitePressed = tracking = false;
            bool useTouch = Input.touchCount > 0;
            if (touchMode && !useTouch && !Application.isMobilePlatform &&
                (Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1) ||
                Input.GetAxisRaw("Mouse X") != 0 || Input.GetAxisRaw("Mouse Y") != 0))
            {
                touchMode = false;
                fingers.Clear();
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
            if (useTouch && !touchMode)
            {
                touchMode = true;
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
            if (!touchMode)
            {
                lookDelta = new Vector2(Input.GetAxisRaw("Mouse X"), Input.GetAxisRaw("Mouse Y"));
                biting = Input.GetMouseButton(0);
                bitePressed = Input.GetMouseButtonDown(0);
                tracking = Input.GetMouseButton(1);
                return;
            }

            float scale = HudScale;
            width = Screen.width / scale;
            float margin = (Screen.height - 720 * scale) * .5f;
            for (int i = 0; i < Input.touchCount; i++)
            {
                Touch touch = Input.GetTouch(i);
                if (touch.phase == TouchPhase.Canceled || touch.phase == TouchPhase.Ended)
                {
                    fingers.Remove(touch.fingerId);
                    continue;
                }
                Vector2 point = new Vector2(touch.position.x, Screen.height - touch.position.y - margin) / scale;
                bool began = touch.phase == TouchPhase.Began;
                if (began) fingers[touch.fingerId] = BeginGesture(point);
                if (!fingers.TryGetValue(touch.fingerId, out Gesture gesture)) continue;
                switch (gesture)
                {
                    case Gesture.Move:
                        stick = Vector2.ClampMagnitude((point - TouchArea(gesture).center) / 76f, 1);
                        stick.y *= -1;
                        break;
                    case Gesture.Look: lookDelta += touch.deltaPosition * (.086f / scale); break;
                    case Gesture.Eat: biting = true; bitePressed |= began; break;
                    case Gesture.Track: tracking = true; break;
                    case Gesture.Up: lift++; break;
                    case Gesture.Down: lift--; break;
                    case Gesture.Menu: Save(); Open(Page.Paused); return;
                    case Gesture.Book: Open(Page.Journal); return;
                }
            }
        }

        void TouchButton(Gesture gesture, string title, bool active)
        {
            Rect rect = TouchArea(gesture);
            Box(rect.x, rect.y, rect.width, rect.height, active ? mint : ink, rect.height * .5f);
            Text(rect.x, rect.center.y - 16, rect.width, title, 23, active ? ink : foam, true, true);
        }

        void DrawTouchControls()
        {
            Rect pad = TouchArea(Gesture.Move);
            Box(pad.x, pad.y, pad.width, pad.height, deep, 96);
            Vector2 knob = pad.center + new Vector2(stick.x, -stick.y) * 57;
            Box(knob.x - 37, knob.y - 37, 74, 74, mint, 37);
            TouchButton(Gesture.Eat, "BITE", biting);
            TouchButton(Gesture.Track, "FIND", tracking);
            TouchButton(Gesture.Up, "RISE", lift > 0);
            TouchButton(Gesture.Down, "DIVE", lift < 0);
            TouchButton(Gesture.Menu, "PAUSE", false);
        }
    }
}
