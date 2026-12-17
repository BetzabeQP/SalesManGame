namespace SalesManGame;

public class TeaCup : Card
{
    public override string GetCardPicture()
    {
        return "TeaCup";
    }

    public override string GetDescription()
    {
        return "Double the total points";
    }

    public override string GetTextureName()
    {
        return "CardSprite";
    }

    public override string GetTitleCard()
    {
        return "Teacup Puppy";
    }

    public override void Play(ScreenManager screen, Summary results)
    {
        results.netPointMultiplyer *=  1.15f;
    }
}