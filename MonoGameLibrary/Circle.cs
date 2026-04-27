using System;
using Microsoft.Xna.Framework;

namespace MonoGameLibrary;

public readonly struct Circle : IEquatable<Circle> 
{
    // Tutorial asserts that this would be more efficient for the public Empty below.
    // I'm calling BS. The claim is that since this would re-use the same instance in memory it's more efficient.
    // If that is what occurs however, what actually happens behind the scenes is still object copy?
    // How is that more efficient? That should be identical, I would think.
    // private static readonly Circle s_empty = new();

    /// <summary>
    /// The x-coordinate of the center of this circle.
    /// </summary>
    public int X { get; init; }

    /// <summary>
    /// The y-coordinate of the center of this circle.
    /// </summary>
    public int Y { get; init; }

    /// <summary>
    /// The length, in pixels, from the center of this circle to the edge.
    /// </summary>
    public int Radius { get; init; }

    /// <summary>
    /// Gets the location of the center of this circle.
    /// </summary>
    public Point Location => new(X, Y);

    /// <summary>
    /// Gets a circle with X=0, Y=0, and Radius=0.
    /// </summary>
    public static Circle Empty => new();

    /// <summary>
    /// Gets a value that indicates whether this circle has a radius of 0 and a location of (0, 0).
    /// </summary>
    public bool IsEmpty => X is 0 && Y is 0 && Radius is 0;

    /// <summary>
    /// Gets the y-coordinate of the highest point on this circle.
    /// </summary>
    public int Top => Y - Radius;

    /// <summary>
    /// Gets the y-coordinate of the lowest point on this circle.
    /// </summary>
    public int Bottom => Y + Radius;

    /// <summary>
    /// Gets the x-coordinate of the leftmost point on this circle.
    /// </summary>
    public int Left => X - Radius;

    /// <summary>
    /// Gets the x-coordinate of the rightmost point on this circle.
    /// </summary>
    public int Right => X + Radius;

    /// <summary>
    /// Creates a new circle with the specified position and radius.
    /// </summary>
    /// <param name="x">The x-coordinate of the center of the circle.</param>
    /// <param name="y">The y-coordinate of the center of the circle.</param>
    /// <param name="radius">The length from the center of the circle to an edge.</param>
    public Circle(int x, int y, int radius)
    {
        X = x;
        Y = y;
        Radius = radius;
    }

    /// <summary>
    /// Creates a new circle with the specified position and radius.
    /// </summary>
    /// <param name="location">The center of the circle.</param>
    /// <param name="radius">The length from the center of the circle to an edge.</param>
    public Circle(Point location, int radius)
    {
        X = location.X;
        Y = location.Y;
        Radius = radius;
    }

    /// <summary>
    /// Returns a value that indicates whether the specified circle intersects with this circle.
    /// </summary>
    /// <param name="other">The other circle to check.</param>
    /// <returns>true if the other circle intersects with this circle; otherwise, false.</returns>
    public bool Intersects(Circle other)
    {
        // (r1 + r2)^2
        int radiiSquared = (this.Radius + other.Radius) * (this.Radius + other.Radius);
        // c^2, from Pythagorean theorem (a^2 + b^2 = c^2)
        float distanceSquared = Vector2.DistanceSquared(this.Location.ToVector2(), other.Location.ToVector2());
        // (c^2) < ((r1 + r2)^2). Calculating from the squares is much cheaper for the CPU.
        // Really you can think of this as c < (r1 + r2)
        return distanceSquared < radiiSquared;
    }

    // /// <summary>
    // /// Returns a value that indicates whether this circle and the specified object are equal
    // /// </summary>
    // /// <param name="obj">The object to compare with this circle.</param>
    // /// <returns>true if this circle and the specified object are equal; otherwise, false.</returns>
    public override readonly bool Equals(object? obj) => obj is Circle other && Equals(other);

    /// <summary>
    /// Returns a value that indicates whether this circle and the specified circle are equal.
    /// </summary>
    /// <param name="other">The circle to compare with this circle.</param>
    /// <returns>true if this circle and the specified circle are equal; otherwise, false.</returns>
    public bool Equals(Circle other) => this.X == other.X &&
                                        this.Y == other.Y &&
                                        this.Radius == other.Radius;

    /// <summary>
    /// Returns the hash code for this circle.
    /// </summary>
    /// <returns>The hash code for this circle as a 32-bit signed integer.</returns>
    public override readonly int GetHashCode() => HashCode.Combine(X, Y, Radius);

    /// <summary>
    /// Returns a value that indicates if the circle on the left hand side of the equality operator is equal to the
    /// circle on the right hand side of the equality operator.
    /// </summary>
    /// <param name="lhs">The circle on the left hand side of the equality operator.</param>
    /// <param name="rhs">The circle on the right hand side of the equality operator.</param>
    /// <returns>true if the two circles are equal; otherwise, false.</returns>
    public static bool operator ==(Circle lhs, Circle rhs) => lhs.Equals(rhs);

    /// <summary>
    /// Returns a value that indicates if the circle on the left hand side of the inequality operator is not equal to the
    /// circle on the right hand side of the inequality operator.
    /// </summary>
    /// <param name="lhs">The circle on the left hand side of the inequality operator.</param>
    /// <param name="rhs">The circle on the right hand side fo the inequality operator.</param>
    /// <returns>true if the two circle are not equal; otherwise, false.</returns>
    public static bool operator !=(Circle lhs, Circle rhs) => !lhs.Equals(rhs);
}
