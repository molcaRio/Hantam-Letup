using UnityEngine;

namespace FightingGame.View
{
    /// <summary>
    /// Real-time subdivided cloth-wave mesh for the Indonesian Merah Putih flag
    /// pinned at its left hoist edge (x = 0) with dynamic wind gusts and sunset fold shading.
    /// </summary>
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public class WavingFlagRenderer : MonoBehaviour
    {
        public float Width = 1.15f;
        public float Height = 0.76f;
        public int SegmentsX = 24;
        public int SegmentsY = 12;

        public float WaveSpeed = 5.4f;
        public float WaveFrequency = 7.5f;
        public float WaveAmplitudeY = 0.085f;
        public float RippleAmplitude = 0.032f;
        public float GravityDroop = 0.16f;

        private Mesh _mesh;
        private Vector3[] _verts;
        private Color[] _colors;
        private Vector2[] _uvs;
        private int _cols;
        private int _rows;

        public void Initialize(Texture2D flagTexture, float width, float height)
        {
            Width = width;
            Height = height;

            BuildMesh();

            var mr = GetComponent<MeshRenderer>();
            Shader shader = Shader.Find("Sprites/Default");
            if (shader == null) shader = Shader.Find("Unlit/Transparent");
            var mat = new Material(shader);
            mat.mainTexture = flagTexture;
            mr.sharedMaterial = mat;
            mr.sortingOrder = 5;
        }

        private void BuildMesh()
        {
            _cols = Mathf.Max(4, SegmentsX) + 1;
            _rows = Mathf.Max(2, SegmentsY) + 1;
            int vertCount = _cols * _rows;

            _verts = new Vector3[vertCount];
            _colors = new Color[vertCount];
            _uvs = new Vector2[vertCount];

            for (int iy = 0; iy < _rows; iy++)
            {
                float v = (float)iy / (_rows - 1);
                for (int ix = 0; ix < _cols; ix++)
                {
                    float u = (float)ix / (_cols - 1);
                    int idx = iy * _cols + ix;
                    _verts[idx] = new Vector3(u * Width, (v - 1f) * Height, 0f);
                    _uvs[idx] = new Vector2(u, v);
                    _colors[idx] = Color.white;
                }
            }

            int[] tris = new int[SegmentsX * SegmentsY * 6];
            int t = 0;
            for (int iy = 0; iy < SegmentsY; iy++)
            {
                for (int ix = 0; ix < SegmentsX; ix++)
                {
                    int bl = iy * _cols + ix;
                    int br = bl + 1;
                    int tl = bl + _cols;
                    int tr = tl + 1;

                    tris[t++] = bl;
                    tris[t++] = tl;
                    tris[t++] = tr;

                    tris[t++] = bl;
                    tris[t++] = tr;
                    tris[t++] = br;
                }
            }

            _mesh = new Mesh { name = "WavingFlagMesh" };
            _mesh.MarkDynamic();
            _mesh.vertices = _verts;
            _mesh.uv = _uvs;
            _mesh.colors = _colors;
            _mesh.triangles = tris;
            _mesh.RecalculateNormals();

            GetComponent<MeshFilter>().sharedMesh = _mesh;
        }

        private void Update()
        {
            if (_mesh == null) return;

            float time = Time.unscaledTime;
            // Natural gust modulation so the breeze rises and swells organically
            float gust = 0.80f + 0.35f * Mathf.Sin(time * 1.45f) + 0.15f * Mathf.Sin(time * 2.9f + 0.7f);

            for (int iy = 0; iy < _rows; iy++)
            {
                float v = (float)iy / (_rows - 1); // 0 = bottom, 1 = top
                for (int ix = 0; ix < _cols; ix++)
                {
                    float u = (float)ix / (_cols - 1); // 0 = pinned at flagpole, 1 = free fly edge
                    int idx = iy * _cols + ix;

                    // Weight pinned strictly to 0 at flagpole (u = 0)
                    float pinMask = Mathf.Pow(u, 1.15f);

                    float primaryPhase = u * WaveFrequency - time * WaveSpeed;
                    float secondaryPhase = u * (WaveFrequency * 1.85f) - v * 3.8f - time * (WaveSpeed * 1.62f);

                    float waveY = (Mathf.Sin(primaryPhase) * WaveAmplitudeY +
                                   Mathf.Sin(secondaryPhase) * RippleAmplitude) * pinMask * gust;

                    // Diagonal cloth billow + slight gravity droop at free edge (more droop when wind softens)
                    float droop = -GravityDroop * u * u * (1.25f - 0.35f * gust);
                    // Subtle horizontal foreshortening when cloth waves strongly
                    float shrinkX = -0.055f * pinMask * (0.5f + 0.5f * Mathf.Cos(primaryPhase * 1.5f));
                    // Slight flutter tilt at top/bottom corners
                    float flutterX = Mathf.Sin(secondaryPhase + 0.8f) * 0.022f * pinMask;

                    float px = u * Width + shrinkX + flutterX;
                    float py = (v - 1f) * Height + waveY + droop;

                    _verts[idx] = new Vector3(px, py, 0f);

                    // Real-time cloth fold lighting: warm sunset highlight on crests, dusk shadow in troughs
                    float slope = Mathf.Cos(primaryPhase) * 0.65f + Mathf.Cos(secondaryPhase) * 0.35f;
                    float shade = Mathf.Clamp(0.92f + slope * 0.22f * pinMask * gust, 0.64f, 1.12f);
                    // Subtle hoist shadow right next to the pole
                    float poleAO = Mathf.Lerp(0.86f, 1.0f, Mathf.Clamp01(u * 5f));
                    float lit = shade * poleAO;

                    // Slight warm sunset tint on bright crests
                    _colors[idx] = new Color(
                        Mathf.Clamp01(lit * 1.03f),
                        Mathf.Clamp01(lit * 0.99f),
                        Mathf.Clamp01(lit * 0.95f),
                        1f);
                }
            }

            _mesh.vertices = _verts;
            _mesh.colors = _colors;
            _mesh.RecalculateBounds();
        }
    }
}
