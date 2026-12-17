namespace SalesManGame;

public class Explaination : Card
{
    public override string GetCardPicture()
    {
        return "Explaination";
    }

    public override string GetDescription()
    {
        return "Deal 11 points";
    }

    public override string GetTextureName()
    {
        return "CardSprite";
    }

    public override string GetTitleCard()
    {
        return "Explaination";
    }

    public override void Play(ScreenManager screen, Summary results)
    {
        results.netPoints += 11;
    }
}