using Microsoft.Xna.Framework;

namespace Final_Project;

public class Cell
{
	private CellType type;
	private int dispersion;
	private int density;
	private string name;
	private Color color;

	public Cell(CellType type, int dispersion, int density, string name, Color color)
	{
		this.type = type;
		this.dispersion = dispersion;
		this.density = density;
		this.name = name;
		this.color = color;
	}

	public CellType GetCellType()
	{
		return type;
	}

	public int GetDispersion()
	{
		return dispersion;
	}

	public int GetDensity()
	{
		return density;
	}

	public string GetName()
	{
		return name;
	}

	public Color GetColor()
	{
		return color;
	}
}