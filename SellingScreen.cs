using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using  Microsoft.Xna.Framework.Media;

namespace SalesManGame;

public class SellingScreen: GameScreen
{
    private const float IMPATIENTTIMELIMIT = 5f;
    private float rotationAngle = 0f;
    double playerReadyStartTime = 0f;
    private float failureTimer = 0f;
    private const float FAILURE_DISPLAY_TIME = 3f;
    private Vector2 pivotClockArrow;
    private Vector2 spriteOriginClock;
    private Vector2 spritePositionClock;
    Texture2D clock;
    Texture2D clockArrow;
    Texture2D failure;
    public int points;
    float timeSincePlayerReady = 0f;
    public int doubt;
    public int pointTarget;
    private const int ROUNDS = 4;
    private int round = 1;
    Animation animation;
    private float sellingEndTime = 0f;
    private const int MAXCARDSSELECTED = 4;
    private SpriteFont fontShow;
    private SoundEffect cardSwitching;
    private ContentManager content;
    private GraphicsDevice graphicsDevice;
    private int ncardsSelected = 0;
    int CurrentDay;
    private InputState inputState;
    private bool keyDown =  false;
    Rectangle start = new Rectangle(50, 50,100,20);
    Vector2 clockPosition =new Vector2((300*4)-45, 350);
    string house;
    Texture2D houseType;
    Texture2D texture;
    Texture2D Doubt;
    private int _cardCurrent = 0;
    List<Card> hand  = new List<Card>(); 
    List<Card> graveyard = new List<Card>(); 
    List<Card> deck = new List<Card>(); 
    MainChar mc;
    Customer customer;
    private Song backgroundSong;
    private bool PlayerReady = false;
    private LevelSelectScreen levelSelection;
    private GameState state =  GameState.Playing;
    public bool DidTheyFail = false;
    PersistentScreen persistentScreen;
    int level; 
    private enum GameState
    {
        Won,
        Lost,
        Playing
    }
    public SellingScreen(Game game, GraphicsDevice gD, int level, PersistentScreen ps, LevelSelectScreen levelseletion, int day)
    {
        CurrentDay = day;
        graphicsDevice = gD;
        content = new ContentManager(game.Services);
        persistentScreen = ps;
        levelSelection = levelseletion;
        content.RootDirectory = "Content";
        this.level = level;
    }
    public override void HandleInput(GameTime gameTime, InputState input)
    {
        inputState = input;
        base.HandleInput(gameTime, input);
    }
    public override void Activate()
    {
        PlayerReady = false;
        mc = new();
        animation = new();
        points = 0;
        pointTarget = 100;
        customer = Customer.TodayCustomer(CurrentDay);
        house =  customer.HouseType(CurrentDay);//customer.HouseType(CurrentDay);
        doubt = customer.LoadInDoubt();
        mc.Deck = new List<Card>
        {
            new Age(),
            new Banter(),
            new Benefits(),
            new BYOB(),
            new Charm(),
            new Convencing(),
            new Dialogue(),
            new Explaination(),
            new Exposition(),
            new FreeRange(),
            new GlutenFree(),
            new GoodOffer(),
            new HasChara(),
            new Health(),
            new Leo(),
            new Mechanic(),
            new Natty(),
            new PureBreeds(),
            new Purg(),
            new SimpleCard(),
            new SoftBall(),
            new Sponser(),
            new TeaCup(),
            new VetChecks()
        };
        deck = new List<Card>(mc.Deck);
        graveyard = new List<Card>();
        animation.Reset(this);
        DrawDeck();
        this.LoadContent();
    }
    protected void LoadContent()
    {
        texture = new Texture2D(graphicsDevice, 1, 1);
        texture.SetData(new[]{Color.White});
        //spriteBatch = new SpriteBatch(GraphicsDevice);
        mc.LoadContent(content);
        animation.LoadContent(content);
        customer.LoadContent(content);
        foreach(Card card in mc.Deck) 
        {
            card.LoadContent(content);
        }
        houseType = content.Load<Texture2D>(house); //this is causing errors
        clock = content.Load<Texture2D>("Timer");
        clockArrow = content.Load<Texture2D>("TimeArrow");
        Doubt =  content.Load<Texture2D>("Doubt");
        fontShow = content.Load<SpriteFont>("Roboto-BlackItalic");
        cardSwitching = content.Load<SoundEffect>("HeavySwing");
        backgroundSong = content.Load<Song>("John Bartmann - Gameshow Brazz");
        failure = content.Load<Texture2D>("Failure");
        MediaPlayer.IsRepeating = true;
        MediaPlayer.Volume = 0.05f;
        MediaPlayer.Play(backgroundSong);
        if(customer.PersonalityType == Personality.Impatient)
        {
            spriteOriginClock.X = clockArrow.Width/2;
            spriteOriginClock.Y = clockArrow.Height;
            spritePositionClock.X = clockArrow.Width/2;
            spritePositionClock.Y = clockArrow.Height / 2;
            pivotClockArrow.X = clockPosition.X + clock.Width/2;
            pivotClockArrow.Y = clockPosition.Y + clock.Height/2;
        }
    }
    public override void Unload()
    {
        content.Unload();
        base.Unload();
    }
    public override void Update(GameTime gameTime, bool otherScreenHasFocus, bool coveredByOtherScreen)
    {
        //rotationAngle = ((float)gameTime.ElapsedGameTime.TotalSeconds)*20;
        if(inputState is null) return;
        if(_cardCurrent >= hand.Count) _cardCurrent = 0;
        var keyboardState = inputState.CurrentKeyboardStates[0];
        persistentScreen.ScreenState = ScreenState.Active;
        /*if(keyboardState.IsKeyDown(Keys.Left)|| keyboardState.IsKeyDown(Keys.Right)
        ||keyboardState.IsKeyDown(Keys.A)|| keyboardState.IsKeyDown(Keys.D)) keyDown = true;
        if(keyDown)
        {
            if(keyboardState.IsKeyUp(Keys.Left) ||keyboardState.IsKeyUp(Keys.A)) {_cardCurrent--; keyDown=false;}
            if(keyboardState.IsKeyUp(Keys.Right) ||keyboardState.IsKeyUp(Keys.D)){ _cardCurrent++; keyDown=false;}
        }*/
        if(round > ROUNDS)
        {

            if(state == GameState.Playing)
            {
                sellingEndTime = gameTime.ElapsedGameTime.Seconds;
                if(points >= pointTarget) state = GameState.Won;
                else 
                {
                    state = GameState.Lost;
                    DidTheyFail = true;
                }
            } 
            if(DidTheyFail)
            {
                failureTimer += (float)gameTime.ElapsedGameTime.TotalSeconds;

                if(failureTimer >= FAILURE_DISPLAY_TIME)
                {
                    persistentScreen.levels = 0;
                    levelSelection.ScreenState = ScreenState.TransitionOn;
                    ScreenManager.RemoveScreen(this);
                }
            }
            else
            {
                //if((gameTime.ElapsedGameTime.Seconds-sellingEndTime) > 3f)
                {
                    persistentScreen.money += 20;
                    persistentScreen.levels = Math.Max(persistentScreen.levels, level+1); 
                    levelSelection.ScreenState = ScreenState.TransitionOn;
                    ScreenManager.RemoveScreen(this);
                }
            }
        }
        PlayerIndex player;
        bool right = inputState.IsNewKeyPress(Keys.D, null, out player) || inputState.IsNewKeyPress(Keys.Right, null, out player);
        bool left = inputState.IsNewKeyPress(Keys.A, null, out player)|| inputState.IsNewKeyPress(Keys.Left, null, out player);
        bool up = inputState.IsNewKeyPress(Keys.W, null, out player) || inputState.IsNewKeyPress(Keys.Up, null, out player) ;
        bool down = inputState.IsNewKeyPress(Keys.S, null, out player) || inputState.IsNewKeyPress(Keys.Down, null, out player);
        if(PlayerReady == false) timeSincePlayerReady = (float)gameTime.ElapsedGameTime.TotalSeconds;
        if (customer.PersonalityType == Personality.Impatient)
        {
            if (!PlayerReady && (up || left || right))
            {
                PlayerReady = true;
                playerReadyStartTime = gameTime.TotalGameTime.TotalSeconds;
            }

            if (PlayerReady)
            {
                timeSincePlayerReady = (float)(
                    gameTime.TotalGameTime.TotalSeconds - playerReadyStartTime
                );

                float progress = MathHelper.Clamp(
                    timeSincePlayerReady / IMPATIENTTIMELIMIT,
                    0f,
                    1f
                );

                rotationAngle = progress * MathHelper.TwoPi;
            }
        }
        if (up && (hand[_cardCurrent].Status == CardPos.NotSelected) &&(ncardsSelected < MAXCARDSSELECTED)){
            ncardsSelected++;
            hand[_cardCurrent].Status = CardPos.Selected;   
        }
        if(down && (hand[_cardCurrent].Status == CardPos.Selected))
        {
            ncardsSelected--;
            hand[_cardCurrent].Status = CardPos.NotSelected;
        }
        if(left)
        {
            _cardCurrent--;
            SoundEffectInstance instance = cardSwitching.CreateInstance();
            instance.Volume = 0.1f;
            instance.Play();
        }
        if(right)
        {
            _cardCurrent++;
            SoundEffectInstance instance = cardSwitching.CreateInstance();
            instance.Volume = 0.1f;
            instance.Play();
            
        }
        if(_cardCurrent>=hand.Count)
        {
            _cardCurrent = 0;
        }
        if(_cardCurrent<0) _cardCurrent = hand.Count-1;
        for(int i = 0; i<hand.Count; i++)
        {
            if(i  ==  _cardCurrent) 
            {
                hand[i].Scale=2f;
                hand[i].Hovered = true;
            }
            else
            {
                hand[i].Scale=1f;
                hand[i].Hovered = false;
            }
        }
        bool enter = inputState.IsNewKeyPress(Keys.Enter, null, out player);
        
        if(ncardsSelected == MAXCARDSSELECTED && enter)
        {
            animation.RoundReset(this); //move this when cards are drawn
            List<Card> cardsPicked = new();
            int inital =  hand.Count-1;
            for(int i = inital ; i>=0; i--)
            {
                if(hand[i].Status == CardPos.Selected)
                {
                    cardsPicked.Add(hand[i]);
                    hand[i].Status = CardPos.NotSelected;
                    Card card = hand[i];
                    graveyard.Add(card);
                    hand.RemoveAt(i);
                }
            }
            round++;
            Summary result = new();
            foreach (Card card in cardsPicked)
            {
                card.Play(this.ScreenManager, result);
            }
            doubt += result.netDoubt;
            points += (int)(result.netPoints * result.netPointMultiplyer) - doubt;
            animation.RoundEnd(result, this);
            DrawDeck();
            ncardsSelected = 0;
            PlayerReady =false;
            rotationAngle = 0f;
            timeSincePlayerReady = 0f;
        }
        else if(customer.PersonalityType == Personality.Impatient && timeSincePlayerReady >= IMPATIENTTIMELIMIT)
        {
            animation.RoundReset(this);
            round++;
            Summary result = new();
            doubt += result.netDoubt;
            points += (int)(result.netPoints * result.netPointMultiplyer) - doubt;
            animation.RoundEnd(result, this);
            PlayerReady = false;
            rotationAngle = 0f;
            timeSincePlayerReady = 0f;
        }
        //base.Update(gameTime, otherScreenHasFocus, coveredByOtherScreen);
    }
    private void DrawDeck()
    { 
        int spaces =  100;
        int posX = 100*5;
        int posY = 800;
        var random = new MathHelper.Random();
        while(hand.Count < 5)
        {
            if(deck.Count == 0)
            {
                deck = new List<Card>(graveyard);
                graveyard = new List<Card>();
            }
            int cardIndex = random.Next(deck.Count);   
            Card newCard = deck[cardIndex];       
            hand.Add(newCard);
            deck.RemoveAt(cardIndex); 
        } 
        for(int i = 0; i<hand.Count; i++)
        {
            hand[i].Position = new Vector2(posX + spaces * i, posY);
        }
    }
    public override void Draw(GameTime gameTime, SpriteBatch spriteBatch)
    {
        if(texture == null )return;
        //if(spriteBatch ==null) return;
        spriteBatch.Begin();
        //spriteBatch.Draw(texture,start,new Rectangle(0,0,1,1),Color.DarkOrange);
        if(house == "Apartment")
        {
            spriteBatch.Draw(houseType, new Vector2(-600,-5), new Rectangle(0,0,410*2,218), Color.White,0f,new Vector2(), 5f, SpriteEffects.None, 0);
        }
        else
        {
           spriteBatch.Draw(houseType, new Vector2(-450,-5), new Rectangle(0,0,410,218), Color.White,0f,new Vector2(), 5f, SpriteEffects.None, 0);
        }
        spriteBatch.Draw(Doubt, new Vector2((300*4)+10,280), new Rectangle(0,0,64,64), Color.White,0f,new Vector2(), scale:1f, SpriteEffects.None, 0);
        spriteBatch.DrawString(fontShow, doubt.ToString(), new Vector2((300*4)+25, 300), Color.Black,0f,new Vector2(), scale:2f, SpriteEffects.None, 0);
        customer.Draw(gameTime, spriteBatch);
        animation.Draw(gameTime, spriteBatch);
        for(int i=0 ;i<hand.Count; i++) 
        {
            hand[i].Draw(gameTime, spriteBatch);
        }
        switch(state)
        {
            case GameState.Lost:
                spriteBatch.DrawString(fontShow, "Lost", new Vector2(200,100), Color.Beige, 0f, new Vector2(), 2f, SpriteEffects.None, 0f);
                break;
            case GameState.Won:
                spriteBatch.DrawString(fontShow, "Won", new Vector2(200,100), Color.Beige, 0f, new Vector2(), 2f, SpriteEffects.None, 0f);
                break;
            case GameState.Playing:
                spriteBatch.DrawString(fontShow, "Round " + round.ToString(), new Vector2(200,100), Color.Beige, 0f, new Vector2(), 2f, SpriteEffects.None, 0f);
                break;    
        }
        if(customer.PersonalityType == Personality.Impatient)
        {
            spriteBatch.Draw(clock, clockPosition, new Rectangle(0,0,64,64), Color.White,0f,new Vector2(), 1f, SpriteEffects.None, 1);
            //add the arrow
            //Matrix Ra = Matrix.CreateRotationZ(rotationAngle-(float)(Math.PI/2.0f)); 
            Vector2 pos = pivotClockArrow;
            spriteBatch.Draw(clockArrow, pos, new Rectangle(0,0, 32, 64), Color.White, rotationAngle,
            spriteOriginClock, 0.5f, SpriteEffects.None, 0f);
            //arrow
        }
        mc.Draw(gameTime, spriteBatch);
        if(DidTheyFail) spriteBatch.Draw(failure, new Vector2(-980,0), new Rectangle(0,0,654,176), Color.White,0f,new Vector2(), 6f, SpriteEffects.None, 1);
        //spriteBatch.Draw(texture, new Rectangle(0,0,50,50), Color.Red);
        spriteBatch.End();
    }

}