namespace SalesManGame;

public class SoftBall : Card
{
    public override string GetCardPicture()
    {
        return "Softball";
    }

    public override string GetDescription()
    {
        return "Deal 50 points and lower doubt by 3";
    }

    public override string GetTextureName()
    {
        return "CardSprite";
    }

    public override string GetTitleCard()
    {
        return "Softball";
    }

    public override void Play(ScreenManager screen, Summary results)
    {
        results.netPoints += 50;
        results.netDoubt -=3;
    }
}