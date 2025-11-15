// See https://aka.ms/new-console-template for more information
using System;

namespace LabCat
{
    public enum Gender
    {
        Male,
        Female
    }
}

public class Cat
{
    public string Name { get; }
    public LabCat.Gender Gender { get; }

    private double _energy;

    public static readonly double MaxEnergy = 20;
    public static readonly double MinEnergy = 0;
    public static readonly double SleepEnergyGain = 10;
    public static readonly double JumpEnergyDrain = 0.5;

    public double Energy
    {
        get => _energy;
        private set
        {
            if (value < MinEnergy)
                throw new Exception("Not enough energy to jump");
            _energy = value > MaxEnergy ? MaxEnergy : value;
        }
    }

    public Cat(string name, LabCat.Gender gender)
    {
        Name = name;
        Gender = gender;
        Energy = MaxEnergy;
    }

    public void Jump()
    {
        Energy -= JumpEnergyDrain;
    }

    public void Sleep()
    {
        Energy += SleepEnergyGain;
    }
}