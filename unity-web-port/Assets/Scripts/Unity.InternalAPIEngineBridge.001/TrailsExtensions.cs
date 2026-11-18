using System.Collections.Generic;
using UnityEngine;

public static class TrailsExtensions
{
	public static List<Vector4> GetPositions(this in ParticleSystem.Trails trails)
	{
		return trails.positions;
	}

	public static List<int> GetFrontPositions(this in ParticleSystem.Trails trails)
	{
		return trails.frontPositions;
	}

	public static List<int> GetBackPositions(this in ParticleSystem.Trails trails)
	{
		return trails.backPositions;
	}

	public static List<int> GetPositionCounts(this in ParticleSystem.Trails trails)
	{
		return trails.positionCounts;
	}

	public static List<float> GetTextureOffsets(this in ParticleSystem.Trails trails)
	{
		return trails.textureOffsets;
	}

	public static int GetMaxTrailCount(this in ParticleSystem.Trails trails)
	{
		return trails.maxTrailCount;
	}

	public static int GetMaxPositionsPerTrailCount(this in ParticleSystem.Trails trails)
	{
		return trails.maxPositionsPerTrailCount;
	}

	public static void SetMaxTrailCount(this ref ParticleSystem.Trails trails, int value)
	{
		trails.maxTrailCount = value;
	}

	public static void SetMaxPositionsPerTrailCount(this ref ParticleSystem.Trails trails, int value)
	{
		trails.maxPositionsPerTrailCount = value;
	}

	public static void Allocate(this ref ParticleSystem.Trails trails)
	{
		trails.Allocate();
	}
}
