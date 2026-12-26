using UnityEngine;
public static class OrbitMesh
{
    // Cubic de Casteljau. The drone follows a closed circuit above each bay.
    public static Vector3 Point(float t)
    {
        Vector3 a=new Vector3(-5,0,0), b=new Vector3(8,0,12), c=new Vector3(8,0,-12);
        Vector3 ab=Vector3.Lerp(a,b,t), bc=Vector3.Lerp(b,c,t), ca=Vector3.Lerp(c,a,t);
        return Vector3.Lerp(Vector3.Lerp(ab,bc,t),Vector3.Lerp(bc,ca,t),t);
    }
    public static Mesh Ring()
    {
        const int count=80;
        var v=new Vector3[2*(count+1)];
        var uv=new Vector2[v.Length];
        var tris=new int[6*count];
        for(int i=0;i<=count;i++)
        {
            float t=(float)i/count, a=t*2*Mathf.PI;
            Vector3 radial=new Vector3(Mathf.Sin(a),0,Mathf.Cos(a));
            int j=2*i;
            v[j]=radial*.66f; v[j+1]=radial*.76f;
            uv[j]=new Vector2(0,t*6);uv[j+1]=new Vector2(1,t*6);
            if(i==count) break;
            int k=i*6;
            tris[k]=j;tris[k+1]=j+1;tris[k+2]=j+2;
            tris[k+3]=j+2;tris[k+4]=j+1;tris[k+5]=j+3;
        }
        Mesh mesh=new Mesh{name="Pulse annulus",vertices=v,uv=uv,triangles=tris};
        mesh.RecalculateNormals();mesh.RecalculateBounds();return mesh;
    }
}
