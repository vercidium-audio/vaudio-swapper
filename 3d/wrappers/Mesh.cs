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

    /// <summary>Build the BVH for a list of vertices ahead of time, to be cached and passed to <see cref="SetBVHData"/> later. This can be called from any thread.</summary>
    public static byte[] CreateBVHData(ReadOnlySpan<vaudio.Vector> vertices) => CreateBVHData(USE_NATIVE, vertices);

    /// <summary>Build the BVH for a list of vertices ahead of time, to be cached and passed to <see cref="SetBVHData"/> later. This can be called from any thread.</summary>
    public static byte[] CreateBVHData(bool useNative, ReadOnlySpan<vaudio.Vector> vertices) => useNative ? vaudionativewrapper.managed.Mesh.CreateBVHData(ToNative(vertices)) : vaudio.Mesh.CreateBVHData(vertices);

    /// <summary>Set data from <see cref="CreateBVHData(ReadOnlySpan{vaudio.Vector})"/> to prevent building the BVH again from scratch. This reduces preparation thread time when adding new meshes to a World. Must be called before a <see cref="MeshPrimitive"/> that uses this mesh is added to a World. The data is copied internally, so you can free it after calling this function.</summary>
    public void SetBVHData(ReadOnlySpan<byte> data)
    {
        if (managed != null)
            managed.SetBVHData(data);
        else
            native.SetBVHData(data);
    }

    /// <summary>The material used for permeating through this mesh's interior, for every MeshPrimitive using it. Set to MaterialType.Air (default) to use each MeshPrimitive's material. Flat transmission always uses the material of the triangle that was hit</summary>
    public vaudio.MaterialType permeationMaterial
    {
        get => managed != null ? managed.permeationMaterial : ToDotnet(native.permeationMaterial);
        set
        {
            if (managed != null)
                managed.permeationMaterial = value;
            else
                native.permeationMaterial = ToNative(value);
        }
    }

    public void Destroy()
    {
        native?.Destroy();
    }
}
