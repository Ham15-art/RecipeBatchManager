using System;
using System.Collections.Generic;
using System.Text;

namespace RecipeBatchManager.Core.Recipes;
/// <summary>
/// The physical range a machine parameter allows, e.g. 20–95 °C.
/// </summary>
public class ParameterLimits
{
    public decimal Min { get; }
    public decimal Max { get; }

    public ParameterLimits(decimal min, decimal max)
    {
        if (min >= max)
        {
            throw new ArgumentException($"Min ({min}) must be less than Max ({max}).");
        }

        Min = min;
        Max = max;
    }

    public bool Contains(decimal value) => value >= Min && value <= Max;
}