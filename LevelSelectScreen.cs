using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace SalesManGame;
public class LevelSelectScreen: GameScreen
{
    Texture2D map;
    public InputState inputState;
    Game game;
    ScreenManager screenManager;
    public List<Days> day;
    private ContentManager content;
    PersistentScreen persistentScreen;
    GraphicsDevice graphics;
    private string SellingTitle;
    private int dayCurrent = 0;
    private SpriteFont fontShow;
    public LevelSelectScreen(Game Parentgame, GraphicsDevice gD, ScreenManager sM, PersistentScreen ps)
    {
        game = Parentgame;
        graphics = gD;
        content = new ContentManager(game.Services);
        content.RootDirectory = "Content";
        persistentScreen = ps;
        screenManager = sM;
    }
    public override void HandleInput(GameTime gameTime, InputState input)
    {
        inputState = input;
        base.HandleInput(gameTime, input);
    }
    public override void Activate()
    {
        day = new List<Days>
        {
            new Days(100, "Plastic Containor"){Restriction = false, Position = new Vector2(40, 150)},
            new Days(200, "Essential Oil"){Today = new Rectangle(8,0,8,8), Position = new Vector2(140, 150)},
            new Days(300, "Weight Loss Tea"){Today = new Rectangle(16,0,8,8), Position = new Vector2(240, 150)},
            new Days(400, "'Miracle' Anti Ageing Cream"){Today = new Rectangle(24,0,8,8), Position = new Vector2(340, 150)},
            new Days(500, "Hair Regrowth"){Today = new Rectangle(0,8,8,8), Position = new Vector2(440, 150)},
            new Days(600, "Belly Wrap"){Today = new Rectangle(8,8,8,8), Position = new Vector2(1040, 150)},
            new Days(700,"Alkaline Water"){Today = new Rectangle(16,8,8,8), Position = new Vector2(1140, 150)},
            new Days(800, "Detox Foot Pads"){Today = new Rectangle(24,8,8,8), Position = new Vector2(1240, 150)},
            new Days(900,"Plug-in Electricity Bill Reducer"){Today = new Rectangle(0,16,8,8), Position = new Vector2(1340, 150)},
            new Days(1000, "'Miracule' Multi-Stain Removal"){Today = new Rectangle(8,16,8,8), Position = new Vector2(1440, 150)},
            new Days(1100, "Celluar Diamond-Dust Exfoliator"){Today = new Rectangle(16,16,8,8), Position = new Vector2(340, 550)},
            new Days(1200, "Red Light Therapy Mask"){Today = new Rectangle(25,16,8,8), Position = new Vector2(440, 550)},
            new Days(1300, "Lymphatic 'Jade' Stone"){Today = new Rectangle(0,24,8,8), Position = new Vector2(540, 550)},
            new Days(1400, "Oud Scent Diffuser"){Today = new Rectangle(8,24,8,8), Position = new Vector2(640, 550)},
            new Days(1500, "Gold-Plated Cable"){Today = new Rectangle(16,24,8,8), Position = new Vector2(740, 550)},
        };
        this.LoadContent();
    }
    public override void Update(GameTime gameTime, bool otherScreenHasFocus, bool coveredByOtherScreen)
    {
        persistentScreen.ScreenState = ScreenState.TransitionOn;
        int levelUnlock = persistentScreen.levels;
        if(this.IsActive == false) return;
        if(inputState is null) return;
        if(dayCurrent >= day.Count) dayCurrent = 0;
        var keyboardState = inputState.CurrentKeyboardStates[0];
        PlayerIndex player;
        bool Space = inputState.IsNewKeyPress(Keys.Space, null, out player);
        bool enter = inputState.IsNewKeyPress(Keys.Enter, null, out player);
        bool right = inputState.IsNewKeyPress(Keys.D, null, out player) || inputState.IsNewKeyPress(Keys.Right, null, out player);
        bool left = inputState.IsNewKeyPress(Keys.A, null, out player)|| inputState.IsNewKeyPress(Keys.Left, null, out player);
        if(right)
        {
            dayCurrent++;
        }
        if(left)
        {
            dayCurrent--;
        }
        if(dayCurrent<0) dayCurrent = Math.Min(day.Count-1, levelUnlock);
        if(dayCurrent > levelUnlock)
        {
            dayCurrent = 0;
        }
        if(dayCurrent>=day.Count)
        {
            dayCurrent = 0;
        }
        for(int i = 0; i<day.Count; i++)
        {
            
            if(i  ==  dayCurrent) 
            {
                day[i].color = Color.White;
                day[i].Hovered = true;
                SellingTitle = day[i].Title;
            }
            else
            {
                day[i].color = Color.DimGray;
                day[i].Hovered = false;
            }
        }
        if(enter)
        {
            enter = false;
            this.ScreenState = ScreenState.TransitionOff;
            SellingScreen levelScreenManager =  new SellingScreen(game, graphics, dayCurrent, persistentScreen, this, dayCurrent);
            var selectedDay = day[dayCurrent];
            levelScreenManager.pointTarget = selectedDay.Score;
            screenManager.AddScreen(levelScreenManager);
        }
       
        //base.Update(gameTime, otherScreenHasFocus, coveredByOtherScreen);

    }
    protected void LoadContent()
    {
        map = content.Load<Texture2D>("GameMap");
        foreach(Days daily in day)
        {
            daily.LoadContent(content);
        }
        fontShow = content.Load<SpriteFont>("Roboto-BlackItalic");
    }
    public override void Draw(GameTime gameTime, SpriteBatch spriteBatch)
    {
        if(IsActive == false) return;
        spriteBatch.Begin();
        spriteBatch.Draw(map, position:new Vector2(0,-165),new Rectangle(0,0, 160, 124), Color.White, 0f, new Vector2(), scale: 10, SpriteEffects.None, 0.1f);
        for(int i =0; i< day.Count; i++)
        {
            day[i].Draw(game,spriteBatch);
        }
        if(SellingTitle!=null)
        {
            spriteBatch.DrawString(spriteFont:fontShow, "Selling "+SellingTitle, new Vector2(550,350), Color.Black, 0f, new Vector2(), 2f, SpriteEffects.None, 0f);
        }
        spriteBatch.End();
    }
}