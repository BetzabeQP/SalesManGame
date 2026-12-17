namespace SalesManGame;

public class BYOB : Card
{
    public override string GetCardPicture()
    {
        return "BYOB";
    }

    public override string GetDescription()
    {
        return "Multiply the total points by 3";
    }

    public override string GetTextureName()
    {
        return "CardSprite";
    }

    public override string GetTitleCard()
    {
        return "Be Your Own Boss";
    }

    public override void Play(ScreenManager screen, Summary results)
    {
        results.netPointMultiplyer += 1.03f;
    }
}