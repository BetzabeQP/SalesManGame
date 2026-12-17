namespace SalesManGame;

public class Age : Card
{
    public override string GetCardPicture()
    {
        return "CarAge";
    }

    public override string GetDescription()
    {
        return "Deal 60 points";
    }

    public override string GetTextureName()
    {
        return "CardSprite";
    }

    public override string GetTitleCard()
    {
        return "Runs Good for its Age";
    }

    public override void Play(ScreenManager screen, Summary results)
    {
        results.netPoints += 60;
    }
}