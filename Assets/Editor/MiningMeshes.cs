using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityMeshSimplifier;

public static class MiningMeshes
{
    const string Folder="Assets/Resources/Cadia/";
    [MenuItem("Forge and Legacy/Rebuild mining rocks")]
    public static void Bake()
    {
        using var reader=new BinaryReader(File.OpenRead(Folder+"Rock0.bytes"));
        int count=reader.ReadInt32(),indices=reader.ReadInt32();
        if(reader.ReadInt32()!=0)throw new InvalidDataException();
        var points=new Vector3[count];
        var uv=new Vector2[count];
        var faces=new int[indices];
        for(int i=0;i<count;i++)
        {
            points[i]=new Vector3(reader.ReadSingle(),reader.ReadSingle(),reader.ReadSingle());
            uv[i]=new Vector2(reader.ReadSingle(),reader.ReadSingle());
        }
        for(int i=0;i<indices;i++)faces[i]=reader.ReadInt32();
        var source=new Mesh {vertices=points,uv=uv,triangles=faces};
        try
        {
            foreach(var variant in new[]{("Chip",220),("Ore",1500),("Crag",5600)})
            {
                var tool=new MeshSimplifier();
                tool.Initialize(source);
                tool.SimplifyMesh(3f*variant.Item2/indices);
                var mesh=tool.ToMesh();
                try
                {
                    var vertices=mesh.vertices;
                    var tex=mesh.uv;
                    var triangles=mesh.triangles;
                    if(tex.Length!=vertices.Length || triangles.Length<30 || triangles.Length>variant.Item2*4 ||
                        !Array.TrueForAll(triangles,i=>i>=0 && i<vertices.Length))
                        throw new InvalidDataException("Invalid mining mesh "+variant.Item1);
                    using var file=new BinaryWriter(File.Create(Folder+"Rock"+variant.Item1+".bytes"));
                    file.Write(vertices.Length);file.Write(triangles.Length);file.Write(0);
                    for(int i=0;i<vertices.Length;i++)
                    {
                        var p=vertices[i];
                        file.Write(p.x);file.Write(p.y);file.Write(p.z);file.Write(tex[i].x);file.Write(tex[i].y);
                    }
                    foreach(int i in triangles)file.Write(i);
                    Debug.Log($"CADIA ROCK {variant.Item1} {indices/3} -> {triangles.Length/3}");
                }
                finally { UnityEngine.Object.DestroyImmediate(mesh); }
            }
        }
        finally { UnityEngine.Object.DestroyImmediate(source); }
        AssetDatabase.Refresh();
    }
}
