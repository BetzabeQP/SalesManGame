namespace SalesManGame;

public class Natty : Card
{
    public override string GetCardPicture()
    {
        return "AllNaty";
    }

    public override string GetDescription()
    {
        return "Deal 100 points";
    }

    public override string GetTextureName()
    {
        return "CardSprite";
    }

    public override string GetTitleCard()
    {
        return "All-Natural";
    }

    public override void Play(ScreenManager screen, Summary results)
    {
        results.netPoints += 100;
    }
}