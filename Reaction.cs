namespace Final_Project;

public class Reaction
{
	private CellType selfProduct;
	private CellType neighborProduct;
	private int probability;
	private bool isExplosion;

	public Reaction(CellType selfProduct, CellType neighborProduct, int probability, bool isExplosion)
	{
		this.selfProduct = selfProduct;
		this.neighborProduct = neighborProduct;
		this.probability = probability;
		this.isExplosion = isExplosion;
	}

	public CellType GetSelfProduct()
	{
		return selfProduct;
	}

	public CellType GetNeighborProduct()
	{
		return neighborProduct;
	}

	public int GetProbability()
	{
		return probability;
	}

	public bool IsExplosion()
	{
		return isExplosion;
	}
}