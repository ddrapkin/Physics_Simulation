using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Final_Project;

public enum CellType : byte
{
	Empty = 0,
	Water = 1,
	Lava = 2,
	Oil = 3,
	Sand = 4,
	Stone = 5,
	CrystalMeth = 6,
	Smoke = 7,
	Fire = 8,
	Barrier = 9,
	Glass = 10,
	Snow = 11,
	Coal = 12,
	ConcreteP = 13,
	Concrete = 14,
	Acid = 15,
	ToxicGas = 16,
	Gunpowder = 17,
	Virus = 18,
	Soap = 19,
	Lithium = 20,
	Rubidium = 21,
	Uranium = 22,
	Aluminium = 23,
	Mercury = 24,
	AlumAmalgam = 25,
	Methylamine = 26,
	MethylamineAq = 27,
	Phenylacetone = 28,
	PNm = 29,
	HydrogenGas = 30,
	Nitroglycerin = 31,
	Dynamite = 32
}

public class Game1 : Game
{
	const int SCREEN_WIDTH = 1920;
	const int SCREEN_HEIGHT = 1200;

	const int GRID_WIDTH = 200;
	const int GRID_HEIGHT = 200;

	const int CELL_SIZE = (SCREEN_HEIGHT - 200) / GRID_HEIGHT;

	const int TARGET_FPS = 60;

	CellType[,] cells = new CellType[GRID_WIDTH, GRID_HEIGHT];
	bool[,] updateMatrix = new bool[GRID_WIDTH, GRID_HEIGHT];

	BoundedStack<CellType[,]> undoStack = new BoundedStack<CellType[,]>(300);
	BoundedStack<CellType[,]> redoStack = new BoundedStack<CellType[,]>(300);

	Cell[] cellTypes;

	int brushSize = 2;
	int brushType = 0;
	CellType cellSelection = CellType.Empty;

	int frameCount;
	int gameFrames;
	float gameSpeed = 1;

	bool isPaused;
	int gameState = 0;

	private Dictionary<(CellType, CellType), Reaction> reactionTable = new Dictionary<(CellType, CellType), Reaction>();

	Texture2D pixel;
	Texture2D mainMenu;

	MouseState mouse;
	MouseState prevMouse;

	KeyboardState kb;
	KeyboardState prevKb;

	SpriteFont smallFont;
	SpriteFont medFont;
	SpriteFont largeFont;
	SpriteFont americanFont;

	static Random rng = Random.Shared;

	static StreamWriter outFile;
	static StreamReader inFile;

	private GraphicsDeviceManager _graphics;
	private SpriteBatch _spriteBatch;

	public Game1()
	{
		_graphics = new GraphicsDeviceManager(this);
		Content.RootDirectory = "Content";
		IsMouseVisible = true;
	}

	protected override void Initialize()
	{
		_graphics.PreferredBackBufferWidth = SCREEN_WIDTH;
		_graphics.PreferredBackBufferHeight = SCREEN_HEIGHT;

		IsFixedTimeStep = true;
		TargetElapsedTime = TimeSpan.FromSeconds(1.0 / TARGET_FPS);
		_graphics.SynchronizeWithVerticalRetrace = false;

		_graphics.ApplyChanges();
		base.Initialize();
	}

	protected override void LoadContent()
	{
		_spriteBatch = new SpriteBatch(GraphicsDevice);

		pixel = Content.Load<Texture2D>("Images/Sprites/pixel");
		mainMenu = Content.Load<Texture2D>("Images/Sprites/main_menu");

		smallFont = Content.Load<SpriteFont>("Fonts/SmallFont");
		medFont = Content.Load<SpriteFont>("Fonts/MedFont");
		largeFont = Content.Load<SpriteFont>("Fonts/LargeFont");
		americanFont = Content.Load<SpriteFont>("Fonts/AmericanFont");

		for (int i = 0; i < GRID_WIDTH; i++)
		{
			for (int j = 0; j < GRID_HEIGHT; j++)
			{
				cells[i, j] = CellType.Empty;
			}
		}

		cellTypes = [
		new Cell(CellType.Empty, 0, 0, "empty", Color.White),
		new Cell(CellType.Water, 256, 256, "water", Color.CornflowerBlue),
		new Cell(CellType.Lava, 128, 512, "lava",Color.OrangeRed),
		new Cell(CellType.Oil, 256, 128, "oil",Color.DimGray),
		new Cell(CellType.Sand, 0, 1024,"sand", Color.SandyBrown),
		new Cell(CellType.Stone, 0, 4096,"stone", Color.DarkGray),
		new Cell(CellType.CrystalMeth, 0, 1024, "crystal meth",Color.PowderBlue),
		new Cell(CellType.Smoke, 1, 0,"smoke", Color.LightGray),
		new Cell(CellType.Fire, 1, 0, "fire",Color.Red),
		new Cell(CellType.Barrier, -1, 1000000,"barrier", Color.Black),
		new Cell(CellType.Glass, 0, 1024,"glass", Color.LightBlue),
		new Cell(CellType.Snow, 0, 512,"snow", Color.LightCyan),
		new Cell(CellType.Coal, 0, 2048,"coal", Color.Gray),
		new Cell(CellType.ConcreteP, 0, 2048, "concrete P",Color.SlateGray),
		new Cell(CellType.Concrete, 0, 4096,"concrete", Color.DarkSlateGray),
		new Cell(CellType.Acid, 256, 256,"acid", Color.Green),
		new Cell(CellType.ToxicGas, 1, 0, "toxic gas",Color.Lime),
		new Cell(CellType.Gunpowder, 0, 1024,"gunpowder", Color.LightSlateGray),
		new Cell(CellType.Virus, 0, 512,"virus", Color.HotPink),
		new Cell(CellType.Soap, 256, 64, "soap",Color.LightGoldenrodYellow),
		new Cell(CellType.Lithium, 0, 4096, "lithium",Color.Silver),
		new Cell(CellType.Rubidium, 0, 8192,"rubidium", Color.Purple),
		new Cell(CellType.Uranium, 0, 16384,"uranium", Color.SeaGreen),
		new Cell(CellType.Aluminium, 0, 4096,"aluminium", Color.LightGray),
		new Cell(CellType.Mercury, 256, 1024,"mercury", Color.Gray),
		new Cell(CellType.AlumAmalgam, 0, 8192,"alum. amalgam", Color.DimGray),
		new Cell(CellType.Methylamine, 1, 0, "methylamine",Color.Lavender),
		new Cell(CellType.MethylamineAq, 256, 300,"methylamine aq", Color.Lavender),
		new Cell(CellType.Phenylacetone, 256, 512,"phenylacetone", Color.Gold),
		new Cell(CellType.PNm, 128, 200, "pNm",Color.PaleGoldenrod),
		new Cell(CellType.HydrogenGas, 1, 0,"hydrogen gas", Color.Gainsboro),
		new Cell(CellType.Nitroglycerin, 256, 400,"nitroglycerin", Color.Orange),
		new Cell(CellType.Dynamite, 0, 2048, "dynamite",Color.Firebrick),
		];

		AddReactionType(CellType.Water, CellType.Lava, CellType.Smoke, CellType.Stone, 10, false);
		AddReactionType(CellType.Water, CellType.Fire, CellType.Smoke, CellType.Smoke, 10, false);
		AddReactionType(CellType.Lava, CellType.Empty, CellType.Lava, CellType.Fire, 2400, false);
		AddReactionType(CellType.Oil, CellType.Lava, CellType.Fire, CellType.Fire, 800, false);
		AddReactionType(CellType.Oil, CellType.Fire, CellType.Fire, CellType.Fire, 10, false);
		AddReactionType(CellType.Sand, CellType.Lava, CellType.Glass, CellType.Glass, 100, false);
		AddReactionType(CellType.Smoke, CellType.Empty, CellType.Empty, CellType.Empty, 600, false);
		AddReactionType(CellType.Fire, CellType.Empty, CellType.Empty, CellType.Smoke, 300, false);
		AddReactionType(CellType.Fire, CellType.Smoke, CellType.Empty, CellType.Smoke, 300, false);
		AddReactionType(CellType.Fire, CellType.Fire, CellType.Empty, CellType.Smoke, 300, false);
		AddReactionType(CellType.Snow, CellType.Fire, CellType.Water, CellType.Smoke, 10, false);
		AddReactionType(CellType.Snow, CellType.Lava, CellType.Smoke, CellType.Lava, 10, false);
		AddReactionType(CellType.Coal, CellType.Lava, CellType.Fire, CellType.Lava, 10, false);
		AddReactionType(CellType.Coal, CellType.Fire, CellType.Fire, CellType.Fire, 5, false);
		AddReactionType(CellType.ConcreteP, CellType.Water, CellType.Concrete, CellType.Water, 10, false);
		AddReactionType(CellType.Acid, CellType.Empty, CellType.Acid, CellType.ToxicGas, 800, false);
		AddReactionType(CellType.Acid, CellType.Water, CellType.Acid, CellType.Acid, 10, false);
		AddReactionType(CellType.ToxicGas, CellType.Empty, CellType.Empty, CellType.Empty, 300, false);
		AddReactionType(CellType.ToxicGas, CellType.Fire, CellType.Fire, CellType.Fire, 10, false);
		AddReactionType(CellType.Gunpowder, CellType.Fire, CellType.Fire, CellType.Fire, 40, true);
		AddReactionType(CellType.Soap, CellType.Virus, CellType.Soap, CellType.Empty, 10, false);
		AddReactionType(CellType.Lithium, CellType.Lava, CellType.Fire, CellType.Lava, 10, false);
		AddReactionType(CellType.Lithium, CellType.Fire, CellType.Fire, CellType.Fire, 5, false);
		AddReactionType(CellType.Lithium, CellType.Water, CellType.Fire, CellType.Fire, 40, true);
		AddReactionType(CellType.Rubidium, CellType.Water, CellType.Fire, CellType.Fire, 80, true);
		AddReactionType(CellType.Aluminium, CellType.Methylamine, CellType.HydrogenGas, CellType.Methylamine, 100, false);
		AddReactionType(CellType.Aluminium, CellType.MethylamineAq, CellType.HydrogenGas, CellType.Methylamine, 100, false);
		AddReactionType(CellType.Aluminium, CellType.Mercury, CellType.AlumAmalgam, CellType.AlumAmalgam, 50, false);
		AddReactionType(CellType.AlumAmalgam, CellType.Water, CellType.HydrogenGas, CellType.Fire, 10, false);
		AddReactionType(CellType.AlumAmalgam, CellType.Snow, CellType.HydrogenGas, CellType.Fire, 10, false);
		AddReactionType(CellType.AlumAmalgam, CellType.Fire, CellType.Fire, CellType.Fire, 5, false);
		AddReactionType(CellType.Methylamine, CellType.Water, CellType.MethylamineAq, CellType.MethylamineAq, 10, false);
		AddReactionType(CellType.Methylamine, CellType.Snow, CellType.MethylamineAq, CellType.MethylamineAq, 10, false);
		AddReactionType(CellType.MethylamineAq, CellType.Phenylacetone, CellType.PNm, CellType.HydrogenGas, 200, false);
		AddReactionType(CellType.MethylamineAq, CellType.Empty, CellType.MethylamineAq, CellType.HydrogenGas, 1200, false);
		AddReactionType(CellType.Phenylacetone, CellType.Fire, CellType.Fire, CellType.Fire, 10, false);
		AddReactionType(CellType.PNm, CellType.AlumAmalgam, CellType.CrystalMeth, CellType.HydrogenGas, 50, false);
		AddReactionType(CellType.HydrogenGas, CellType.Fire, CellType.Fire, CellType.Fire, 3, true);
		AddReactionType(CellType.Nitroglycerin, CellType.Sand, CellType.Dynamite, CellType.Dynamite, 10, false);
		AddReactionType(CellType.Nitroglycerin, CellType.Fire, CellType.Fire, CellType.Fire, 40, true);
		AddReactionType(CellType.Dynamite, CellType.Fire, CellType.Fire, CellType.Fire, 80, true);
		AddReactionType(CellType.Gunpowder, CellType.Lava, CellType.Fire, CellType.Fire, 10, true);
		AddReactionType(CellType.Dynamite, CellType.Lava, CellType.Fire, CellType.Fire, 20, true);
		AddReactionType(CellType.Nitroglycerin, CellType.Lava, CellType.Fire, CellType.Fire, 10, true);
		AddReactionType(CellType.CrystalMeth, CellType.Fire, CellType.Fire, CellType.Fire, 10, false);
		AddReactionType(CellType.Methylamine, CellType.Fire, CellType.Fire, CellType.Fire, 10, true);
		AddReactionType(CellType.HydrogenGas, CellType.Lava, CellType.Fire, CellType.Fire, 3, true);
		AddReactionType(CellType.ToxicGas, CellType.Lava, CellType.Fire, CellType.Fire, 10, false);
		AddReactionType(CellType.ToxicGas, CellType.Water, CellType.Acid, CellType.Water, 120, false);
		AddReactionType(CellType.Lithium, CellType.Snow, CellType.Fire, CellType.Fire, 60, true);
		AddReactionType(CellType.Rubidium, CellType.Snow, CellType.Fire, CellType.Fire, 90, true);
		AddReactionType(CellType.Rubidium, CellType.Lava, CellType.Lava, CellType.Fire, 40, false);
		AddReactionType(CellType.AlumAmalgam, CellType.Lava, CellType.Fire, CellType.Fire, 10, false);
		AddReactionType(CellType.Phenylacetone, CellType.Lava, CellType.Fire, CellType.Fire, 10, false);
		AddReactionType(CellType.PNm, CellType.Fire, CellType.Fire, CellType.Fire, 20, false);
		AddReactionType(CellType.PNm, CellType.Lava, CellType.Fire, CellType.Lava, 40, false);
	}

	protected override void Update(GameTime gameTime)
	{
		HandleInput();

		switch (gameState)
		{
			case 0:
				if (kb.IsKeyDown(Keys.Space) && !prevKb.IsKeyDown(Keys.Space))
				{
					isPaused = !isPaused;
				}
				if (!isPaused)
				{
					frameCount++;

					if (gameFrames % 60 == 0)
					{
						undoStack.Push((CellType[,])cells.Clone());
					}

					if (gameSpeed >= 1)
					{
						for (int i = 0; i < gameSpeed * 1.5; i++)
						{
							gameFrames++;
							UpdateCells();
						}
					}
					else
					{
						if (frameCount % (1 / gameSpeed) < 1)
						{
							gameFrames++;
							UpdateCells();
						}
					}
				}
				break;
		}


		base.Update(gameTime);
	}

	protected override void Draw(GameTime gameTime)
	{
		GraphicsDevice.Clear(Color.Black);

		_spriteBatch.Begin();

		Rectangle drawRec = new Rectangle(0, 0, SCREEN_WIDTH, SCREEN_HEIGHT);

		switch (gameState)
		{
			case 0:
				DrawCells();
				DrawMatMenu();
				DrawCursor();
				break;

			case 1:
				_spriteBatch.Draw(mainMenu, drawRec, Color.White);
				break;

			case 2:
				_spriteBatch.Draw(mainMenu, drawRec, Color.White);
				_spriteBatch.Draw(pixel, new Rectangle(0, SCREEN_HEIGHT / 4, SCREEN_WIDTH, SCREEN_HEIGHT / 2), Color.Black);
				_spriteBatch.DrawString(americanFont, "Game Saved", new Vector2(SCREEN_WIDTH / 2 - americanFont.MeasureString("Game Saved").X / 2, SCREEN_HEIGHT / 3), Color.White);
				_spriteBatch.DrawString(largeFont, "Press Enter to Continue", new Vector2(SCREEN_WIDTH / 2 - largeFont.MeasureString("Press Enter To Continue").X / 2, SCREEN_HEIGHT - SCREEN_HEIGHT / 2), Color.White);
				break;
		}

		_spriteBatch.End();
		base.Draw(gameTime);
	}

	private void DrawCells()
	{
		Rectangle drawRec;
		for (int i = 0; i < GRID_WIDTH; i++)
		{
			for (int j = 0; j < GRID_HEIGHT; j++)
			{

				drawRec = new Rectangle(SCREEN_WIDTH / 2 - GRID_WIDTH * CELL_SIZE / 2 + i * CELL_SIZE, SCREEN_HEIGHT / 2 - GRID_HEIGHT * CELL_SIZE / 2 + j * CELL_SIZE, CELL_SIZE, CELL_SIZE);
				if (cellTypes[(int)cells[i, j]].GetCellType() != CellType.Fire)
				{
					_spriteBatch.Draw(pixel, drawRec, cellTypes[(int)cells[i, j]].GetColor());
				}
				else if (!isPaused)
				{
					Color[] fireColors = [Color.Red, Color.OrangeRed, Color.Orange, Color.Yellow, Color.LightYellow,];

					_spriteBatch.Draw(pixel, drawRec, fireColors[rng.Next(0, fireColors.Length)]);
				}
				else
				{
					_spriteBatch.Draw(pixel, drawRec, Color.Red);
				}
			}
		}
	}

	private void AddReactionType(CellType reactantA, CellType reactantB, CellType productSelf, CellType productNeighbor, int probability, bool isExplosion)
	{
		reactionTable[(reactantA, reactantB)] = new Reaction(productSelf, productNeighbor, probability, isExplosion);
	}

	private void DrawMatMenu()
	{
		int numRows = 2;
		int totalItems = cellTypes.Length;
		int numColumns = (int)Math.Ceiling((double)totalItems / numRows);

		Vector2 textPosition = new Vector2(SCREEN_WIDTH / 2 - largeFont.MeasureString("Selected: " + cellTypes[(int)cellSelection].GetName()).X / 2, 10);
		_spriteBatch.DrawString(largeFont, "Selected: " + cellTypes[(int)cellSelection].GetName(), textPosition, Color.White);

		textPosition = new Vector2(SCREEN_WIDTH - 100 - smallFont.MeasureString("(" + ScreenToGrid(mouse.Position).X + "," + ScreenToGrid(mouse.Position).Y + ") " + cellTypes[(int)cells[Math.Clamp(ScreenToGrid(mouse.Position).X, 0, GRID_WIDTH - 1), Math.Clamp(ScreenToGrid(mouse.Position).Y, 0, GRID_HEIGHT - 1)]].GetCellType()).X, SCREEN_HEIGHT - 150);
		_spriteBatch.DrawString(smallFont, "(" + ScreenToGrid(mouse.Position).X + "," + ScreenToGrid(mouse.Position).Y + ") " + cellTypes[(int)cells[Math.Clamp(ScreenToGrid(mouse.Position).X, 0, GRID_WIDTH - 1), Math.Clamp(ScreenToGrid(mouse.Position).Y, 0, GRID_HEIGHT - 1)]].GetName(), textPosition, Color.White);

		for (int i = 0; i < numColumns; i++)
		{
			for (int j = 0; j < numRows; j++)
			{
				int index = numRows * i + j;

				if (index < totalItems)
				{
					float posX = 20 + (float)(SCREEN_WIDTH / 2 - GRID_WIDTH * CELL_SIZE / 2) / numRows * j;
					float posY = 20 + (float)(SCREEN_HEIGHT / 2 - GRID_HEIGHT * CELL_SIZE / 2) / numColumns * i * 8;

					textPosition = new Vector2(posX, posY);
					float textHeight = smallFont.MeasureString(cellTypes.ElementAt(index).GetName()).Y;

					Rectangle boxRect = new Rectangle((int)posX - 20, (int)posY - 20 + (int)textHeight / 2 + 10, 10, 10);

					_spriteBatch.Draw(pixel, boxRect, cellTypes.ElementAt(index).GetColor());
					_spriteBatch.DrawString(smallFont, cellTypes.ElementAt(index).GetName(), textPosition, Color.White);
				}
			}
		}

		textPosition = new Vector2(SCREEN_WIDTH - 100 - smallFont.MeasureString("Game Speed: " + Math.Round(gameSpeed, 2)).X, SCREEN_HEIGHT - 180);
		_spriteBatch.DrawString(smallFont, "Game Speed: " + Math.Round(gameSpeed, 2), textPosition, Color.White);

		textPosition = new Vector2(SCREEN_WIDTH - 100 - smallFont.MeasureString(brushType == 0 ? "Draw" : "Fill").X, SCREEN_HEIGHT - 210);
		_spriteBatch.DrawString(smallFont, brushType == 0 ? "Draw" : "Fill", textPosition, Color.White);
	}

	private void DrawCursor()
	{
		int gridStartX = SCREEN_WIDTH / 2 - GRID_WIDTH * CELL_SIZE / 2;
		int gridStartY = SCREEN_HEIGHT / 2 - GRID_HEIGHT * CELL_SIZE / 2;

		int cursorGridX = (mouse.X - gridStartX) / CELL_SIZE;
		int cursorGridY = (mouse.Y - gridStartY) / CELL_SIZE;

		if (brushType == 0)
		{
			for (int i = -brushSize; i < brushSize; i++)
			{
				for (int j = -brushSize; j < brushSize; j++)
				{
					if (Math.Pow(i, 2) + Math.Pow(j, 2) < Math.Pow(brushSize, 2))
					{
						int targetX = cursorGridX + i;
						int targetY = cursorGridY + j;

						if (targetX >= 0 && targetX < GRID_WIDTH && targetY >= 0 && targetY < GRID_HEIGHT)
						{
							int screenX = gridStartX + targetX * CELL_SIZE;
							int screenY = gridStartY + targetY * CELL_SIZE;

							Rectangle cellRect = new Rectangle(screenX - 2, screenY - 2, CELL_SIZE + 4, CELL_SIZE + 4);
							_spriteBatch.Draw(pixel, cellRect, Color.DimGray * 0.1f);
						}
					}
				}
			}
		}
		else if (brushType == 1)
		{
			Rectangle cellRect = new Rectangle(mouse.Position.X - CELL_SIZE, mouse.Position.Y - CELL_SIZE, 2 * CELL_SIZE, 2 * CELL_SIZE);
			_spriteBatch.Draw(pixel, cellRect, Color.DimGray * 0.5f);
		}
	}

	private void HandleInput()
	{
		prevKb = kb;
		kb = Keyboard.GetState();
		prevMouse = mouse;
		mouse = Mouse.GetState();
		int scrollChange = mouse.ScrollWheelValue - prevMouse.ScrollWheelValue;

		int x = Math.Clamp(ScreenToGrid(mouse.Position).X, 0, GRID_WIDTH - 1);
		int y = Math.Clamp(ScreenToGrid(mouse.Position).Y, 0, GRID_HEIGHT - 1);

		switch (gameState)
		{
			case 0:
				if (ScreenToGrid(mouse.Position).X != -1)
				{
					if (brushType == 0)
					{
						if (mouse.LeftButton == ButtonState.Pressed)
						{
							for (int i = -brushSize; i < brushSize; i++)
							{
								for (int j = -brushSize; j < brushSize; j++)
								{
									if (Math.Pow(i, 2) + Math.Pow(j, 2) < Math.Pow(brushSize, 2))
									{
										cells[Math.Clamp(x + i, 0, GRID_WIDTH - 1), Math.Clamp(y + j, 0, GRID_HEIGHT - 1)] = cellSelection;
									}
								}
							}
						}
						if (mouse.RightButton == ButtonState.Pressed)
						{
							for (int i = -brushSize; i < brushSize; i++)
							{
								for (int j = -brushSize; j < brushSize; j++)
								{
									if (Math.Pow(i, 2) + Math.Pow(j, 2) < Math.Pow(brushSize, 2))
									{
										cells[Math.Clamp(x + i, 0, GRID_WIDTH - 1), Math.Clamp(y + j, 0, GRID_HEIGHT - 1)] = CellType.Empty;
									}
								}
							}
						}
					}
					else if (brushType == 1)
					{
						if (mouse.LeftButton == ButtonState.Pressed)
						{
							Fill(x, y, cellSelection, cells[x, y]);
						}
						else if (mouse.RightButton == ButtonState.Pressed)
						{
							Fill(x, y, CellType.Empty, cells[x, y]);
						}
					}
				}
				else if (mouse.LeftButton == ButtonState.Pressed)
				{
					int numRows = 2;
					int totalItems = cellTypes.Length;
					int numColumns = (int)Math.Ceiling((double)totalItems / numRows);

					for (int i = 0; i < numColumns; i++)
					{
						for (int j = 0; j < numRows; j++)
						{
							int index = numRows * i + j;

							if (index < totalItems)
							{
								float posX = 20 + (float)(SCREEN_WIDTH / 2 - GRID_WIDTH * CELL_SIZE / 2) / numRows * j;
								float posY = (float)(SCREEN_HEIGHT / 2 - GRID_HEIGHT * CELL_SIZE / 2) / numColumns * i * 8;

								Vector2 textSize = smallFont.MeasureString(cellTypes.ElementAt(index).GetName()) + new Vector2(40, 40);
								Rectangle buttonRec = new Rectangle((int)posX, (int)posY, (int)textSize.X, (int)textSize.Y);

								if (buttonRec.Contains(mouse.Position))
								{
									cellSelection = cellTypes[index].GetCellType();
								}
							}
						}
					}
				}

				if (scrollChange > 0 && brushSize <= GRID_WIDTH)
				{
					brushSize++;
				}
				else if (scrollChange < 0 && brushSize > 1)
				{
					brushSize--;
				}

				if (kb.IsKeyDown(Keys.Q) && !prevKb.IsKeyDown(Keys.Q))
				{
					if (gameSpeed > 1f / 100)
					{
						gameSpeed *= 2f / 3;
					}
				}
				if (kb.IsKeyDown(Keys.E) && !prevKb.IsKeyDown(Keys.E))
				{
					if (gameSpeed < 2)
					{
						gameSpeed *= 1.5f;
					}
				}

				if (kb.IsKeyDown(Keys.D1))
				{
					brushType = 0;
				}
				if (kb.IsKeyDown(Keys.D2))
				{
					brushType = 1;
				}

				if (frameCount % 2 == 0)
				{
					if (kb.IsKeyDown(Keys.Left) && undoStack.Count() > 0)
					{
						redoStack.Push(cells);
						cells = undoStack.Pop();
					}
					if (kb.IsKeyDown(Keys.Right) && redoStack.Count() > 0)
					{
						undoStack.Push(cells);
						cells = redoStack.Pop();
					}
				}
				break;

			case 1:
				if (kb.IsKeyDown(Keys.D1))
				{
					gameState = 2;
				}
				if (kb.IsKeyDown(Keys.D2))
				{
					gameState = 3;

					//SaveGame();
				}
				if (kb.IsKeyDown(Keys.D3))
				{
					Exit();
				}

				break;

			case 2:
				if (kb.IsKeyDown(Keys.Enter))
				{
					gameState = 1;
				}

				break;
		}

		if (kb.IsKeyDown(Keys.Escape) && !prevKb.IsKeyDown(Keys.Escape))
		{
			if (gameState == 0)
			{
				//gameState = 1;
			}
			else
			{
				gameState = 0;
			}
		}
	}

	private Point ScreenToGrid(Point point)
	{
		if (point.X - CELL_SIZE / 2 < SCREEN_WIDTH / 2 - GRID_WIDTH * CELL_SIZE / 2 || point.X > SCREEN_WIDTH / 2 + GRID_WIDTH * CELL_SIZE / 2 || point.Y - CELL_SIZE / 2 < SCREEN_HEIGHT / 2 - SCREEN_HEIGHT * CELL_SIZE / 2 || point.Y > SCREEN_HEIGHT / 2 + GRID_HEIGHT * CELL_SIZE / 2)
		{
			return new Point(-1, -1);
		}
		else
		{
			return new Point((point.X - CELL_SIZE / 2 - (SCREEN_WIDTH / 2 - GRID_WIDTH * CELL_SIZE / 2)) / CELL_SIZE, (point.Y - CELL_SIZE / 2 - (SCREEN_HEIGHT / 2 - GRID_HEIGHT * CELL_SIZE / 2)) / CELL_SIZE); ;
		}
	}

	private void UpdateCells()
	{
		//Parallel.For(0, GRID_HEIGHT, new ParallelOptions { MaxDegreeOfParallelism = 2 }, py =>
		for (int y = GRID_HEIGHT - 1; y >= 0; y--)
		{
			//int y = GRID_HEIGHT - 1 - py;
			Parallel.For(0, GRID_WIDTH, px => // new ParallelOptions { MaxDegreeOfParallelism = 8 },
			{
				int x = 0;

				if (gameFrames % 2 == 0)
				{
					x = px;
				}
				else
				{
					x = GRID_WIDTH - 1 - px;
				}

				CellType cell = cells[x, y];

				if (cell == CellType.Empty)
				{
					return;
				}

				React(x, y);

				switch (cellTypes[(int)cell].GetCellType())
				{
					case CellType.Acid:
						if (rng.Next(0, 50) == 0)
						{
							for (int i = -1; i <= 1; i++)
							{
								for (int j = -1; j <= 1; j++)
								{
									if (!(i == 0 && j == 0))
									{
										int cellX = Math.Clamp(x + i, 0, GRID_WIDTH - 1);
										int cellY = Math.Clamp(y + j, 0, GRID_HEIGHT - 1);
										if (cells[cellX, cellY] != CellType.Empty && cells[cellX, cellY] != CellType.Barrier && cells[cellX, cellY] != CellType.Acid && cells[cellX, cellY] != CellType.ToxicGas)
										{
											cells[x, y] = CellType.ToxicGas;
											cells[cellX, cellY] = CellType.Empty;
										}
									}
								}
							}
						}
						break;

					case CellType.Virus:
						if (rng.Next(0, 50) == 0)
						{
							for (int i = -1; i <= 1; i++)
							{
								for (int j = -1; j <= 1; j++)
								{
									if (!(i == 0 && j == 0))
									{
										int cellX = Math.Clamp(x + i, 0, GRID_WIDTH - 1);
										int cellY = Math.Clamp(y + j, 0, GRID_HEIGHT - 1);
										if (cells[cellX, cellY] != CellType.Empty && cells[cellX, cellY] != CellType.Barrier && cells[cellX, cellY] != CellType.Virus && cells[cellX, cellY] != CellType.Soap)
										{
											cells[cellX, cellY] = CellType.Virus;
										}
									}
								}
							}
						}
						break;
				}

				if (!updateMatrix[x, y])
				{
					int dir;

					if (gameFrames % 2 == 0)
					{
						dir = 1;
					}
					else
					{
						dir = -1;
					}

					if (cellTypes[(int)cell].GetDispersion() > 0 && cellTypes[(int)cell].GetDensity() > 0)
					{
						if (y < (GRID_HEIGHT - 1) && cellTypes[(int)cells[x, y + 1]].GetDensity() < cellTypes[(int)cell].GetDensity() && (rng.Next(0, cellTypes[(int)cell].GetDensity() / Math.Max(cellTypes[(int)cells[x, y + 1]].GetDensity(), 1)) != 0 || cells[x, y + 1] == CellType.Empty))
						{
							SwapCells(x, y, x, y + 1);
						}
						else if (y < GRID_HEIGHT - 1 && cells[x, y + 1] != CellType.Empty)
						{
							for (int i = 1; i <= cellTypes[(int)cell].GetDispersion() / 100; i++)
							{
								int pX = x + (i * dir);
								int sX = x - (i * dir);

								if (pX >= 0 && pX < GRID_WIDTH && cellTypes[(int)cells[pX, y + 1]].GetDensity() < cellTypes[(int)cell].GetDensity())
								{
									SwapCells(x, y, pX, y + 1);
									break;
								}
								if (sX >= 0 && sX < GRID_WIDTH && cellTypes[(int)cells[sX, y + 1]].GetDensity() < cellTypes[(int)cell].GetDensity())
								{
									SwapCells(x, y, sX, y + 1);
									break;
								}
							}

							int count = 2 * cellTypes[(int)cell].GetDispersion() / 100;

							if (!updateMatrix[x, y])
							{
								if (rng.Next(0, 2) == 0)
								{
									if (cellTypes[(int)cells[Math.Clamp(x + count, 0, GRID_WIDTH - 1), y]].GetDensity() < cellTypes[(int)cell].GetDensity())
									{
										SwapCells(x, y, Math.Clamp(x + count, 0, GRID_WIDTH - 1), y);
									}
									else if (cellTypes[(int)cells[Math.Clamp(x - count, 0, GRID_WIDTH - 1), y]].GetDensity() < cellTypes[(int)cell].GetDensity())
									{
										SwapCells(x, y, Math.Clamp(x - count, 0, GRID_WIDTH - 1), y);
									}
								}
								else
								{
									if (cellTypes[(int)cells[Math.Clamp(x - count, 0, GRID_WIDTH - 1), y]].GetDensity() < cellTypes[(int)cell].GetDensity())
									{
										SwapCells(x, y, Math.Clamp(x - count, 0, GRID_WIDTH - 1), y);
									}
									else if (cellTypes[(int)cells[Math.Clamp(x + count, 0, GRID_WIDTH - 1), y]].GetDensity() < cellTypes[(int)cell].GetDensity())
									{
										SwapCells(x, y, Math.Clamp(x + count, 0, GRID_WIDTH - 1), y);
									}
								}
							}
						}
					}
					else if (cellTypes[(int)cell].GetDispersion() == 0)
					{
						if (y < (GRID_HEIGHT - 1) && cellTypes[(int)cells[x, y + 1]].GetDensity() < cellTypes[(int)cell].GetDensity() && (rng.Next(0, cellTypes[(int)cell].GetDensity() / Math.Max(cellTypes[(int)cells[x, y + 1]].GetDensity(), 1)) != 0 || cells[x, y + 1] == CellType.Empty))
						{
							SwapCells(x, y, x, y + 1);
						}
						else if (y < GRID_HEIGHT - 1 && cells[x, y + 1] != CellType.Empty)
						{
							if (cellTypes[(int)cells[Math.Clamp(x + dir, 0, GRID_WIDTH - 1), Math.Clamp(y + 1, 0, GRID_HEIGHT - 1)]].GetDensity() < cellTypes[(int)cell].GetDensity())
							{
								SwapCells(x, y, Math.Clamp(x + dir, 0, GRID_WIDTH - 1), Math.Clamp(y + 1, 0, GRID_HEIGHT - 1));
							}
						}
					}
					else if (cellTypes[(int)cell].GetDensity() == 0)
					{
						if (y > 0 && (rng.Next(0, 2) != 0) && cellTypes[(int)cells[x, y - 1]].GetDispersion() >= 0)
						{
							SwapCells(x, y, x, y - 1);
						}
						else
						{
							int count = rng.Next(0, 8);

							if (rng.Next(0, 2) == 0)
							{
								if (cellTypes[(int)cells[Math.Clamp(x + count, 0, GRID_WIDTH - 1), y]].GetDensity() == 0)
								{
									SwapCells(x, y, Math.Clamp(x + count, 0, GRID_WIDTH - 1), y);
								}
								else if (cellTypes[(int)cells[Math.Clamp(x - count, 0, GRID_WIDTH - 1), y]].GetDensity() == 0)
								{
									SwapCells(x, y, Math.Clamp(x - count, 0, GRID_WIDTH - 1), y);
								}
							}
							else
							{
								if (cellTypes[(int)cells[Math.Clamp(x - count, 0, GRID_WIDTH - 1), y]].GetDensity() == 0)
								{
									SwapCells(x, y, Math.Clamp(x - count, 0, GRID_WIDTH - 1), y);
								}
								else if (cellTypes[(int)cells[Math.Clamp(x + count, 0, GRID_WIDTH - 1), y]].GetDensity() == 0)
								{
									SwapCells(x, y, Math.Clamp(x + count, 0, GRID_WIDTH - 1), y);
								}
							}
						}
						if (y == 0)
						{
							cells[x, y] = CellType.Empty;
						}
					}
				}
			});
		}

		for (int i = 0; i < GRID_WIDTH; i++)
		{
			for (int j = 0; j < GRID_HEIGHT; j++)
			{
				updateMatrix[i, j] = false;
			}
		}
	}

	private void SwapCells(int firstX, int firstY, int secondX, int secondY)
	{
		CellType firstCell = cells[firstX, firstY];

		updateMatrix[firstX, firstY] = true;
		updateMatrix[secondX, secondY] = true;

		cells[firstX, firstY] = cells[secondX, secondY];
		cells[secondX, secondY] = firstCell;
	}

	private void React(int x, int y)
	{
		CellType cell = cells[x, y];

		if (cell == CellType.Empty)
		{
			return;
		}

		for (int i = -1; i <= 1; i++)
		{
			for (int j = -1; j <= 1; j++)
			{
				if (i == 0 && j == 0)
				{
					continue;
				}

				int nx = Math.Clamp(x + i, 0, GRID_WIDTH - 1);
				int ny = Math.Clamp(y + j, 0, GRID_HEIGHT - 1);
				CellType neighborCell = cells[nx, ny];

				if (reactionTable.TryGetValue((cell, neighborCell), out var reaction))
				{
					if (reaction.IsExplosion())
					{
						Explode(x, y, reaction.GetProbability(), cell, reaction.GetNeighborProduct());
						return;
					}
					else
					{
						if (reaction.GetProbability() < 0 || rng.Next(0, reaction.GetProbability()) == 0)
						{
							cells[x, y] = reaction.GetSelfProduct();
							cells[nx, ny] = reaction.GetNeighborProduct();
							return;
						}
					}
				}
			}
		}
	}

	private void Explode(int x, int y, int radius, CellType reactant, CellType product)
	{
		for (int i = -1; i <= 1; i++)
		{
			for (int j = -1; j <= 1; j++)
			{
				if (!(i == 0 && j == 0))
				{
					int cellX = Math.Clamp(x + i, 0, GRID_WIDTH - 1);
					int cellY = Math.Clamp(y + j, 0, GRID_HEIGHT - 1);
					if (cells[cellX, cellY] == reactant)
					{
						for (int k = -radius; k < radius; k++)
						{
							for (int l = -radius; l < radius; l++)
							{
								if (cells[Math.Clamp(x + k, 0, GRID_WIDTH - 1), Math.Clamp(y + l, 0, GRID_HEIGHT - 1)] != CellType.Barrier && Math.Pow(k, 2) + Math.Pow(l, 2) < Math.Pow(radius, 2))
								{
									cells[Math.Clamp(x + k, 0, GRID_WIDTH - 1), Math.Clamp(y + l, 0, GRID_HEIGHT - 1)] = product;
								}
							}
						}
						break;
					}
				}
			}
		}
	}

	public void Fill(int x, int y, CellType cellType, CellType targetType)
	{
		int left = x;
		int right = x;
		if (x >= GRID_WIDTH || y >= GRID_HEIGHT)
		{
			return;
		}

		if (targetType == cellType || cells[x, y] != targetType)
		{
			return;
		}

		while (left > 0 && cells[left - 1, y] == targetType)
		{
			left--;
		}

		while (right < GRID_WIDTH - 1 && cells[right + 1, y] == targetType)
		{
			right++;
		}

		for (int cx = left; cx <= right; cx++)
		{
			cells[cx, y] = cellType;
		}

		if (y > 0)
		{
			FillRow(left, right, y - 1, cellType, targetType);

		}

		if (y + 1 < GRID_HEIGHT)
		{
			FillRow(left, right, y + 1, cellType, targetType);
		}

	}

	private void FillRow(int left, int right, int rowY, CellType cellType, CellType targetType)
	{
		int x = left;
		while (x <= right)
		{
			if (cells[x, rowY] == targetType)
			{
				Fill(x, rowY, cellType, targetType);
				while (x <= right && cells[x, rowY] == cellType)
				{
					x++;
				}
			}
			else
			{
				x++;
			}
		}
	}
}