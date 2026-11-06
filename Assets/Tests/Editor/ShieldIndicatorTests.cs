using DungeonSlash;
using NUnit.Framework;
using UnityEngine;

public sealed class ShieldIndicatorTests
{
    static ResolvedIndicator Shield(Vector2 center = default) => new IndicatorData
    { type = IndicatorType.Shield, radius = 100 }.Resolve(center);

    [Test]
    public void ShieldUsesItsShouldersAndPointInsteadOfAnInvisibleCircle()
    {
        var area = Shield();
        // Broad upper shoulder extends beyond the corresponding circle.
        Assert.That(area.Intersects(new CircleHitShape(new Vector2(85, 75), 0)), Is.True);
        // Lower corner is inside that circle but outside the tapered shield.
        Assert.That(area.Intersects(new CircleHitShape(new Vector2(60, -70), 0)), Is.False);
        Assert.That(area.Intersects(new CircleHitShape(new Vector2(0, -100), 0)), Is.True);
    }

    [Test]
    public void CircleBodyGrazesTheDrawnTopAtItsOwnRadius()
    {
        var area = Shield();
        Assert.That(area.Intersects(new CircleHitShape(new Vector2(0, 110), 10)), Is.True);
        Assert.That(area.Intersects(new CircleHitShape(new Vector2(0, 110.1f), 10)), Is.False);
    }

    [Test]
    public void RectangleOverlapIncludesContainmentAndEdgeCrossing()
    {
        var area = Shield();
        Assert.That(area.Intersects(new Rect(-150, -150, 300, 300)), Is.True);
        Assert.That(area.Intersects(new Rect(-5, -105, 10, 10)), Is.True);
        Assert.That(area.Intersects(new Rect(55, -75, 10, 10)), Is.False);
        Assert.That(area.Intersects(new Rect(-150, 45, 300, 10)), Is.True);
    }

    [Test]
    public void AuthoredOffsetAndConfirmedOriginMoveTheSameContour()
    {
        var source = new IndicatorData { type = IndicatorType.Shield, radius = 100, offset = new Vector2(15, -20), hitId = 7 };
        var area = source.Resolve(new Vector2(200, 300));
        source.offset = Vector2.zero;
        source.radius = 1;
        Assert.That(area.Center, Is.EqualTo(new Vector2(215, 280)));
        Assert.That(area.HitId, Is.EqualTo(7));
        Assert.That(area.Intersects(new CircleHitShape(new Vector2(300, 355), 0)), Is.True);
        Assert.That(area.Bounds.size, Is.EqualTo(new Vector2(200, 200)));
    }
}
