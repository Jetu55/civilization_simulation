using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;

public class HeightMapConverter
{
    private Texture2D heightMap;
    private int width;
    private int height;

    public HeightMapConverter(Texture2D heightMap, int width, int height)
    {
        if (heightMap == null) throw new ArgumentNullException(nameof(heightMap));

        this.heightMap = heightMap;
        this.width = width+1; //amilyen széles +1 vertice van
        this.height = height+1;
    }

    public float[] GetHeightArray()
    {
        float[] heightMapArray = new float[height*width];

        for (int x = 0; x < height; x++)
        {
            for (int z = 0; z < width; z++)
            {
                float u = x / (float)(height - 1);
                float v = z / (float)(width - 1);

                heightMapArray[Index(x, z)] = (heightMap.GetPixelBilinear(u, v).grayscale)*100;
            }
        }

        return heightMapArray;
    }

    private int Index(int width, int height) => width + height * this.width;
}
