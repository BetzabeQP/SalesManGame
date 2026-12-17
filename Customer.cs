using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
namespace SalesManGame;
public class Customer
{
    public static List<List<Customer>> CustomerByDay = new List<List<Customer>>
    {
        new List<Customer>{new Customer(Personality.Naive, "SubUrb0")},
        new List<Customer>{new Customer(Personality.Spriritual, "SubUrb1"), new Customer(Personality.Naive, "SubUrb3")},
        new List<Customer>{new Customer(Personality.Spriritual, "SubUrb4"), new Customer(Personality.Naive, "SubUrb7"), new Customer(Personality.Naive, "SubUrb8")},
        new List<Customer>{new Customer(Personality.Skeptic, "SubUrb6"),new Customer(Personality.Spriritual, "SubUrb2"), new Customer(Personality.Naive, "SubUrb7"), new Customer(Personality.Naive, "SubUrb8")},
        new List<Customer>{new Customer(Personality.Skeptic, "SubUrb1"),new Customer(Personality.Spriritual, "SubUrb5"), new Customer(Personality.Naive, "SubUrb0"), new Customer(Personality.Skeptic, "SubUrb8")},
        new List<Customer>{new Customer(Personality.Skeptic, "City1"),new Customer(Personality.Spriritual, "City2"), new Customer(Personality.Stingy, "City10"), new Customer(Personality.Skeptic, "City8")},
        new List<Customer>{new Customer(Personality.Impatient, "City4"),new Customer(Personality.Spriritual, "City3"), new Customer(Personality.Skeptic, "City9"), new Customer(Personality.Skeptic, "City6")},
        new List<Customer>{new Customer(Personality.Impatient, "City4"),new Customer(Personality.Impatient, "City1"), new Customer(Personality.Naive, "City5"), new Customer(Personality.Skeptic, "City4")},
        new List<Customer>{new Customer(Personality.Impatient, "City2"),new Customer(Personality.Skeptic, "City3"), new Customer(Personality.Naive, "City9"), new Customer(Personality.Skeptic, "City1")},
        new List<Customer>{new Customer(Personality.Impatient, "City5"),new Customer(Personality.Impatient, "City6"), new Customer(Personality.Naive, "City7"), new Customer(Personality.Impatient, "City1")},
        new List<Customer>{new Customer(Personality.Impatient, "H1"),new Customer(Personality.Impatient, "H5"), new Customer(Personality.Stingy, "H4"), new Customer(Personality.Impatient, "H3")},
        new List<Customer>{new Customer(Personality.Impatient, "H2"),new Customer(Personality.Impatient, "H5"), new Customer(Personality.Stingy, "Hi8"), new Customer(Personality.Impatient, "Hi9")},
        new List<Customer>{new Customer(Personality.Impatient, "H2"),new Customer(Personality.Naive, "Hi6"), new Customer(Personality.Stingy, "H3"), new Customer(Personality.Spriritual, "Hi7")},
        new List<Customer>{new Customer(Personality.Naive, "H4"),new Customer(Personality.Naive, "H5"), new Customer(Personality.Stingy, "H3"), new Customer(Personality.Spriritual, "H2")},
        new List<Customer>{new Customer(Personality.Impatient, "Hi9")}
    };
    public Personality PersonalityType;
    private Texture2D texture;
    string Picture;
    private Texture2D personalityHover;
    private short frame = 0;
    private const short MAXFRAMES = 2;
    private double changeFrame;
    private Vector2 position = new Vector2(300*4,345);
    public Customer(Personality mood, string file)
    {
        Picture = file;
        PersonalityType = mood;
    }
    public static Customer TodayCustomer(int day)
    {
        var pool = CustomerByDay[day];
        return pool[Random.Shared.Next(pool.Count)];
    }
    public string HouseType(int day)
    {
        if(day >=0 && day<5) return "UrbanHouse";
        else if( day>=5 && day <10) return "Apartment";
        else return "Hill";
    }
    public void LoadContent(ContentManager content)
    {
        texture = content.Load<Texture2D>(Picture);
        switch(PersonalityType)
        {
            case Personality.Naive:
                personalityHover = content.Load<Texture2D>("Naive");
                break;
            case Personality.Stingy:
                personalityHover = content.Load<Texture2D>("Stingy");
                break;
            case Personality.Impatient:
                personalityHover = content.Load<Texture2D>("Impatient");
                break;
            case Personality.Skeptic:
                personalityHover = content.Load<Texture2D>("Skeptical");
                break;
            case Personality.Spriritual:
                personalityHover = content.Load<Texture2D>("Spiritual");
                break;
        }
    }
    public int LoadInDoubt()
    {
        switch(PersonalityType)
        {
            case Personality.Impatient:
                return 50;
            case Personality.Naive:
                return 15;
            case Personality.Skeptic:
                return  60;
            case Personality.Spriritual:
                return 30;
            case Personality.Stingy:
                return 75;
        }
        return 50;
    }
    public void Draw(GameTime gameTime, SpriteBatch spriteBatch)
    {
        changeFrame += gameTime.ElapsedGameTime.TotalSeconds;
        if(changeFrame > 1)
        {
            frame++;
            changeFrame = 0;
            if(frame >= MAXFRAMES) frame = 0;
        }
        Rectangle source = new Rectangle(0,0,32,64);
        source.X = frame * 64;
        Vector2 face =  new Vector2(position.X + 80, position.Y - 25);
        spriteBatch.Draw(personalityHover, face, new Rectangle(0,0,64,64), Color.White,0f,new Vector2(), 1f, SpriteEffects.None, 0);
        spriteBatch.Draw(texture, position, source, Color.White, 0f, new Vector2(),scale: 3f,SpriteEffects.None, 0);
    }

}