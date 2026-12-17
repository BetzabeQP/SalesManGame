namespace SalesManGame;

public class Banter : Card
{
    public override string GetCardPicture()
    {
        return "Banter";
    }

    public override string GetDescription()
    {
        return "Deal 9 points and lower doubt by 14";
    }

    public override string GetTextureName()
    {
        return "CardSprite";
    }

    public override string GetTitleCard()
    {
        return "Friendly Banter";
    }

    public override void Play(ScreenManager screen, Summary results)
    {
        results.netPoints += 9;
        results.netDoubt -=14;
    }
}