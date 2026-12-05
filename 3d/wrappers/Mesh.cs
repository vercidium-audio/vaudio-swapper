// Human-created

using System.Runtime.InteropServices;

namespace vaudioswapper;

public class Mesh
{
    public readonly vaudio.Mesh managed;
    public readonly vaudionativewrapper.managed.Mesh native;

    public Mesh(List<vaudio.Vector> vertices, vaudio.Vector minBounds, vaudio.Vector maxBounds) : this(USE_NATIVE, vertices, minBounds, maxBounds) { }

    public Mesh(bool useNative, List<vaudio.Vector> vertices, vaudio.Vector minBounds, vaudio.Vector maxBounds) : this(useNative, CollectionsMarshal.AsSpan(vertices), minBounds, maxBounds) { }

    public Mesh(ReadOnlySpan<vaudio.Vector> vertices, vaudio.Vector minBounds, vaudio.Vector maxBounds) : this(USE_NATIVE, vertices, minBounds, maxBounds) { }

    public Mesh(bool useNative, ReadOnlySpan<vaudio.Vector> vertices, vaudio.Vector minBounds, vaudio.Vector maxBounds)
    {
        if (useNative)
            native = new(ToNative(vertices),
                         ToNative(minBounds),
                         ToNative(maxBounds));
        else
            managed = new vaudio.Mesh(vertices, minBounds, maxBounds);
    }

    public Mesh(List<vaudio.Vector> vertices, List<vaudio.MaterialType> triangleMaterials, vaudio.Vector minBounds, vaudio.Vector maxBounds) : this(USE_NATIVE, vertices, triangleMaterials, minBounds, maxBounds) { }

    public Mesh(bool useNative, List<vaudio.Vector> vertices, List<vaudio.MaterialType> triangleMaterials, vaudio.Vector minBounds, vaudio.Vector maxBounds) : this(useNative, CollectionsMarshal.AsSpan(vertices), CollectionsMarshal.AsSpan(triangleMaterials), minBounds, maxBounds) { }

    public Mesh(ReadOnlySpan<vaudio.Vector> vertices, ReadOnlySpan<vaudio.MaterialType> triangleMaterials, vaudio.Vector minBounds, vaudio.Vector maxBounds) : this(USE_NATIVE, vertices, triangleMaterials, minBounds, maxBounds) { }

    public Mesh(bool useNative, ReadOnlySpan<vaudio.Vector> vertices, ReadOnlySpan<vaudio.MaterialType> triangleMaterials, vaudio.Vector minBounds, vaudio.Vector maxBounds)
    {
        if (useNative)
            native = new(ToNative(vertices),
                         ToNative(triangleMaterials),
                         ToNative(minBounds),
                         ToNative(maxBounds));
        else
            managed = new vaudio.Mesh(vertices, triangleMaterials, minBounds, maxBounds);
    }

    public Mesh(vaudio.Mesh mesh)
    {
        managed = mesh;
    }

    public Mesh(vaudionativewrapper.managed.Mesh mesh)
    {
        native = mesh;
    }

    /// <summary>The material used for permeating through this mesh's interior, for every MeshPrimitive using it. Set to MaterialType.Air (default) to use each MeshPrimitive's material. Flat transmission always uses the material of the triangle that was hit</summary>
    public vaudio.MaterialType PermeationMaterial
    {
        get => managed != null ? managed.PermeationMaterial : ToDotnet(native.PermeationMaterial);
        set
        {
            if (managed != null)
                managed.PermeationMaterial = value;
            else
                native.PermeationMaterial = ToNative(value);
        }
    }

    public void Destroy()
    {
        native?.Destroy();
    }
}
