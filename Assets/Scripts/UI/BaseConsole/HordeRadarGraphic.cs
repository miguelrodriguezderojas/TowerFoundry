using UnityEngine;
using UnityEngine.UI;

/// <summary>Static tactical linework only; never reads or owns horde data.</summary>
[RequireComponent(typeof(CanvasRenderer))]
public class HordeRadarGraphic : MaskableGraphic
{
    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();
        Vector2 center = rectTransform.rect.center;
        float scale = Mathf.Min(rectTransform.rect.width / 1100f, rectTransform.rect.height / 600f);
        void Line(Vector2 a, Vector2 b, float alpha, float width = 1f)
        {
            a = center + a * scale; b = center + b * scale;
            Vector2 n = new Vector2(-(b-a).y, (b-a).x).normalized * width * scale * .5f;
            Color c = color; c.a *= alpha;
            int i = vh.currentVertCount;
            vh.AddVert(a-n,c,Vector2.zero); vh.AddVert(a+n,c,Vector2.zero);
            vh.AddVert(b+n,c,Vector2.zero); vh.AddVert(b-n,c,Vector2.zero);
            vh.AddTriangle(i,i+1,i+2); vh.AddTriangle(i,i+2,i+3);
        }
        Vector2 Polar(float r,float angle) => new Vector2(Mathf.Cos(angle),Mathf.Sin(angle))*r;
        foreach(float radius in new[]{74f,99f,120f})
            for(int i=0;i<120;i++)
                Line(Polar(radius,i*Mathf.PI/60),Polar(radius,(i+1)*Mathf.PI/60),radius==99?.3f:.13f);
        for(int i=0;i<48;i++)
        {
            float a=i*Mathf.PI/24;
            Line(Polar(124,a),Polar(i%4==0?129:127,a),i%4==0?.5f:.22f);
        }
        for(int i=0;i<4;i++)
        {
            float a=i*Mathf.PI/2;
            Line(Polar(62,a),Polar(i%2==0?338:130,a),.38f);
            float tip=i%2==0?180:128;
            Vector2 end=Polar(tip,a);
            Line(end,Polar(tip-7,a)+Polar(4,a+Mathf.PI/2),.7f,1.5f);
            Line(end,Polar(tip-7,a)-Polar(4,a+Mathf.PI/2),.7f,1.5f);
        }
        for(int i=0;i<4;i++)
        {
            float a=Mathf.PI/4+i*Mathf.PI/2;
            Line(Polar(145,a),Polar(159,a),.2f);
        }
        // Central diamond outlines: an abstract schematic of the defended core.
        for(int i=0;i<4;i++)
        {
            Line(Polar(55,i*Mathf.PI/2),Polar(55,(i+1)*Mathf.PI/2),.85f,1.6f);
            Line(Polar(62,i*Mathf.PI/2),Polar(62,(i+1)*Mathf.PI/2),.18f,3f);
        }
    }
}
