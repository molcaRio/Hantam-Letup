using System;
using UnityEngine;

namespace FightingGame.View
{
    /// <summary>
    /// Renders a 2D title logo as a thick 2.5D/3D extruded emblem with real-time tilt perspective,
    /// dynamic floating shadow, and interactive spring-damper wiggle/drag/punch physics.
    /// </summary>
    public class Interactive3DLogo : MonoBehaviour
    {
        public int ExtrusionLayers = 9;
        public float ExtrusionDepth = 0.24f;
        public float MaxHoverTiltYaw = 24f;
        public float MaxHoverTiltPitch = 16f;
        public float DragStretchLimit = 0.72f;
        public float SpringStiffness = 140f;
        public float SpringDamping = 10.5f;

        public Action<Vector3> OnLogoBurst;

        public float CurrentYaw => _yaw;
        public float CurrentPitch => _pitch;
        public float CurrentRoll => _roll;
        public bool IsDragging => _dragging;
        public bool IsHovered => _hovered;
        public int LayerCount => _layers != null ? _layers.Length : 0;

        private Camera _cam;
        private Transform _pivot;
        private Transform[] _layers;
        private SpriteRenderer[] _layerRenderers;
        private Transform _shadow;
        private SpriteRenderer _shadowSr;

        private float _worldWidth;
        private float _worldHeight;
        private Vector3 _baseLocalPos;

        // Spring-damper state for 3D angles (yaw, pitch, roll), position drag offset, and squash/stretch scale
        private float _yaw, _yawVel;
        private float _pitch, _pitchVel;
        private float _roll, _rollVel;
        private Vector2 _dragOffset, _dragVel;
        private float _scalePop, _scalePopVel;

        private bool _hovered;
        private bool _dragging;
        private Vector2 _lastMouseWorld;
        private float _lastShakeBurstTime;

        public void Initialize(Texture2D logoTex, float worldWidth, float worldHeight, Camera cam)
        {
            _cam = cam != null ? cam : Camera.main;
            _worldWidth = worldWidth;
            _worldHeight = worldHeight;
            _baseLocalPos = transform.localPosition;

            Sprite logoSprite = Sprite.Create(
                logoTex,
                new Rect(0, 0, logoTex.width, logoTex.height),
                new Vector2(0.5f, 0.5f),
                logoTex.width / worldWidth);

            var pivotGo = new GameObject("Logo3DPivot");
            pivotGo.transform.SetParent(transform, false);
            _pivot = pivotGo.transform;

            // Floating drop shadow behind the entire 3D block
            var shadowGo = new GameObject("Logo3DShadow");
            shadowGo.transform.SetParent(_pivot, false);
            _shadow = shadowGo.transform;
            _shadowSr = shadowGo.AddComponent<SpriteRenderer>();
            _shadowSr.sprite = logoSprite;
            _shadowSr.color = new Color(0.05f, 0.02f, 0.04f, 0.52f);
            _shadowSr.sortingOrder = 10;

            int totalLayers = Mathf.Max(2, ExtrusionLayers + 1);
            _layers = new Transform[totalLayers];
            _layerRenderers = new SpriteRenderer[totalLayers];

            // Layer 0 = glossy front face, Layers 1..N = thick 3D crimson-molten extruded bevel slices
            for (int i = 0; i < totalLayers; i++)
            {
                var layerGo = new GameObject(i == 0 ? "LogoFrontFace" : $"LogoExtrude_{i}");
                layerGo.transform.SetParent(_pivot, false);
                var sr = layerGo.AddComponent<SpriteRenderer>();
                sr.sprite = logoSprite;
                sr.sortingOrder = 22 - i;

                if (i == 0)
                {
                    sr.color = Color.white;
                }
                else
                {
                    float t = (float)i / (totalLayers - 1);
                    // Molten bronze-crimson bevel fading deeper toward back edge for strong 3D volume!
                    Color extrudeCol = Color.Lerp(
                        new Color(0.66f, 0.24f, 0.07f, 1f),
                        new Color(0.16f, 0.04f, 0.04f, 1f),
                        t);
                    sr.color = extrudeCol;
                }

                _layers[i] = layerGo.transform;
                _layerRenderers[i] = sr;
            }
        }

        public void TriggerPunchImpulse(float strength = 1f)
        {
            float dir = (UnityEngine.Random.value > 0.5f) ? 1f : -1f;
            _yawVel += dir * 320f * strength;
            _pitchVel += UnityEngine.Random.Range(-220f, 220f) * strength;
            _rollVel += -dir * 160f * strength;
            _scalePopVel += 3.2f * strength;
            _dragVel += new Vector2(dir * 1.4f, 1.1f) * strength;
            OnLogoBurst?.Invoke(transform.position);
        }

        public void TriggerMenuBump(int direction)
        {
            _pitchVel += direction * 95f;
            _rollVel += direction * 42f;
            _scalePopVel += 0.9f;
        }

        private void Update()
        {
            if (_pivot == null || _layers == null) return;
            if (_cam == null) _cam = Camera.main;

            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.04f);
            float t = Time.unscaledTime;

            // Heroic idle 3D float & sway so the 3D depth extrusion is always alive
            float targetYaw = Mathf.Sin(t * 1.35f) * 9.5f;
            float targetPitch = Mathf.Cos(t * 1.05f) * 5.5f;
            float targetRoll = Mathf.Sin(t * 0.9f) * 1.8f;
            Vector2 targetDrag = Vector2.zero;
            float targetScalePop = 0f;

            // Mouse interaction (hover tilt, swipe whip, click punch, drag wiggle!)
            if (_cam != null)
            {
                Vector3 mouseWorld3 = _cam.ScreenToWorldPoint(Input.mousePosition);
                Vector2 mouseWorld = new Vector2(mouseWorld3.x, mouseWorld3.y);
                Vector2 center = new Vector2(transform.position.x, transform.position.y);
                Vector2 rel = mouseWorld - center;

                bool inside = Mathf.Abs(rel.x) <= _worldWidth * 0.54f && Mathf.Abs(rel.y) <= _worldHeight * 0.56f;
                _hovered = inside;

                if (Input.GetMouseButtonDown(0) && inside)
                {
                    _dragging = true;
                    _lastMouseWorld = mouseWorld;
                    TriggerPunchImpulse(0.95f);
                }

                if (Input.GetMouseButtonUp(0))
                {
                    if (_dragging)
                    {
                        _dragging = false;
                        // Release snap recoil!
                        _scalePopVel += 2.2f;
                    }
                }

                Vector2 mouseDelta = (mouseWorld - _lastMouseWorld);
                _lastMouseWorld = mouseWorld;

                if (_dragging)
                {
                    Vector2 desiredDrag = mouseWorld - new Vector2(_baseLocalPos.x, _baseLocalPos.y);
                    targetDrag = Vector2.ClampMagnitude(desiredDrag, DragStretchLimit);
                    targetYaw = Mathf.Clamp(-rel.x * 11f - mouseDelta.x * 140f, -38f, 38f);
                    targetPitch = Mathf.Clamp(rel.y * 12f + mouseDelta.y * 140f, -26f, 26f);
                    targetRoll = Mathf.Clamp(-targetDrag.x * 22f - mouseDelta.x * 90f, -20f, 20f);
                    targetScalePop = 0.08f;

                    // Emit extra sparks when shaking briskly!
                    if (mouseDelta.magnitude > 0.14f && t - _lastShakeBurstTime > 0.14f)
                    {
                        _lastShakeBurstTime = t;
                        OnLogoBurst?.Invoke(transform.position);
                    }
                }
                else if (inside)
                {
                    float normX = Mathf.Clamp(rel.x / (_worldWidth * 0.5f), -1f, 1f);
                    float normY = Mathf.Clamp(rel.y / (_worldHeight * 0.5f), -1f, 1f);
                    targetYaw = -normX * MaxHoverTiltYaw;
                    targetPitch = normY * MaxHoverTiltPitch;
                    targetRoll = -normX * 4.5f;
                    targetScalePop = 0.045f;

                    // Swipe whip velocity when moving cursor swiftly across the logo!
                    if (mouseDelta.magnitude > 0.02f)
                    {
                        _yawVel -= mouseDelta.x * 165f;
                        _pitchVel += mouseDelta.y * 155f;
                        _rollVel -= mouseDelta.x * 75f;
                    }
                }
            }

            // Integrate spring-damper physics for juicy elastic 3D wiggle
            StepSpring(ref _yaw, ref _yawVel, targetYaw, SpringStiffness, SpringDamping, dt);
            StepSpring(ref _pitch, ref _pitchVel, targetPitch, SpringStiffness, SpringDamping, dt);
            StepSpring(ref _roll, ref _rollVel, targetRoll, SpringStiffness * 0.9f, SpringDamping * 0.85f, dt);
            StepSpring(ref _dragOffset.x, ref _dragVel.x, targetDrag.x, SpringStiffness * 1.15f, SpringDamping, dt);
            StepSpring(ref _dragOffset.y, ref _dragVel.y, targetDrag.y, SpringStiffness * 1.15f, SpringDamping, dt);
            StepSpring(ref _scalePop, ref _scalePopVel, targetScalePop, SpringStiffness * 1.3f, SpringDamping * 0.95f, dt);

            // Clamp extreme angles so logo stays readable and never flips inside-out
            _yaw = Mathf.Clamp(_yaw, -44f, 44f);
            _pitch = Mathf.Clamp(_pitch, -32f, 32f);
            _roll = Mathf.Clamp(_roll, -26f, 26f);

            float floatY = Mathf.Sin(t * 2.1f) * 0.055f;
            transform.localPosition = _baseLocalPos + new Vector3(_dragOffset.x, _dragOffset.y + floatY, 0f);

            // Squash & stretch pop when punched or released
            float sx = 1f + _scalePop + Mathf.Abs(_dragOffset.x) * 0.06f;
            float sy = 1f + _scalePop * 0.85f + Mathf.Abs(_dragOffset.y) * 0.06f;
            _pivot.localScale = new Vector3(sx, sy, 1f);
            _pivot.localRotation = Quaternion.Euler(_pitch, _yaw, _roll);

            // Compute fake-perspective 3D extrusion vector from current yaw/pitch
            float radYaw = _yaw * Mathf.Deg2Rad;
            float radPitch = _pitch * Mathf.Deg2Rad;
            float extrudeDirX = Mathf.Sin(radYaw) * ExtrusionDepth * 1.55f;
            float extrudeDirY = -Mathf.Sin(radPitch) * ExtrusionDepth * 1.35f - ExtrusionDepth * 0.24f;

            int count = _layers.Length;
            for (int i = 0; i < count; i++)
            {
                float frac = (float)i / Mathf.Max(1, count - 1);
                // Layer 0 stays at front (0,0,0); deeper layers offset backward along tilt vector creating unmistakable 3D thickness!
                _layers[i].localPosition = new Vector3(
                    extrudeDirX * frac,
                    extrudeDirY * frac,
                    frac * 0.16f);

                // Slight taper gives crisp beveled 3D perspective
                float layerScale = 1f - frac * 0.012f;
                _layers[i].localScale = new Vector3(layerScale, layerScale, 1f);
            }

            // Dynamic front-face specular sheen reacts to tilt angle
            float sheen = 1.0f + Mathf.Clamp((-_yaw * 0.005f + _pitch * 0.006f), -0.06f, 0.14f) + (_hovered ? 0.05f : 0f);
            _layerRenderers[0].color = new Color(
                Mathf.Clamp(sheen, 0.92f, 1.18f),
                Mathf.Clamp(sheen * 0.98f, 0.90f, 1.15f),
                Mathf.Clamp(sheen * 0.95f, 0.88f, 1.12f),
                1f);

            // Dynamic floating drop shadow shifts opposite tilt & widens when lifted
            float lift = 1.04f + Mathf.Max(0f, _scalePop) * 0.4f;
            _shadow.localPosition = new Vector3(
                extrudeDirX * 1.65f + 0.08f,
                extrudeDirY * 1.65f - 0.14f,
                0.22f);
            _shadow.localScale = new Vector3(lift, lift, 1f);
            _shadowSr.color = new Color(0.05f, 0.02f, 0.04f, _dragging ? 0.38f : 0.50f);
        }

        private static void StepSpring(ref float value, ref float velocity, float target, float stiffness, float damping, float dt)
        {
            float force = (target - value) * stiffness;
            velocity += force * dt;
            velocity *= Mathf.Exp(-damping * dt);
            value += velocity * dt;
        }
    }
}
