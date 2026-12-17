using Unity.Mathematics;
using UnityEngine;

public class CloudTextureBuilder : MonoBehaviour
{
    [SerializeField]
    Renderer _textureRenderer;
    [SerializeField]
    Vector2Int _size;
    [SerializeField]
    float _noiseScale;
    public void GenerateTexture()
    {
        float[,] map = GenerateNoiseMap(_size.x, _size.y, _noiseScale);
        DrawNoiseMap(map);
    }
    public  void DrawNoiseMap(float[,] noiseMap)
    {
        int width = noiseMap.GetLength(0);  
        int height = noiseMap.GetLength(1);

        Texture2D texture = new Texture2D(width, height, TextureFormat.ARGB32, false);
        Color[] colorMap = new Color[width * height];
        for (int x = 0; x < width; x++)
            for (int y = 0; y < height; y++)
            {
                colorMap[ y * width + x] = Color.Lerp(Color.black, Color.white, noiseMap[x, y]);
            }

        texture.SetPixels(colorMap);
        texture.Apply();

        _textureRenderer.sharedMaterial.mainTexture = texture;
        _textureRenderer.transform.localScale = new Vector3(width, 1, height);
    }

    public static float[,] GenerateNoiseMap(int width, int height, float scale)
    {
        float[,] noiseMap = new float[width, height];
        if (scale <= 0)
            scale = .0001f;

        Vector2 centre = new Vector2(width, height) / 2;
        float seed = UnityEngine.Random.value * 1000f;

        for (int x = 0; x < width; x++)
            for (int y = 0; y < height; y++)
            {
                Vector2 d = new Vector2((width - centre.x) / centre.x, (height - centre.y) / centre.y);
                float falloff = 1f - d.magnitude;
                float n = Mathf.PerlinNoise(x * .15f + seed, y * .15f + seed) * .5f + 
                    Mathf.PerlinNoise(y * .2f + 50f + seed, x * .2f + seed) * .5f;
                noiseMap[x, y] = falloff + (n - .5f) * .8f > .2f ? n: 0f ;
                //noiseMap[x, y] = falloff + n;
            }

        return noiseMap;
    }
}
