
using System;
using System.Drawing;

public class Shape
{
    // Add the color member variable
    private string _color;

    // Create a constructor that accepts the color and sets it
    public Shape(string color)
    {
        _color = color;
    }

    // Add getter and setter for color
    public string GetColor()
    {
        return _color;
    }

    public void SetColor(string color)
    {
        _color = color;
    }

    // Create a virtual method for GetArea()
    public virtual double GetArea()
    {
        return -1;
    }
}