namespace SalesManGame;

public class VetChecks : Card
{
    public override string GetCardPicture()
    {
        return "VetCheck";
    }

    public override string GetDescription()
    {
        return "Deal 25 points";
    }

    public override string GetTextureName()
    {
        return "CardSprite";
    }

    public override string GetTitleCard()
    {
        return "Vet Check";
    }

    public override void Play(ScreenManager screen, Summary results)
    {
        results.netPoints += 25;
    }
}