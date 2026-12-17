namespace SalesManGame;

public class PureBreeds : Card
{
    public override string GetCardPicture()
    {
        return "PureBreed";
    }

    public override string GetDescription()
    {
        return "Deal 10 points";
    }

    public override string GetTextureName()
    {
        return "CardSprite";
    }

    public override string GetTitleCard()
    {
        return "Purebreeds";
    }

    public override void Play(ScreenManager screen, Summary results)
    {
        results.netPoints += 10;
    }
}