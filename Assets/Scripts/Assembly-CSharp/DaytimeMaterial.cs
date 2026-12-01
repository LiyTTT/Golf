using System;
using System.Collections.Generic;
using UnityEngine;

public class DaytimeMaterial : MonoBehaviour
{
	[Serializable]
	public enum DayTime
	{
		None = 0,
		Day = 1,
		Night = 2,
		SunSet = 3,
		Grey = 4
	}

	[SerializeField]
	private Material bgEarthMat;

	[SerializeField]
	private Material bgfloorMat;

	[SerializeField]
	private Material hillsMat;

	[SerializeField]
	private Material seaMat;

	[SerializeField]
	private Material montainsMat;

	[SerializeField]
	private Material skyMat;

	[SerializeField]
	private Material cloudsMat;

	[SerializeField]
	private Material fairMat;

	[SerializeField]
	private Material obstacleWaterMat;

	[SerializeField]
	private Material obstacleSandMat;

	[SerializeField]
	private Material obstacleGreenMat;

	[SerializeField]
	private Material poundSparkleMat;

	[SerializeField]
	private Material sandSparkleMat;

	[SerializeField]
	private Material universeBorderMat;

	[SerializeField]
	private Material rocksMat;

	[SerializeField]
	private Color dayEarthColor;

	[SerializeField]
	private Color dayFloorColor;

	[SerializeField]
	private Texture dayHills;

	[SerializeField]
	private Texture daySea;

	[SerializeField]
	private Texture daySkyRepeat;

	[SerializeField]
	private Texture dayFair;

	[SerializeField]
	private Texture dayObstacleWater;

	[SerializeField]
	private Texture dayObstacleSand;

	[SerializeField]
	private Texture dayObstacleGreen;

	[SerializeField]
	private Color dayPoundSparkleColor;

	[SerializeField]
	private Color daySandSparkleColor;

	[SerializeField]
	private Texture dayUniverseBorder;

	[SerializeField]
	private Texture dayRocks;

	[SerializeField]
	private Color nightEarthColor;

	[SerializeField]
	private Color nightFloorColor;

	[SerializeField]
	private Texture nightHills;

	[SerializeField]
	private Texture nightSea;

	[SerializeField]
	private Texture nightSkyRepeat;

	[SerializeField]
	private Texture nightFair;

	[SerializeField]
	private Texture nightObstacleWater;

	[SerializeField]
	private Texture nightObstacleSand;

	[SerializeField]
	private Texture nightObstacleGreen;

	[SerializeField]
	private Color nightPoundSparkleColor;

	[SerializeField]
	private Color nightSandSparkleColor;

	[SerializeField]
	private Texture nightUniverseBorder;

	[SerializeField]
	private Texture nightRocks;

	[SerializeField]
	private Color sunsetEarthColor;

	[SerializeField]
	private Color sunsetFloorColor;

	[SerializeField]
	private Texture sunsetHills;

	[SerializeField]
	private Texture sunsetSea;

	[SerializeField]
	private Texture sunsetSkyRepeat;

	[SerializeField]
	private Texture sunsetFair;

	[SerializeField]
	private Texture sunsetObstacleWater;

	[SerializeField]
	private Texture sunsetObstacleSand;

	[SerializeField]
	private Texture sunsetObstacleGreen;

	[SerializeField]
	private Color sunsetPoundSparkleColor;

	[SerializeField]
	private Color sunsetSandSparkleColor;

	[SerializeField]
	private Texture sunsetUniverseBorder;

	[SerializeField]
	private Texture sunsetRocks;

	[SerializeField]
	private Color greyEarthColor;

	[SerializeField]
	private Color greyFloorColor;

	[SerializeField]
	private Texture greyHills;

	[SerializeField]
	private Texture greySea;

	[SerializeField]
	private Texture greySkyRepeat;

	[SerializeField]
	private Texture greyFair;

	[SerializeField]
	private Texture greyObstacleWater;

	[SerializeField]
	private Texture greyObstacleSand;

	[SerializeField]
	private Texture greyObstacleGreen;

	[SerializeField]
	private Color greyPoundSparkleColor;

	[SerializeField]
	private Color greySandSparkleColor;

	[SerializeField]
	private Texture greyUniverseBorder;

	[SerializeField]
	private Texture greyRocks;

	[SerializeField]
	private Material greyScaleMat;

	[SerializeField]
	private Material spriteDefault;

	[SerializeField]
	private Sprite[] snowDecorationSprites = Array.Empty<Sprite>();

	private DayTime lastDayTime;
	private Dictionary<Material, Material> runtimeMaterials;
	private List<SpriteRenderer> decorations;
	private List<SpriteRenderer> snowDecorations;

	public void ChangeDaytime(DayTime dayTime, PlanetManager planet)
	{
		if (dayTime == lastDayTime)
		{
			return;
		}
		if (runtimeMaterials == null)
		{
			BindPlanetMaterials(planet);
		}
		if (lastDayTime == DayTime.Grey && dayTime != DayTime.Grey)
		{
			SpriteRenderer[] componentsInChildren = planet.GetComponentsInChildren<SpriteRenderer>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].material = spriteDefault;
			}
		}
		Color color = dayFloorColor;
		Color color2 = dayEarthColor;
		switch (dayTime)
		{
		case DayTime.Day:
			bgEarthMat.color = dayEarthColor;
			bgfloorMat.color = dayFloorColor;
			hillsMat.mainTexture = dayHills;
			seaMat.mainTexture = daySea;
			montainsMat.mainTexture = daySkyRepeat;
			skyMat.mainTexture = daySkyRepeat;
			cloudsMat.mainTexture = daySkyRepeat;
			fairMat.mainTexture = dayFair;
			obstacleWaterMat.mainTexture = dayObstacleWater;
			obstacleSandMat.mainTexture = dayObstacleSand;
			obstacleGreenMat.mainTexture = dayObstacleGreen;
			poundSparkleMat.color = dayPoundSparkleColor;
			sandSparkleMat.color = daySandSparkleColor;
			universeBorderMat.mainTexture = dayUniverseBorder;
			color = dayFloorColor;
			color2 = dayEarthColor;
			break;
		case DayTime.Night:
			bgEarthMat.color = nightEarthColor;
			bgfloorMat.color = nightFloorColor;
			hillsMat.mainTexture = nightHills;
			seaMat.mainTexture = nightSea;
			montainsMat.mainTexture = nightSkyRepeat;
			skyMat.mainTexture = nightSkyRepeat;
			cloudsMat.mainTexture = nightSkyRepeat;
			fairMat.mainTexture = nightFair;
			obstacleWaterMat.mainTexture = nightObstacleWater;
			obstacleSandMat.mainTexture = nightObstacleSand;
			obstacleGreenMat.mainTexture = nightObstacleGreen;
			poundSparkleMat.color = nightPoundSparkleColor;
			sandSparkleMat.color = nightSandSparkleColor;
			universeBorderMat.mainTexture = nightUniverseBorder;
			color = nightFloorColor;
			color2 = nightEarthColor;
			break;
		case DayTime.SunSet:
			bgEarthMat.color = sunsetEarthColor;
			bgfloorMat.color = sunsetFloorColor;
			hillsMat.mainTexture = sunsetHills;
			seaMat.mainTexture = sunsetSea;
			montainsMat.mainTexture = sunsetSkyRepeat;
			skyMat.mainTexture = sunsetSkyRepeat;
			cloudsMat.mainTexture = sunsetSkyRepeat;
			fairMat.mainTexture = sunsetFair;
			obstacleWaterMat.mainTexture = sunsetObstacleWater;
			obstacleSandMat.mainTexture = sunsetObstacleSand;
			obstacleGreenMat.mainTexture = sunsetObstacleGreen;
			poundSparkleMat.color = sunsetPoundSparkleColor;
			sandSparkleMat.color = sunsetSandSparkleColor;
			universeBorderMat.mainTexture = sunsetUniverseBorder;
			color = sunsetFloorColor;
			color2 = sunsetEarthColor;
			break;
		case DayTime.Grey:
		{
			bgEarthMat.color = greyEarthColor;
			bgfloorMat.color = greyFloorColor;
			hillsMat.mainTexture = greyHills;
			seaMat.mainTexture = greySea;
			montainsMat.mainTexture = greySkyRepeat;
			skyMat.mainTexture = greySkyRepeat;
			cloudsMat.mainTexture = greySkyRepeat;
			fairMat.mainTexture = greyFair;
			obstacleWaterMat.mainTexture = greyObstacleWater;
			obstacleSandMat.mainTexture = greyObstacleSand;
			obstacleGreenMat.mainTexture = greyObstacleGreen;
			poundSparkleMat.color = greyPoundSparkleColor;
			sandSparkleMat.color = greySandSparkleColor;
			universeBorderMat.mainTexture = greyUniverseBorder;
			rocksMat.mainTexture = greyRocks;
			color = greyFloorColor;
			color2 = greyEarthColor;
			SpriteRenderer[] componentsInChildren3 = planet.GetComponentsInChildren<SpriteRenderer>();
			for (int j = 0; j < componentsInChildren3.Length; j++)
			{
				componentsInChildren3[j].material = greyScaleMat;
			}
			break;
		}
		}
		for (int k = 0; k < decorations.Count; k++)
		{
			SpriteRenderer decoration = decorations[k];
			if (decoration == null)
			{
				continue;
			}
			switch (decoration.transform.parent.name)
			{
			case "InnerGrass":
			case "TopGrass1":
			case "TopGrass2":
				decoration.color = color;
				break;
			case "OuterGrass1":
			case "OuterGrass2":
				decoration.color = color2;
				break;
			}
		}
		Color snowColor = dayTime == DayTime.Night || dayTime == DayTime.SunSet ? color : Color.white;
		foreach (SpriteRenderer decoration in snowDecorations)
		{
			if (decoration != null)
			{
				decoration.color = new Color(snowColor.r, snowColor.g, snowColor.b, decoration.color.a);
			}
		}
		lastDayTime = dayTime;
	}

	private void BindPlanetMaterials(PlanetManager planet)
	{
		runtimeMaterials = new Dictionary<Material, Material>();
		bgEarthMat = CloneMaterial(bgEarthMat);
		bgfloorMat = CloneMaterial(bgfloorMat);
		hillsMat = CloneMaterial(hillsMat);
		seaMat = CloneMaterial(seaMat);
		montainsMat = CloneMaterial(montainsMat);
		skyMat = CloneMaterial(skyMat);
		cloudsMat = CloneMaterial(cloudsMat);
		fairMat = CloneMaterial(fairMat);
		obstacleWaterMat = CloneMaterial(obstacleWaterMat);
		obstacleSandMat = CloneMaterial(obstacleSandMat);
		obstacleGreenMat = CloneMaterial(obstacleGreenMat);
		poundSparkleMat = CloneMaterial(poundSparkleMat);
		sandSparkleMat = CloneMaterial(sandSparkleMat);
		universeBorderMat = CloneMaterial(universeBorderMat);
		rocksMat = CloneMaterial(rocksMat);

		var decorationParent = planet.decorationParent;
		decorations = new List<SpriteRenderer>();
		snowDecorations = new List<SpriteRenderer>();
		var materials = new List<Material>();
		foreach (Renderer renderer in planet.GetComponentsInChildren<Renderer>(true))
		{
			if (renderer is SpriteRenderer decoration)
			{
				if (decoration.sprite != null && Array.IndexOf(snowDecorationSprites, decoration.sprite) >= 0)
				{
					snowDecorations.Add(decoration);
				}
				else if (decoration.transform.IsChildOf(decorationParent))
				{
					decorations.Add(decoration);
				}
			}

			renderer.GetSharedMaterials(materials);
			bool changed = false;
			for (int i = 0; i < materials.Count; i++)
			{
				if (materials[i] != null && runtimeMaterials.TryGetValue(materials[i], out Material runtimeMaterial))
				{
					materials[i] = runtimeMaterial;
					changed = true;
				}
			}
			if (changed)
			{
				renderer.sharedMaterials = materials.ToArray();
			}
		}
	}

	private Material CloneMaterial(Material source)
	{
		if (!runtimeMaterials.TryGetValue(source, out Material runtimeMaterial))
		{
			runtimeMaterial = new Material(source);
			runtimeMaterials.Add(source, runtimeMaterial);
		}
		return runtimeMaterial;
	}

	private void OnDestroy()
	{
		if (runtimeMaterials == null)
		{
			return;
		}
		foreach (Material runtimeMaterial in runtimeMaterials.Values)
		{
			Destroy(runtimeMaterial);
		}
	}
}
