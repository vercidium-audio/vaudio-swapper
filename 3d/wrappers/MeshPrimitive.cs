// Human-created

using System.Runtime.InteropServices;

namespace vaudioswapper;

public class MeshPrimitive : Primitive
{
    public new vaudio.MeshPrimitive managed => base.managed as vaudio.MeshPrimitive;
    public new vaudionativewrapper.managed.MeshPrimitive native => base.native as vaudionativewrapper.managed.MeshPrimitive;

    public MeshPrimitive(vaudio.MaterialType material, List<vaudio.Vector> vertices, vaudio.Vector minBounds, vaudio.Vector maxBounds, vaudio.Matrix transform) :
        this(USE_NATIVE, material, vertices, minBounds, maxBounds, transform) { }

    public MeshPrimitive(bool useNative, vaudio.MaterialType material, List<vaudio.Vector> vertices, vaudio.Vector minBounds, vaudio.Vector maxBounds, vaudio.Matrix transform) :
        this(useNative, material, CollectionsMarshal.AsSpan(vertices), minBounds, maxBounds, transform) { }

    public MeshPrimitive(vaudio.MaterialType material, ReadOnlySpan<vaudio.Vector> vertices, vaudio.Vector minBounds, vaudio.Vector maxBounds, vaudio.Matrix transform) :
        this(USE_NATIVE, material, vertices, minBounds, maxBounds, transform) { }

    public MeshPrimitive(bool useNative, vaudio.MaterialType material, ReadOnlySpan<vaudio.Vector> vertices, vaudio.Vector minBounds, vaudio.Vector maxBounds, vaudio.Matrix transform)
    {
        if (useNative)
            base.native = new vaudionativewrapper.managed.MeshPrimitive(ToNative(material),
                                                                        ToNative(vertices),
                                                                        ToNative(minBounds),
                                                                        ToNative(maxBounds),
                                                                        ToNative(transform));
        else
            base.managed = new vaudio.MeshPrimitive(material, vertices, minBounds, maxBounds, transform);
    }

    public MeshPrimitive(vaudio.MaterialType material, List<vaudio.Vector> vertices, List<vaudio.MaterialType> triangleMaterials, vaudio.Vector minBounds, vaudio.Vector maxBounds, vaudio.Matrix transform) :
        this(USE_NATIVE, material, vertices, triangleMaterials, minBounds, maxBounds, transform) { }

    public MeshPrimitive(bool useNative, vaudio.MaterialType material, List<vaudio.Vector> vertices, List<vaudio.MaterialType> triangleMaterials, vaudio.Vector minBounds, vaudio.Vector maxBounds, vaudio.Matrix transform) :
        this(useNative, material, CollectionsMarshal.AsSpan(vertices), CollectionsMarshal.AsSpan(triangleMaterials), minBounds, maxBounds, transform) { }

    public MeshPrimitive(vaudio.MaterialType material, ReadOnlySpan<vaudio.Vector> vertices, ReadOnlySpan<vaudio.MaterialType> triangleMaterials, vaudio.Vector minBounds, vaudio.Vector maxBounds, vaudio.Matrix transform) :
        this(USE_NATIVE, material, vertices, triangleMaterials, minBounds, maxBounds, transform) { }

    public MeshPrimitive(bool useNative, vaudio.MaterialType material, ReadOnlySpan<vaudio.Vector> vertices, ReadOnlySpan<vaudio.MaterialType> triangleMaterials, vaudio.Vector minBounds, vaudio.Vector maxBounds, vaudio.Matrix transform)
    {
        if (useNative)
            base.native = new vaudionativewrapper.managed.MeshPrimitive(ToNative(material),
                                                                        ToNative(vertices),
                                                                        ToNative(triangleMaterials),
                                                                        ToNative(minBounds),
                                                                        ToNative(maxBounds),
                                                                        ToNative(transform));
        else
            base.managed = new vaudio.MeshPrimitive(material, vertices, triangleMaterials, minBounds, maxBounds, transform);
    }

    public MeshPrimitive(vaudio.MaterialType material, Mesh mesh, vaudio.Matrix transform) :
        this(USE_NATIVE, material, mesh, transform) { }

    public MeshPrimitive(bool useNative, vaudio.MaterialType material, Mesh mesh, vaudio.Matrix transform)
    {
        if (useNative)
            base.native = new vaudionativewrapper.managed.MeshPrimitive(ToNative(material),
                                                                        mesh.native,
                                                                        ToNative(transform));
        else
            base.managed = new vaudio.MeshPrimitive(material, mesh.managed, transform);

        _mesh = mesh;
    }

    public MeshPrimitive(vaudionativewrapper.managed.MeshPrimitive prim)
    {
        base.native = prim;
    }

    public MeshPrimitive(vaudio.MeshPrimitive prim)
    {
        base.managed = prim;
    }

    Mesh _mesh;

    /// <summary>The underlying mesh used by this primitive.</summary>
    public Mesh mesh => _mesh ??= isManaged ? new Mesh(managed.mesh) : new Mesh(native.mesh);

    /// <summary>Controls the amount of energy lost when rays bounce off this primitive and pass through it</summary>
    public vaudio.MaterialType material
    {
        get => isManaged ? managed.material : (vaudio.MaterialType)native.material;
        set
        {
            if (isManaged)
                managed.material = value;
            else
                native.material = (vaudionativewrapper.MaterialType)value;
        }
    }

    /// <summary>The material used for permeating through this primitive's mesh's interior. Changing this will affect every primitive that uses the same underlying <see cref="Mesh">. Set to MaterialType.Air (default) to use each MeshPrimitive's material</summary>
    public vaudio.MaterialType permeationMaterial
    {
        get => isManaged ? managed.permeationMaterial : (vaudio.MaterialType)native.permeationMaterial;
        set
        {
            if (isManaged)
                managed.permeationMaterial = value;
            else
                native.permeationMaterial = (vaudionativewrapper.MaterialType)value;
        }
    }

    /// <summary>Can contain scale, rotation and translation components</summary>
    public vaudio.Matrix transform
    {
        get => isManaged ? managed.transform : ToDotnet(native.transform);
        set
        {
            if (isManaged)
                managed.transform = value;
            else
                native.transform = ToNative(value);
        }
    }

    public void DisposeBuffer()
    {
        if (isManaged)
            managed.DisposeBuffer();
        else
        {
            // No buffers in native
        }
    }
}
