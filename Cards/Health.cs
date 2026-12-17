namespace SalesManGame;

public class Health : Card
{
    public override string GetCardPicture()
    {
        return "CelluarHealth";
    }

    public override string GetDescription()
    {
        return "Deal 6 points";
    }

    public override string GetTextureName()
    {
        return "CardSprite";
    }

    public override string GetTitleCard()
    {
        return "Promote Celluar Health";
    }

    public override void Play(ScreenManager screen, Summary results)
    {
        results.netPoints += 6;
    }
}