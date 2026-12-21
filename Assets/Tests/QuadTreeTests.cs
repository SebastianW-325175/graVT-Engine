using System.Collections;
using GraVTEngine;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class QuadTreeTests
{
    [Test]
    public void EmptyConstructor()
    {
        QuadTree quadTree = new QuadTree();
        
        Assert.That(quadTree, Is.Not.Null);
        Assert.That(quadTree.GetDepth(), Is.EqualTo(0));
        Assert.That(quadTree.GetBounds(), Is.Not.Null);
        Assert.That(quadTree.GetBounds().center, Is.EqualTo(Vector2.zero));
        Assert.That(quadTree.GetBounds().size, Is.EqualTo(new Vector2(float.MaxValue, float.MaxValue)));
    }

    [Test]
    public void ConstructorWithBounds()
    {
        Vector2 size = new Vector2(20, 20);
        QuadTree quadTree = new QuadTree(new Bounds2D(Vector2.one, size));
        
        Assert.That(quadTree, Is.Not.Null);
        Assert.That(quadTree.GetDepth(), Is.EqualTo(0));
        Assert.That(quadTree.GetBounds(), Is.Not.Null);
        Assert.That(quadTree.GetBounds().center, Is.EqualTo(Vector2.one));
        Assert.That(quadTree.GetBounds().size, Is.EqualTo(size));
    }

    [Test]
    public void Contains()
    {
        Vector2 size = new Vector2(20, 20);
        QuadTree quadTree = new QuadTree(new Bounds2D(Vector2.zero, size));

        Bounds2D containedBounds1 = new Bounds2D(
            Vector2.zero,
            new Vector2(1, 1)
        );
        Bounds2D containedBounds2 = new Bounds2D(
            new Vector2(-5, -5),
            new Vector2(10, 10)
        );
        Bounds2D containedBounds3 = new Bounds2D(
            new Vector2(0, 0),
            new Vector2(20, 20)
        );

        Bounds2D uncontainedBounds1 = new Bounds2D(
            new Vector2(0, 0),
            new Vector2(30, 0)
        );
        Bounds2D uncontainedBounds2 = new Bounds2D(
            new Vector2(0, 0),
            new Vector2(0, 30)
        );
        Bounds2D uncontainedBounds3 = new Bounds2D(
            new Vector2(0, 0),
            new Vector2(30, 30)
        );
        Bounds2D uncontainedBounds4 = new Bounds2D(
            new Vector2(30, 0),
            new Vector2(0, 0)
        );
        Bounds2D uncontainedBounds5 = new Bounds2D(
            new Vector2(0, 30),
            new Vector2(0, 0)
        );
        Bounds2D uncontainedBounds6 = new Bounds2D(
            new Vector2(0, -30),
            new Vector2(0, 0)
        );
        Bounds2D uncontainedBounds7 = new Bounds2D(
            new Vector2(-30, 0),
            new Vector2(0, 0)
        );
        Bounds2D uncontainedBounds8 = new Bounds2D(
            new Vector2(-30, -30),
            new Vector2(0, 0)
        );
        Bounds2D uncontainedBounds9 = new Bounds2D(
            new Vector2(30, 30),
            new Vector2(0, 0)
        );
        
        Assert.That( quadTree.Contains( containedBounds1 ), Is.True);
        Assert.That( quadTree.Contains( containedBounds2 ), Is.True);
        Assert.That( quadTree.Contains( containedBounds3 ), Is.True);
        
        Assert.That( quadTree.Contains( uncontainedBounds1 ), Is.False);
        Assert.That( quadTree.Contains( uncontainedBounds2 ), Is.False);
        Assert.That( quadTree.Contains( uncontainedBounds3 ), Is.False);
        Assert.That( quadTree.Contains( uncontainedBounds4 ), Is.False);
        Assert.That( quadTree.Contains( uncontainedBounds5 ), Is.False);
        Assert.That( quadTree.Contains( uncontainedBounds6 ), Is.False);
        Assert.That( quadTree.Contains( uncontainedBounds7 ), Is.False);
        Assert.That( quadTree.Contains( uncontainedBounds8 ), Is.False);
        Assert.That( quadTree.Contains( uncontainedBounds9 ), Is.False);
    }

    [Test]
    public void Insertion()
    {
        QuadTree quadTree = new QuadTree(
            new Bounds2D(
                Vector2.zero,
                new Vector2(20, 20)
            )
        );

        Point2D containedPoint1 = new Point2D(Vector2.zero);
        Point2D containedPoint2 = new Point2D( new Vector2( -10, -10 ) );
        Point2D containedPoint3 = new Point2D( new Vector2( 10, -10 ) );
        Point2D containedPoint4 = new Point2D( new Vector2( -10, 10 ) );
        Point2D containedPoint5 = new Point2D( new Vector2( 10, 10 ) );
        
        //TODO: Add points that aren't contained
        
        Assert.DoesNotThrow(() => { quadTree.Insert(containedPoint1); } );
        Assert.DoesNotThrow(() => { quadTree.Insert(containedPoint2); } );
        Assert.DoesNotThrow(() => { quadTree.Insert(containedPoint3); } );
        Assert.DoesNotThrow(() => { quadTree.Insert(containedPoint4); } );
        Assert.DoesNotThrow(() => { quadTree.Insert(containedPoint5); } );
    }

    [Test]
    public void InsertingOne()
    {
        QuadTree quadTree = new QuadTree();
        
        Point2D containedPoint1 = new Point2D(Vector2.zero);
        
        Assert.DoesNotThrow(() => { quadTree.Insert(containedPoint1); });
        Assert.That( quadTree.Has(containedPoint1), Is.True );
    }

    [Test]
    public void QuerySimple()
    {
        QuadTree quadTree = new QuadTree();
        
        Point2D point = new Point2D(Vector2.zero);
        
        quadTree.Insert(point);
        
        Assert.That( quadTree.Query(point.GetBounds()).Length > 0, Is.True );
    }

    [Test]
    public void QueryLevel2()
    {
        QuadTree quadTree = new QuadTree();
        
        Point2D point = new Point2D( new Vector2( 10, 10 ) );
        
        Point2D distraction = new Point2D( new Vector2( -5, -5 ) );
        
        quadTree.Insert(distraction);
        quadTree.Insert(point);
        
        Assert.That( quadTree.Query(point.GetBounds()).Length > 0, Is.True );
    }
}
